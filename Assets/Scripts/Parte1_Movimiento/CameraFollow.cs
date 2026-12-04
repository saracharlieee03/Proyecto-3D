using UnityEngine;

/// <summary>
/// PARTE 1 - Cámara que sigue al jugador desde atrás y arriba.
/// Ponlo en la Main Camera y arrastra al jugador en "target".
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;                       // el jugador
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -7f); // distancia desde el jugador
    [SerializeField] private float smoothSpeed = 5f;                 // suavizado del seguimiento
    [SerializeField] private float lookHeight = 1f;                  // MEJORA: a qué altura del jugador mira

    // LateUpdate se ejecuta DESPUÉS de que todo se haya movido en el frame,
    // así la cámara no "tiembla" al seguir al jugador.
    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * lookHeight);
    }
}
