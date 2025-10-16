using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Rigidbody))]
public class SimpleThrow : MonoBehaviour
{
    private XRGrabInteractable grab;
    private Rigidbody rb;

    public float throwForce = 5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grab = GetComponent<XRGrabInteractable>();

        grab.selectExited.AddListener(OnRelease);
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        Vector3 direction = Camera.main.transform.forward;
        rb.AddForce(direction * throwForce, ForceMode.VelocityChange);
    }
}
