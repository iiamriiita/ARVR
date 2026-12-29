using UnityEngine;

// Bonus a (underwater variant): pushes up against gravity so the object sinks slowly,
// like an object in water. Combined with high Linear/Angular Damping on the Rigidbody.
[RequireComponent(typeof(Rigidbody))]
public class Buoyancy : MonoBehaviour
{
    [Range(0f, 1f)]
    [Tooltip("0 = normal gravity, 1 = floats. 0.85 sinks slowly.")]
    public float buoyancy = 0.85f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (rb.isKinematic || !rb.useGravity) return;
        rb.AddForce(-Physics.gravity * buoyancy, ForceMode.Acceleration);
    }
}
