using UnityEngine;

public class PlaceholderBody : MonoBehaviour
{
    public Transform lookTarget;
    public Transform head;
    public Transform leftHand;
    public Transform rightHand;

    [Range(1, 30)] public float headTurnSpeed = 20f;
    [Range(0, 1)]  public float headWeight = 1f;

    [Range(1, 30)] public float handTurnSpeed = 5f;
    [Range(0, 1)]  public float handWeight = 0.3f;

    Quaternion headRest, leftHandRest, rightHandRest;

    void Start()
    {
        if (head)      headRest      = head.rotation;
        if (leftHand)  leftHandRest  = leftHand.rotation;
        if (rightHand) rightHandRest = rightHand.rotation;
    }

    void Update()
    {
        if (lookTarget == null) return;
        AimAt(head,      headRest,      headTurnSpeed, headWeight);
        AimAt(leftHand,  leftHandRest,  handTurnSpeed, handWeight);
        AimAt(rightHand, rightHandRest, handTurnSpeed, handWeight);
    }

    void AimAt(Transform t, Quaternion rest, float turnSpeed, float weight)
    {
        if (t == null) return;
        Vector3 dir = lookTarget.position - t.position;
        if (dir.sqrMagnitude < 0.0001f) return;

        Quaternion fullTarget    = Quaternion.LookRotation(dir);
        Quaternion partialTarget = Quaternion.Slerp(rest, fullTarget, weight);

        t.rotation = Quaternion.Slerp(t.rotation, partialTarget, Time.deltaTime * turnSpeed);
    }
}
