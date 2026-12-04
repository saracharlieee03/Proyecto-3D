using UnityEngine;

/// <summary>
/// MEJORA - Animación por código para el gatito y los perritos (sin Animator ni modelos externos).
///  - Las patas se balancean al caminar (en diagonal, como un animal de verdad).
///  - El cuerpo rebota al caminar y "respira" cuando está quieto.
///  - La cola se mueve (más rápido cuando corre).
///  - La cabeza se inclina un poco y las orejas se mueven de vez en cuando.
///  - Al saltar se estira y al caer se aplasta un poquito.
/// La velocidad se calcula con lo que se movió el objeto, así sirve también en el menú.
/// </summary>
public class CuteAnimator : MonoBehaviour
{
    [SerializeField] private Transform body;
    [SerializeField] private Transform head;
    [SerializeField] private Transform tail;
    [SerializeField] private Transform[] legs;   // orden: delantera izq, delantera der, trasera izq, trasera der
    [SerializeField] private Transform[] ears;

    [SerializeField] private float legSwing = 40f;
    [SerializeField] private float stepSpeed = 12f;
    [SerializeField] private float bobHeight = 0.06f;
    [SerializeField] private float tailWagAngle = 30f;
    [SerializeField] private float tailWagSpeed = 5f;
    [SerializeField] private float runSpeedReference = 5f; // a esta velocidad la animación va "a tope"

    private Vector3 lastPosition;
    private float smoothSpeed;
    private float walkPhase;
    private float earTimer = 2f;
    private float earTwitch;
    private Vector3 stretch = Vector3.one;

    private Vector3 bodyPos, bodyScale, headPos;
    private Quaternion headRot, tailRot;
    private Quaternion[] legRot, earRot;

    private void Start()
    {
        lastPosition = transform.position;
        if (body != null) { bodyPos = body.localPosition; bodyScale = body.localScale; }
        if (head != null) { headPos = head.localPosition; headRot = head.localRotation; }
        if (tail != null) tailRot = tail.localRotation;

        legRot = new Quaternion[legs != null ? legs.Length : 0];
        for (int i = 0; i < legRot.Length; i++) legRot[i] = legs[i] != null ? legs[i].localRotation : Quaternion.identity;

        earRot = new Quaternion[ears != null ? ears.Length : 0];
        for (int i = 0; i < earRot.Length; i++) earRot[i] = ears[i] != null ? ears[i].localRotation : Quaternion.identity;
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return; // juego en pausa

        // 1) ¿Qué tan rápido nos movemos?
        Vector3 delta = transform.position - lastPosition;
        lastPosition = transform.position;
        float verticalSpeed = delta.y / dt;
        delta.y = 0f;
        float speed = delta.magnitude / dt;
        if (speed > 30f) speed = 0f; // teletransporte (inicio de nivel): lo ignoramos
        smoothSpeed = Mathf.Lerp(smoothSpeed, speed, 10f * dt);
        float move = Mathf.Clamp01(smoothSpeed / runSpeedReference);
        bool walking = move > 0.08f;

        walkPhase += dt * stepSpeed * Mathf.Lerp(0.6f, 1.4f, move);
        float t = Time.time;

        // 2) Patas
        for (int i = 0; i < legRot.Length; i++)
        {
            if (legs[i] == null) continue;
            float offset = (i == 0 || i == 3) ? 0f : Mathf.PI; // pares en diagonal
            float angle = walking ? Mathf.Sin(walkPhase + offset) * legSwing * move : 0f;
            legs[i].localRotation = Quaternion.Slerp(legs[i].localRotation, legRot[i] * Quaternion.Euler(angle, 0f, 0f), 20f * dt);
        }

        // 3) Estirarse al saltar / aplastarse al caer
        Vector3 target = Vector3.one;
        if (verticalSpeed > 1.5f) target = new Vector3(0.9f, 1.15f, 0.9f);
        else if (verticalSpeed < -1.5f) target = new Vector3(1.08f, 0.92f, 1.08f);
        stretch = Vector3.Lerp(stretch, target, 12f * dt);

        // 4) Cuerpo: rebote al caminar, respiración en reposo
        float bob = walking ? Mathf.Abs(Mathf.Sin(walkPhase)) * bobHeight * move : 0f;
        float breathe = 1f + Mathf.Sin(t * 2.2f) * 0.025f * (1f - move);
        if (body != null)
        {
            body.localPosition = bodyPos + Vector3.up * bob;
            body.localScale = Vector3.Scale(bodyScale, new Vector3(stretch.x, stretch.y * breathe, stretch.z));
        }

        // 5) Cabeza: acompaña el rebote y se inclina con curiosidad
        if (head != null)
        {
            head.localPosition = headPos + Vector3.up * bob * 1.3f;
            float tilt = Mathf.Sin(t * 0.8f) * 10f * (1f - move);
            float nod = Mathf.Sin(walkPhase * 2f) * 4f * move;
            head.localRotation = headRot * Quaternion.Euler(nod, 0f, tilt);
        }

        // 6) Cola: se mueve de lado a lado
        if (tail != null)
        {
            float wag = Mathf.Sin(t * tailWagSpeed * (1f + move * 1.5f)) * tailWagAngle;
            tail.localRotation = Quaternion.Euler(0f, wag, 0f) * tailRot;
        }

        // 7) Orejas: un "tic" de vez en cuando
        earTimer -= dt;
        if (earTimer <= 0f) { earTwitch = 1f; earTimer = Random.Range(1.5f, 4f); }
        earTwitch = Mathf.MoveTowards(earTwitch, 0f, dt * 5f);
        for (int i = 0; i < earRot.Length; i++)
        {
            if (ears[i] == null) continue;
            float side = i % 2 == 0 ? 1f : -1f;
            ears[i].localRotation = earRot[i] * Quaternion.Euler(0f, 0f, Mathf.Sin(earTwitch * Mathf.PI * 3f) * 15f * side);
        }
    }
}
