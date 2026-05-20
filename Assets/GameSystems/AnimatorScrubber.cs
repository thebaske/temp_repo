using _01_Scripts.Gameplay;
using BasicCore.Easings;
using GameSystems;
using GameSystems.OnScreenJoystick;
using GameSystems.SlingShot;
using UnityEngine;

public class AnimatorScrubber : MonoBehaviour
{
    const float BlendEpsilon = 0.001f;

    [SerializeField] private VelocityHeightPredictor playerState;
    [SerializeField] Animator animator;
    [SerializeField] string targetClipName;
    [SerializeField, Range(0f, 1f)] float deadzone = 0.3f;
    [SerializeField] Vector2 leftRange = new Vector2(0f, 0.3f);
    [SerializeField] Vector2 rightRange = new Vector2(0.7f, 1f);
    [SerializeField] float normalPlaybackSpeed = 1f;
    [SerializeField] float minPlaybackSpeed = 1f;
    [SerializeField] float minSpeedThreshold;
    [SerializeField] float oscillationSpeed = 1f;
    [SerializeField] float oscDeadband = 0.25f;
    [SerializeField] float blendLerpSpeed = 5f;
    [SerializeField] int targetLayer = 0;
    [SerializeField] EasingType blendEase = EasingType.OutQuad;

    [SerializeField] string stateName;
    [SerializeField] float joyValue_X_Debug;
    
    float currentNormTime;
    float blend;
    float sideSign;
    float oscPhase;
    Vector3 previousFlatPos;
    int targetStateHash;
    bool targetStateHashResolved;
    bool isOverriding;
    bool wasControlling;

    void Update()
    {
        joyValue_X_Debug = OnScreenFloatingJoystick.JoystickValue.x;

        if (animator == null) return;
        if (Projectile.Instance == null) return;

        if (!targetStateHashResolved && !string.IsNullOrEmpty(targetClipName))
        {
            targetStateHash = Animator.StringToHash(targetClipName);
            targetStateHashResolved = true;
        }

        AnimatorClipInfo[] info = animator.GetCurrentAnimatorClipInfo(targetLayer);
        bool targetClipActive = false;
        for (int i = 0; i < info.Length; i++)
        {
            var clip = info[i].clip;
            if (clip == null) continue;
            if (clip.isLooping) stateName = clip.name;
            if (clip.isLooping && !string.IsNullOrEmpty(targetClipName) && clip.name == targetClipName)
                targetClipActive = true;
        }

        var stateInfo = animator.GetCurrentAnimatorStateInfo(targetLayer);
        bool inTransition = animator.IsInTransition(targetLayer);
        bool inTargetState = targetStateHashResolved && stateInfo.shortNameHash == targetStateHash;
        bool canControl = targetClipActive && inTargetState && !inTransition && playerState.LastState != SurfaceTypes.Air;
        bool onSand = playerState.LastState == SurfaceTypes.Sand;

        if (!canControl)
        {
            ReleaseControl();
            return;
        }

        Vector3 projPos = Projectile.Instance.transform.position;
        Vector3 currFlat = new Vector3(projPos.x, 0f, projPos.z);

        if (!wasControlling)
        {
            currentNormTime = Mathf.Repeat(stateInfo.normalizedTime, 1f);
            previousFlatPos = currFlat;
            oscPhase = 0f;
            wasControlling = true;
        }

        float deltaDist = Vector3.Distance(currFlat, previousFlatPos);
        previousFlatPos = currFlat;
        if (onSand) deltaDist = 0f;

        float launchSpeed = Projectile.Instance.GetLaunchForceMagnitude;
        if (launchSpeed > 0f)
            deltaDist = Mathf.Min(deltaDist, launchSpeed * Time.deltaTime);

        float playerSpeed = Time.deltaTime > 0f ? deltaDist / Time.deltaTime : 0f;
        if (playerSpeed < oscDeadband) deltaDist = 0f;
        float speedT = launchSpeed > minSpeedThreshold
            ? Mathf.Clamp01(Mathf.InverseLerp(minSpeedThreshold, launchSpeed, playerSpeed))
            : 1f;
        float metersPerCycle = Mathf.Lerp(minPlaybackSpeed, normalPlaybackSpeed, speedT);

        float jx = OnScreenFloatingJoystick.JoystickValue.x;
        float absJx = Mathf.Abs(jx);
        float targetBlend = Mathf.InverseLerp(deadzone, 1f, absJx);
        blend = Mathf.MoveTowards(blend, targetBlend, blendLerpSpeed * Time.deltaTime);

        float desiredSide = jx == 0f ? sideSign : Mathf.Sign(jx);
        sideSign = Mathf.MoveTowards(sideSign, desiredSide, blendLerpSpeed * Time.deltaTime);

        float normalTime = metersPerCycle > 0f
            ? Mathf.Repeat(currentNormTime + deltaDist / metersPerCycle, 1f)
            : currentNormTime;

        if (blend > BlendEpsilon)
        {
            if (oscillationSpeed > 0f)
                oscPhase += (deltaDist / oscillationSpeed) * Mathf.PI * 2f;

            Vector2 slice = Vector2.Lerp(leftRange, rightRange, (sideSign + 1f) * 0.5f);
            float s01 = (Mathf.Sin(oscPhase) + 1f) * 0.5f;
            float sliceTime = Mathf.Lerp(slice.x, slice.y, s01);

            float delta = Mathf.Repeat(sliceTime - normalTime + 0.5f, 1f) - 0.5f;
            float tEased = EasingFunctions.SetEase(blendEase, blend);
            currentNormTime = Mathf.Repeat(normalTime + delta * tEased, 1f);
        }
        else
        {
            currentNormTime = normalTime;
        }

        animator.speed = 0f;
        animator.Play(targetStateHash, targetLayer, currentNormTime);
        isOverriding = true;
    }

    void ReleaseControl()
    {
        blend = Mathf.MoveTowards(blend, 0f, blendLerpSpeed * Time.deltaTime);
        blend = 0;
        wasControlling = false;
        if (isOverriding)
        {
            animator.speed = 1f;
            isOverriding = false;
        }
    }
}
