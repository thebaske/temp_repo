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

    [Header("Low-Speed Centering")]
    [Tooltip("Max strength (normalized-time units / sec) of the centering pull that drags currentNormTime toward centerLine. Scaled each frame by centerWeight * (1 - blend), so the pull is gentle at high speed, fully engaged near zero speed, and steps aside while the joystick is held so it doesn't crush the residual oscillation.")]
    [SerializeField] float lowSpeedCenterReturnSpeed = 2f;
    [Tooltip("Defines the upper bound of the oscillation fade as a multiple of the death threshold. Oscillation amplitude is 1 at [threshold × this] and tapers linearly toward minOscAmplitude at speed 0 — so at the death threshold, amplitude ≈ max(minOscAmplitude, 1/this). Raise to make low-speed wobble shrink faster.")]
    [SerializeField] float oscFadeUpperThresholdMultiplier = 3f;
    [Tooltip("Floor for oscillation amplitude. The slice never collapses fully to centerLine — it retains at least this fraction of full width even at zero speed, producing a residual 'breathing' wobble instead of a hard snap. 0 = original behavior (full collapse); 0.05–0.15 = subtle but visible idle wobble.")]
    [SerializeField, Range(0f, 1f)] float minOscAmplitude = 0.1f;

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
        // neutral pose of the animation. Used as the collapse target for both the oscillation
        // slice (as amplitude → 0) and the centering pull (as speed → 0), so they converge
        // smoothly on the same point with no hard handoff.
        float centerLine = (leftRange.y + rightRange.x) * 0.5f;

        // centerWeight: 1 at speed 0, fades linearly to 0 at fadeUpper. Drives both the
        // oscillation amplitude collapse (1 - centerWeight) and the centering pull below,
        // so the slice fade and the centering arc share one curve. No hard lock — at very low
        // speed the slice is collapsed to ~centerLine and the centering pull is at max
        // strength, which produces a soft settle instead of a snap.
        float velocityMag = Projectile.Instance.GetProjectileVelocity();
        float ragdollThreshold = Projectile.Instance.GetVelocityThresholdToActivateRagdoll();
        float fadeUpper = ragdollThreshold * oscFadeUpperThresholdMultiplier;
        float centerWeight = fadeUpper > 0f
            ? 1f - Mathf.Clamp01(velocityMag / fadeUpper)
            : 0f;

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

            // Speed-based oscillation amplitude: contract the slice toward centerLine as
            // speed drops. amp=1 at fadeUpper, tapers linearly toward minOscAmplitude at
            // speed 0 — so the slice never fully collapses; it keeps a small residual width
            // for a "still breathing" wobble. Shares centerWeight with the centering pull so
            // amplitude collapse and centering arc stay locked to one curve.
            float oscAmplitude = Mathf.Max(minOscAmplitude, 1f - centerWeight);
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

        // Centering pull: drag currentNormTime along the shortest arc toward centerLine,
        // scaled by centerWeight (strong at low speed) AND (1 - blend) (stand down while the
        // joystick is held). The blend factor matters once minOscAmplitude > 0: without it,
        // the centering pull at low speed would crush the residual oscillation back to dead
        // center every frame. When the joystick is held the slice logic above already owns
        // centering via amplitude collapse; when released, this pull takes over to settle
        // the pose.
        float centeringPullStep = lowSpeedCenterReturnSpeed * centerWeight * (1f - blend) * Time.deltaTime;
        if (centeringPullStep > 0f)
        {
            currentNormTime = MoveTowardsCircular(currentNormTime, centerLine, centeringPullStep);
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

    static float MoveTowardsCircular(float current, float target, float maxDelta)
    {
        float delta = Mathf.Repeat(target - current + 0.5f, 1f) - 0.5f;
        if (Mathf.Abs(delta) <= maxDelta) return Mathf.Repeat(target, 1f);
        return Mathf.Repeat(current + Mathf.Sign(delta) * maxDelta, 1f);
    }
}
