using UnityEngine;

/// <summary>
/// MEJORA - Efecto de "explosión" de partículas hecho con cubitos (sin ParticleSystem).
/// Uso: PopEffect.Spawn(posición, material);
/// </summary>
public class PopEffect : MonoBehaviour
{
    private Vector3 velocity;
    private float life;
    private float maxLife;
    private Vector3 startScale;

    public static void Spawn(Vector3 position, Material material, int pieces = 10)
    {
        for (int i = 0; i < pieces; i++)
        {
            GameObject piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
            piece.name = "Particula";
            DestroyImmediate(piece.GetComponent<Collider>()); // no queremos que choque con nada
            piece.transform.position = position;
            piece.transform.localScale = Vector3.one * Random.Range(0.12f, 0.22f);
            piece.transform.rotation = Random.rotation;
            if (material != null) piece.GetComponent<Renderer>().sharedMaterial = material;

            var fx = piece.AddComponent<PopEffect>();
            Vector3 dir = Random.insideUnitSphere;
            dir.y = Mathf.Abs(dir.y) + 0.6f;
            fx.velocity = dir.normalized * Random.Range(3f, 6f);
            fx.maxLife = Random.Range(0.45f, 0.75f);
            fx.startScale = piece.transform.localScale;
        }
    }

    private void Update()
    {
        life += Time.deltaTime;
        velocity += Physics.gravity * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
        transform.Rotate(360f * Time.deltaTime, 200f * Time.deltaTime, 0f);
        transform.localScale = startScale * Mathf.Clamp01(1f - life / maxLife);

        if (life >= maxLife) Destroy(gameObject);
    }
}
