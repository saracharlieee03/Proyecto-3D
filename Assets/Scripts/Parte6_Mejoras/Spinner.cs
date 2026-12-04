using UnityEngine;

/// <summary>
/// MEJORA - Obstáculo dinámico: hace girar el objeto sin parar (aspa giratoria).
/// Usa un Rigidbody "kinematic" para que la física detecte bien los choques al girar.
/// La barra hija tiene un Hazard: ¡hay que SALTARLA!
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Spinner : MonoBehaviour
{
    [SerializeField] private Vector3 axis = Vector3.up;
    [SerializeField] private float degreesPerSecond = 90f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void FixedUpdate()
    {
        Quaternion step = Quaternion.Euler(axis * degreesPerSecond * Time.fixedDeltaTime);
        rb.MoveRotation(rb.rotation * step);
    }
}
