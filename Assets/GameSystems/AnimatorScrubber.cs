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

    [Header("Low-Speed Lock")]
    [Tooltip("How fast (normalized-time units / sec) currentNormTime returns to the centerLine (gap midpoint between leftRange and rightRange) when the low-speed lock engages.")]
    [SerializeField] float lowSpeedCenterReturnSpeed = 2f;
    [Tooltip("Defines the upper bound of the oscillation fade as a multiple of the death threshold. amp=0 at threshold, amp=1 at [threshold × this]. Higher = oscillation fades earlier during slowdown (amplitude already near zero well before the lock kicks in).")]
    [SerializeField] float oscFadeUpperThresholdMultiplier = 3f;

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

        // The centerLine is the gap midpoint between leftRange and rightRange — the natural
        // neutral pose of the animation. Used by both the lock below (parking position) and
        // the oscillation fade above the threshold (collapse target), so the two converge to
        // the same value and the transition into the lock is seamless.
        float centerLine = (leftRange.y + rightRange.x) * 0.5f;

        // Low-speed lock: below the death threshold, park the animation at centerLine
        // — no movement scrub, no joystick oscillation, no side blend. Matches the lean snap in
        // SteerLean so all "below death" visuals freeze together.
        float velocityMag = Projectile.Instance.GetProjectileVelocity();
        bool belowLowSpeedLock = velocityMag < Projectile.Instance.GetVelocityThresholdToActivateRagdoll();
        if (belowLowSpeedLock)
        {
            blend = Mathf.MoveTowards(blend, 0f, blendLerpSpeed * Time.deltaTime);
            sideSign = Mathf.MoveTowards(sideSign, 0f, blendLerpSpeed * Time.deltaTime);
            currentNormTime = Mathf.MoveTowards(currentNormTime, centerLine, lowSpeedCenterReturnSpeed * Time.deltaTime);
            previousFlatPos = currFlat;
            oscPhase = 0f;
            animator.speed = 0f;
            animator.Play(targetStateHash, targetLayer, currentNormTime);
            isOverriding = true;
            return;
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

            // Speed-based oscillation amplitude: contract the slice toward centerLine (gap
            // midpoint between leftRange and rightRange) as speed drops toward the death
            // threshold. amp=0 at threshold (hands off seamlessly to the hard low-speed lock
            // above — both park at centerLine), amp=1 at [threshold × oscFadeUpperThresholdMultiplier].
            // Multiplier controls how wide the fade band is — higher means amplitude reaches 0
            // earlier in the slowdown rather than snapping right at the threshold.
            float fadeLower = Projectile.Instance.GetVelocityThresholdToActivateRagdoll();
            float fadeUpper = fadeLower * oscFadeUpperThresholdMultiplier;
            float oscAmplitude = fadeUpper > fadeLower
                ? Mathf.Clamp01(Mathf.InverseLerp(fadeLower, fadeUpper, velocityMag))
                : 1f;
            slice.x = Mathf.Lerp(centerLine, slice.x, oscAmplitude);
            slice.y = Mathf.Lerp(centerLine, slice.y, oscAmplitude);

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
