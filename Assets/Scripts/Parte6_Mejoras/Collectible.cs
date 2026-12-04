using UnityEngine;

public enum CollectibleType
{
    Coin,        // moneda dorada: +10 puntos
    Heart,       // corazón: +1 vida
    SpeedBoost,  // rayo: super velocidad unos segundos
    Freeze       // cristal de hielo: congela a todos los enemigos
}

/// <summary>
/// MEJORA - Objeto que se recoge al tocarlo: monedas y power-ups.
/// Gira y flota para llamar la atención. El LevelManager decide qué pasa al recogerlo.
/// Necesita un Collider marcado como "Is Trigger".
/// </summary>
public class Collectible : MonoBehaviour
{
    public CollectibleType type = CollectibleType.Coin;

    [SerializeField] private float spinSpeed = 120f;   // grados por segundo
    [SerializeField] private float bobHeight = 0.25f;  // cuánto sube y baja
    [SerializeField] private float bobSpeed = 2.5f;

    private Vector3 basePosition;
    private float phase;

    private void Start()
    {
        basePosition = transform.position;
        phase = Random.value * Mathf.PI * 2f; // así no flotan todos sincronizados
    }

    private void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        transform.position = basePosition + Vector3.up * Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Si el LevelManager dice que no se puede recoger (ej. vida llena), se queda
        if (LevelManager.Instance != null && !LevelManager.Instance.OnCollected(this, other.gameObject))
            return;

        Renderer rend = GetComponentInChildren<Renderer>();
        PopEffect.Spawn(transform.position, rend != null ? rend.sharedMaterial : null);
        Destroy(gameObject);
    }
}
