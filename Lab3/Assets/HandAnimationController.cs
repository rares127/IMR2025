using UnityEngine;
using UnityEngine.InputSystem;

public class HandAnimationController : MonoBehaviour
{
    public Animator handAnimator;
    public InputActionProperty gripAction;
    public InputActionProperty triggerAction;

    private bool isGrabbing = false;
    private bool isTriggering = false;

    void Update()
    {
        float gripValue = gripAction.action.ReadValue<float>();
        float triggerValue = triggerAction.action.ReadValue<float>();

        // Grab animation
        if (!isGrabbing && gripValue > 0.8f)
        {
            handAnimator.SetTrigger("GrabTrigger");
            isGrabbing = true;
        }
        else if (isGrabbing && gripValue < 0.2f)
        {
            handAnimator.SetTrigger("ReleaseTrigger");
            isGrabbing = false;
        }

        // Trigger finger animation
        if (!isTriggering && triggerValue > 0.8f)
        {
            handAnimator.SetTrigger("TriggerTrigger");
            isTriggering = true;
        }
        else if (isTriggering && triggerValue < 0.2f)
        {
            handAnimator.SetTrigger("ReleaseTrigger");
            isTriggering = false;
        }
    }
}
