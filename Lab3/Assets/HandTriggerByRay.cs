using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HandTriggerByRay : MonoBehaviour
{
    public Animator handAnimator;
    public XRRayInteractor rayInteractor;

    private bool wasRayActive;

    void Update()
    {
        // verificãm dacã ray-ul este activ (adicã linia albã e vizibilã)
        bool isRayActive = rayInteractor.enabled;

        if (isRayActive != wasRayActive)
        {
            wasRayActive = isRayActive;
            handAnimator.SetBool("IsTriggering", isRayActive);
        }
    }
}
