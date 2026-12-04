using UnityEngine;

/// <summary>
/// MEJORA - Trampa de pinchos que sale y se esconde cada cierto tiempo.
///  1) Escondidos (seguro pasar).
///  2) Aviso: la base se pone naranja y parpadea.
///  3) Fuera: los pinchos hacen daño.
/// </summary>
public class SpikeTrap : MonoBehaviour
{
    [SerializeField] private Transform spikes;          // objeto hijo con los pinchos
    [SerializeField] private Hazard hazard;             // trigger de daño
    [SerializeField] private Renderer baseRenderer;     // la placa del suelo (para el aviso)

    [SerializeField] private float hiddenTime = 2.2f;
    [SerializeField] private float warningTime = 0.7f;
    [SerializeField] private float activeTime = 1.3f;
    [SerializeField] private float hiddenY = -0.6f;     // altura local escondidos
    [SerializeField] private float shownY = 0.35f;      // altura local fuera
    [SerializeField] private float timeOffset = 0f;     // para que no salgan todas a la vez

    [SerializeField] private Color normalColor = new Color(0.30f, 0.30f, 0.33f);
    [SerializeField] private Color warningColor = new Color(1f, 0.55f, 0.1f);

    private float timer;

    private void Start()
    {
        timer = timeOffset;
    }

    private void Update()
    {
        float cycle = hiddenTime + warningTime + activeTime;
        timer = (timer + Time.deltaTime) % cycle;

        bool warning = timer >= hiddenTime && timer < hiddenTime + warningTime;
        bool active = timer >= hiddenTime + warningTime;

        // Movemos los pinchos suavemente hacia su altura objetivo
        if (spikes != null)
        {
            Vector3 p = spikes.localPosition;
            float targetY = active ? shownY : hiddenY;
            p.y = Mathf.MoveTowards(p.y, targetY, (active ? 12f : 3f) * Time.deltaTime);
            spikes.localPosition = p;
        }

        if (hazard != null) hazard.Active = active;

        if (baseRenderer != null)
        {
            bool blink = warning && Mathf.Repeat(timer * 8f, 1f) > 0.5f;
            baseRenderer.material.color = (blink || active) ? warningColor : normalColor;
        }
    }
}
