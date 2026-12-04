using UnityEngine;

/// <summary>
/// MEJORA - Decoración: las nubes avanzan despacio y, al salir por un lado, vuelven por el otro.
/// También sirve para hacer flotar suavemente cualquier objeto (bobHeight).
/// </summary>
public class CloudDrift : MonoBehaviour
{
    [SerializeField] private float speed = 1.5f;       // metros por segundo en X
    [SerializeField] private float limit = 110f;       // de -limit a +limit
    [SerializeField] private float bobHeight = 0.4f;
    [SerializeField] private float bobSpeed = 0.3f;

    private float baseY;
    private float phase;

    private void Start()
    {
        baseY = transform.position.y;
        phase = Random.value * 10f;
    }

    private void Update()
    {
        Vector3 p = transform.position;
        p.x += speed * Time.unscaledDeltaTime; // se mueven también en pausa: el cielo nunca se detiene
        if (p.x > limit) p.x = -limit;
        if (p.x < -limit) p.x = limit;
        p.y = baseY + Mathf.Sin(Time.unscaledTime * bobSpeed + phase) * bobHeight;
        transform.position = p;
    }
}
