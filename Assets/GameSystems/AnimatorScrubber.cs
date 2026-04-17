using GameSystems.OnScreenJoystick;
using UnityEngine;

public class AnimatorScrubber : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] string targetClipName;
    [SerializeField, Range(0f, 1f)] float deadzone = 0.3f;
    [SerializeField] Vector2 leftRange = new Vector2(0f, 0.3f);
    [SerializeField] Vector2 rightRange = new Vector2(0.7f, 1f);
    [SerializeField] float normalPlaybackSpeed = 1f;
    [SerializeField] float oscillationSpeed = 1f;
    [SerializeField] float blendLerpSpeed = 5f;
    [SerializeField] int targetLayer = 0;

    [SerializeField] string stateName;
    [SerializeField] float joyValue_X_Debug;

    float currentNormTime;
    float blend;
    float sideSign;
    float oscPhase;
    int targetStateHash;
    bool targetStateHashResolved;

    void Update()
    {
        joyValue_X_Debug = OnScreenFloatingJoystick.JoystickValue.x;

        if (animator == null) return;

        AnimatorClipInfo[] info = animator.GetCurrentAnimatorClipInfo(targetLayer);
        bool targetClipActive = false;
        for (int i = 0; i < info.Length; i++)
        {
            var clip = info[i].clip;
            if (clip == null) continue;
            if (clip.isLooping) stateName = clip.name;
            if (clip.isLooping && !string.IsNullOrEmpty(targetClipName) && clip.name == targetClipName)
            {
                targetClipActive = true;
            }
        }

        if (!targetClipActive)
        {
            blend = Mathf.MoveTowards(blend, 0f, blendLerpSpeed * Time.deltaTime);
            animator.speed = 1f;
            return;
        }

        if (!targetStateHashResolved)
        {
            targetStateHash = Animator.StringToHash(targetClipName);
            targetStateHashResolved = true;
        }

        float jx = OnScreenFloatingJoystick.JoystickValue.x;
        float absJx = Mathf.Abs(jx);

        float targetBlend = Mathf.InverseLerp(deadzone, 1f, absJx);
        blend = Mathf.MoveTowards(blend, targetBlend, blendLerpSpeed * Time.deltaTime);

        float desiredSide = jx == 0f ? sideSign : Mathf.Sign(jx);
        sideSign = Mathf.MoveTowards(sideSign, desiredSide, blendLerpSpeed * Time.deltaTime);

        float normalTime = Mathf.Repeat(currentNormTime + normalPlaybackSpeed * Time.deltaTime, 1f);

        Vector2 slice = Vector2.Lerp(leftRange, rightRange, (sideSign + 1f) * 0.5f);
        oscPhase += oscillationSpeed * Mathf.PI * 2f * Time.deltaTime;
        float s01 = (Mathf.Sin(oscPhase) + 1f) * 0.5f;
        float sliceTime = Mathf.Lerp(slice.x, slice.y, s01);

        currentNormTime = Mathf.Lerp(normalTime, sliceTime, blend);

        animator.speed = Mathf.Lerp(1f, 0f, blend);
        animator.Play(targetStateHash, targetLayer, currentNormTime);
    }
}
