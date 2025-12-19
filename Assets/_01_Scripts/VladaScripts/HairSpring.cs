using UnityEngine;

public class FakeHairSpring : MonoBehaviour
{
    [Header("Bones")]
    public Transform rootBone;     // first hair bone (attached to head)
    public Transform tipBone;      // last hair bone (tip). If null, auto-detect last child.

    [Header("Spring Feel")]
    [Range(0f, 1f)] public float stiffness = 0.25f;   // higher = follows faster
    public float damping = 8f;                        // higher = less wobble
    public float maxAngle = 35f;                      // clamp bend
    public float gravityBend = 0.4f;                  // extra bend downward
    public Vector3 localBendAxis = Vector3.right;     // axis to bend around in local space

    [Header("Chain")]
    [Tooltip("If true, will affect the whole chain from root to tip (recommended).")]
    public bool driveChain = true;

    [Tooltip("How much the tip influences intermediate bones. 0 = only root, 1 = full gradient.")]
    [Range(0f, 1f)] public float chainStrength = 1f;

    [Header("Runtime")]
    public bool isEnabled = true;

    Transform[] chain;
    Quaternion[] baseLocalRots;

    Vector3 vel;                 // spring velocity (angle space)
    Vector3 springDirWorld;       // smoothed direction

    void Awake()
    {
        if (rootBone == null) rootBone = transform;
        if (tipBone == null) tipBone = GetLastChild(rootBone);

        BuildChain();
        CacheBaseRotations();

        springDirWorld = rootBone.forward; // initial direction guess
    }

    void LateUpdate()
    {
        if (!isEnabled || rootBone == null) return;

        // Desired direction: follow the root's forward, but with a little "down bend"
        Vector3 desiredDir = rootBone.forward;
        desiredDir = Vector3.Slerp(desiredDir, Vector3.down, Mathf.Clamp01(gravityBend));
        desiredDir.Normalize();

        // Spring toward desired direction (critically damp-ish)
        // We treat direction smoothing like a spring in world space
        Vector3 currentDir = springDirWorld;
        Vector3 toTarget = (desiredDir - currentDir);

        // pseudo-acceleration
        Vector3 accel = toTarget * (stiffness * 60f) - vel * (damping * 0.1f);
        vel += accel * Time.deltaTime;
        springDirWorld = (currentDir + vel * Time.deltaTime).normalized;

        // Convert smoothed direction into a rotation relative to root
        Quaternion targetWorldRot = Quaternion.LookRotation(springDirWorld, rootBone.up);

        // Clamp bending angle relative to root orientation
        float angle = Quaternion.Angle(rootBone.rotation, targetWorldRot);
        if (angle > maxAngle)
        {
            float t = maxAngle / angle;
            targetWorldRot = Quaternion.Slerp(rootBone.rotation, targetWorldRot, t);
        }

        ApplyToChain(targetWorldRot);
    }

    void ApplyToChain(Quaternion targetWorldRot)
    {
        if (chain == null || chain.Length == 0) return;

        // We apply rotations as offsets from the animated pose (baseLocalRots)
        // That means Animator can still do its thing, and we add wobble on top.
        for (int i = 0; i < chain.Length; i++)
        {
            if (!driveChain && chain[i] != rootBone) continue;

            float t = (chain.Length <= 1) ? 1f : (float)i / (chain.Length - 1);
            float strength = driveChain ? Mathf.Lerp(0.2f, 1f, t) * chainStrength : 1f;

            // compute world rotation we want for this bone
            Quaternion animatedWorld = chain[i].parent ? chain[i].parent.rotation * baseLocalRots[i] : baseLocalRots[i];
            Quaternion blendedWorld = Quaternion.Slerp(animatedWorld, targetWorldRot, strength);

            // set local to keep hierarchy consistent
            if (chain[i].parent)
                chain[i].localRotation = Quaternion.Inverse(chain[i].parent.rotation) * blendedWorld;
            else
                chain[i].rotation = blendedWorld;
        }
    }

    void BuildChain()
    {
        // collect bones from root to tip by walking children
        if (rootBone == null) return;

        // If tip is not in root hierarchy, fallback to root only
        if (tipBone == null || !tipBone.IsChildOf(rootBone))
        {
            chain = new[] { rootBone };
            return;
        }

        // Build list by walking from tip up to root then reverse
        System.Collections.Generic.List<Transform> list = new();
        Transform t = tipBone;
        while (t != null)
        {
            list.Add(t);
            if (t == rootBone) break;
            t = t.parent;
        }
        list.Reverse();
        chain = list.ToArray();
    }

    void CacheBaseRotations()
    {
        baseLocalRots = new Quaternion[chain.Length];
        for (int i = 0; i < chain.Length; i++)
            baseLocalRots[i] = chain[i].localRotation;
    }

    Transform GetLastChild(Transform t)
    {
        Transform cur = t;
        while (cur.childCount > 0) cur = cur.GetChild(0);
        return cur;
    }

    // Call this from your ragdoll activator
    public void SetEnabled(bool enabled)
    {
        isEnabled = enabled;
        if (enabled)
        {
            vel = Vector3.zero;
            springDirWorld = rootBone ? rootBone.forward : Vector3.forward;
            CacheBaseRotations(); // recache in case animator pose changed a lot
        }
    }
}
