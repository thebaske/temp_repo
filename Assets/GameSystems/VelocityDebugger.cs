using BasicCore.Helpers.TrackValue;
using UnityEngine;

public class VelocityDebugger : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private Rigidbody rb;

    private Vector3 _prevVelocity;
    private float _prevSpeed;
    private Vector3 _prevPosition;

    private const string PREFIX = "VDbg/";

    void FixedUpdate()
    {
        if (rb == null) return;

        Vector3 velocity = rb.velocity;
        float speed = velocity.magnitude;
        float dt = Time.fixedDeltaTime;

        // --- Total acceleration (velocity change per frame) ---
        Vector3 totalAccel = (velocity - _prevVelocity) / dt;
        float speedDelta = speed - _prevSpeed;

        // --- Gravity contribution ---
        Vector3 gravityAccel = Physics.gravity;
        // How much gravity projects onto the velocity direction (affects speed magnitude)
        float gravityAlongVelocity = speed > 0.01f
            ? Vector3.Dot(gravityAccel, velocity.normalized)
            : 0f;

        // --- Drag contribution ---
        // Unity applies drag as: velocity *= (1 - drag * dt), so effective deceleration:
        float dragDecel = -rb.drag * speed;
        Vector3 dragAccelVec = rb.drag > 0f ? -rb.drag * velocity : Vector3.zero;

        // --- Collision / contact forces (inferred) ---
        // Total = gravity + drag + external (AddForce) + contact
        // We can't read contact forces directly, so we infer:
        // contactAccel = totalAccel - gravity - dragAccel
        Vector3 inferredContactAccel = totalAccel - gravityAccel - dragAccelVec;
        float contactAlongVelocity = speed > 0.01f
            ? Vector3.Dot(inferredContactAccel, velocity.normalized)
            : inferredContactAccel.magnitude;

        // --- Angular velocity (tensor rotation effects) ---
        Vector3 angularVel = rb.angularVelocity;
        float angularSpeed = angularVel.magnitude;

        // --- Track everything ---
       

        // --- Store for next frame ---
        _prevVelocity = velocity;
        _prevSpeed = speed;
        _prevPosition = rb.position;
    }

    void OnDisable()
    {
        // Clean up tracked values
        TrackValue.Remove($"{PREFIX}Speed");
        TrackValue.Remove($"{PREFIX}SpeedDelta/s");
        TrackValue.Remove($"{PREFIX}Velocity");
        TrackValue.Remove($"{PREFIX}TotalAccel");
        TrackValue.Remove($"{PREFIX}TotalAccelMag");
        TrackValue.Remove($"{PREFIX}GravityOnSpeed");
        TrackValue.Remove($"{PREFIX}DragOnSpeed");
        TrackValue.Remove($"{PREFIX}ContactOnSpeed");
        TrackValue.Remove($"{PREFIX}ContactAccel");
        TrackValue.Remove($"{PREFIX}AngularSpeed");
        TrackValue.Remove($"{PREFIX}AngularVel");
        TrackValue.Remove($"{PREFIX}Drag");
        TrackValue.Remove($"{PREFIX}Mass");
    }

    private static string FmtV3(Vector3 v) => $"({v.x:F2}, {v.y:F2}, {v.z:F2})";
#endif
}
