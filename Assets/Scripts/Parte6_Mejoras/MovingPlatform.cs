using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// MEJORA - Plataforma que se mueve entre su posición inicial y (inicial + offset).
/// Sirve como ascensor (offset vertical) o como puente móvil (offset horizontal).
/// Si el jugador está encima, lo lleva consigo.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new Vector3(0f, 4f, 0f);
    [SerializeField] private float speed = 1.5f;     // metros por segundo
    [SerializeField] private float waitTime = 1f;    // pausa en cada extremo

    private Rigidbody rb;
    private Collider col;
    private Vector3 pointA, pointB;
    private float progress;     // 0 = en A, 1 = en B
    private int direction = 1;
    private float waitTimer;
    private readonly List<Rigidbody> riders = new List<Rigidbody>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        col = GetComponent<Collider>();

        pointA = transform.position;
        pointB = pointA + offset;
    }

    private void FixedUpdate()
    {
        Vector3 before = rb.position;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
        }
        else
        {
            float distance = Mathf.Max(0.01f, offset.magnitude);
            progress += direction * speed * Time.fixedDeltaTime / distance;
            if (progress >= 1f) { progress = 1f; direction = -1; waitTimer = waitTime; }
            if (progress <= 0f) { progress = 0f; direction = 1;  waitTimer = waitTime; }
        }

        Vector3 next = Vector3.Lerp(pointA, pointB, Mathf.SmoothStep(0f, 1f, progress));
        rb.MovePosition(next);

        // Llevamos a los pasajeros en horizontal (en vertical ya los empuja la física)
        Vector3 delta = next - before;
        delta.y = 0f;
        foreach (var rider in riders)
            if (rider != null) rider.position += delta;
        riders.Clear();
    }

    private void OnCollisionStay(Collision collision)
    {
        Rigidbody other = collision.rigidbody;
        if (other == null || col == null) return;
        // Solo cuenta si está ENCIMA de la plataforma
        if (other.position.y > col.bounds.max.y && !riders.Contains(other))
            riders.Add(other);
    }
}
