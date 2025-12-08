using UnityEngine;

public class SimpleHandGrip : MonoBehaviour
{
    [Header("Hand bones")]
    public Transform leftHandBone;
    public Transform rightHandBone;

    [Header("Grip targets on glider")]
    public Transform leftGripTarget;
    public Transform rightGripTarget;

    [Header("Settings")]
    public float followSpeed = 10f;

    private bool _active = true;

    private void LateUpdate()
    {
        if (!_active)
            return;

        if (leftHandBone != null && leftGripTarget != null)
        {
            leftHandBone.position = Vector3.Lerp(
                leftHandBone.position,
                leftGripTarget.position,
                Time.deltaTime * followSpeed);

            leftHandBone.rotation = Quaternion.Slerp(
                leftHandBone.rotation,
                leftGripTarget.rotation,
                Time.deltaTime * followSpeed);
        }

        if (rightHandBone != null && rightGripTarget != null)
        {
            rightHandBone.position = Vector3.Lerp(
                rightHandBone.position,
                rightGripTarget.position,
                Time.deltaTime * followSpeed);
        }
    }

    public void SetActive(bool value)
    {
        _active = value;
        enabled = value;      // when false, LateUpdate stops completely
    }
}
