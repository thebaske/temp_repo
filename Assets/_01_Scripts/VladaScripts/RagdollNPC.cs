using UnityEngine;

public class CrowdRagdollActivator : MonoBehaviour
{
    [Header("Ragdoll Settings")]
    [SerializeField] private bool startAsAnimated = true;
    [SerializeField] private float activationForce = 15f;      // push when hit
    [SerializeField] private ForceMode forceMode = ForceMode.Impulse;

    [Header("Tag of the object that activates ragdoll")]
    [SerializeField] private string activatorTag = "Water";  // set to your projectile tag

    private Rigidbody[] ragdollBodies;
    private Animator animator;
    private bool isRagdolled = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        ragdollBodies = GetComponentsInChildren<Rigidbody>();

        SetRagdollState(!startAsAnimated);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag(activatorTag))
        {
            ActivateRagdoll(collision.contacts[0].point, collision.collider);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(activatorTag))
        {
            ActivateRagdoll(transform.position, other);
        }
    }

    private void ActivateRagdoll(Vector3 hitPoint, Component hitter)
    {
        if (isRagdolled) return;

        SetRagdollState(true);
        isRagdolled = true;

        // Optional knockback force
        if (activationForce > 0f && hitter.TryGetComponent(out Rigidbody rb))
        {
            foreach (var body in ragdollBodies)
            {
                Vector3 dir = (body.worldCenterOfMass - hitPoint).normalized;
                body.AddForce(dir * activationForce, forceMode);
            }
        }
    }

    private void SetRagdollState(bool enableRagdoll)
    {
        if (animator != null)
            animator.enabled = !enableRagdoll;

        foreach (var rb in ragdollBodies)
        {
            rb.isKinematic = !enableRagdoll;
            rb.useGravity = enableRagdoll;
        }
    }
}
