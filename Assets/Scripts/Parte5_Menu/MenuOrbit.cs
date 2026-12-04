using UnityEngine;

/// <summary>
/// PARTE 5 - Decoración del menú principal: hace que un objeto corra en círculo.
/// En el menú la cápsula roja persigue a la verde dando vueltas.
/// </summary>
public class MenuOrbit : MonoBehaviour
{
    [SerializeField] private Vector3 center = Vector3.zero;
    [SerializeField] private float radius = 5f;
    [SerializeField] private float degreesPerSecond = 45f;
    [SerializeField] private float startAngle = 0f;

    private float angle;

    private void Start()
    {
        angle = startAngle;
    }

    private void Update()
    {
        angle += degreesPerSecond * Time.unscaledDeltaTime;
        float rad = angle * Mathf.Deg2Rad;

        Vector3 newPosition = center + new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)) * radius;
        newPosition.y = transform.position.y;

        Vector3 direction = newPosition - transform.position;
        transform.position = newPosition;
        if (direction.sqrMagnitude > 0.00001f)
            transform.rotation = Quaternion.LookRotation(direction);
    }
}
