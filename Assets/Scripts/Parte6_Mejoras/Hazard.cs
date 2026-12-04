using UnityEngine;

/// <summary>
/// MEJORA - Obstáculo que hace daño al tocarlo (aspas giratorias, pinchos...).
/// Necesita un Collider con "Is Trigger". Empuja al jugador lejos del obstáculo.
/// Gracias a la invulnerabilidad de PlayerHealth no quita toda la vida de golpe.
/// </summary>
public class Hazard : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float knockback = 7f;

    // Los pinchos lo encienden y apagan
    public bool Active = true;

    private Collider col;

    private void Awake()
    {
        col = GetComponent<Collider>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (!Active || !other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health == null) return;

        // Empujamos desde el punto del obstáculo más cercano al jugador
        Vector3 source = col != null ? col.ClosestPoint(other.transform.position) : transform.position;
        if ((source - other.transform.position).sqrMagnitude < 0.0001f) source = transform.position;

        health.TakeDamage(damage, source, knockback);
    }
}
