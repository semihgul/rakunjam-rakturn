
using UnityEngine;

public class CharacterIK : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    public Transform lookTarget;


    [Range (0,1)] public float headLookWeight = 1f;

    [Range (0,1)] public float handIKWeight = 0.4f;
    public float handFollowSpeed = 4f;

   Animator animator;
   Vector3 smoothedHandTarget;
    void Awake()
    {
        animator = GetComponent<Animator>();
        if (lookTarget != null) smoothedHandTarget = lookTarget.position;
    }
    void OnAnimatorIK(int layer)
    {
        if (lookTarget == null) return;

        animator.SetLookAtWeight(headLookWeight, 0f, 1f, 0f);
        animator.SetLookAtPosition(lookTarget.position);

        smoothedHandTarget = Vector3.Lerp(
            smoothedHandTarget,
            lookTarget.position,
            Time.deltaTime * handFollowSpeed
        );

        animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, handIKWeight);
        animator.SetIKPosition(AvatarIKGoal.LeftHand, smoothedHandTarget);
        animator.SetIKPositionWeight(AvatarIKGoal.RightHand, handIKWeight);
        animator.SetIKPosition(AvatarIKGoal.RightHand, smoothedHandTarget);
    }

}

