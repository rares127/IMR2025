using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HandTriggerOnRayColor : MonoBehaviour
{
    public Animator handAnimator;
    public XRRayInteractor rayInteractor;

    private bool lastState = false;

    void Update()
    {
        if (rayInteractor == null || handAnimator == null)
            return;

        bool hasHit = rayInteractor.TryGetHitInfo(out _, out _, out _, out _);

        if (hasHit && !lastState)
        {
            handAnimator.SetBool("IsTriggering", true);
            lastState = true;
        }
        else if (!hasHit && lastState)
        {
            handAnimator.SetBool("IsTriggering", false);
            lastState = false;
        }
    }
}
