using com.cyborgAssets.inspectorButtonPro;
using UnityEngine;

public class Swing : MonoBehaviour
{
    [SerializeField] private Rigidbody _seatRigidbody;
    [SerializeField] private HingeJoint _hingeJoint;
    [SerializeField] private float _pushForce = 5f;

    private Vector3 _pushDirection = Vector3.forward;

    [ProButton]
    public void PushSwing()
    {
        float currentAngle = _hingeJoint.angle;

        Vector3 force = currentAngle > 0
            ? transform.TransformDirection(_pushDirection)
            : -transform.TransformDirection(_pushDirection);

        _seatRigidbody.AddForce(force * _pushForce, ForceMode.Impulse);
    }
}