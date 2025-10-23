using UnityEngine;
using UnityEngine.InputSystem;

public class RightHandAnimationController : MonoBehaviour
{
    public Animator handAnimator;
    public InputActionProperty gripAction;

    void Update()
    {
        float gripValue = gripAction.action.ReadValue<float>();

        bool isGrabbing = gripValue > 0.5f;
        handAnimator.SetBool("IsGrabbing", isGrabbing);

    }
}
