using UnityEngine;

/// <summary>
/// MEJORA - Arma el GATITO (jugador) y el PERRITO (enemigo) con piezas simples de Unity
/// (esferas, cápsulas, cubos y cilindros). No necesita modelos 3D externos.
///
/// Todos miran hacia +Z. El "suelo" del personaje está en Y = -1 (igual que la cápsula original),
/// así el salto con Raycast y el resto de scripts siguen funcionando sin cambios.
/// </summary>
public static class ConstructorAnimales
{
    // ---------------- Colores ----------------
    static readonly Color Naranja      = new Color(1f, 0.62f, 0.28f);
    static readonly Color NaranjaRaya  = new Color(0.86f, 0.42f, 0.14f);
    static readonly Color Blanco       = new Color(1f, 0.97f, 0.93f);
    static readonly Color Rosa         = new Color(1f, 0.58f, 0.68f);
    static readonly Color Negro        = new Color(0.10f, 0.08f, 0.10f);
    static readonly Color Turquesa     = new Color(0.10f, 0.78f, 0.72f);
    static readonly Color Dorado       = new Color(1f, 0.80f, 0.20f);
    static readonly Color Beige        = new Color(0.90f, 0.72f, 0.50f);
    static readonly Color Crema        = new Color(1f, 0.92f, 0.80f);
    static readonly Color Cafe         = new Color(0.45f, 0.28f, 0.15f);
    static readonly Color RojoCollar   = new Color(0.90f, 0.15f, 0.15f);

    /// <summary>Crea el gatito. Si conCollider, añade una cápsula para la física.</summary>
    public static GameObject CrearGato(string nombre, Vector3 posicion, bool conCollider)
    {
        Material naranja = ConstructorJuegoMejorado.Mat("Gato_Naranja", Naranja);
        Material raya    = ConstructorJuegoMejorado.Mat("Gato_Raya", NaranjaRaya);
        Material blanco  = ConstructorJuegoMejorado.Mat("Blanco", Blanco);
        Material rosa    = ConstructorJuegoMejorado.Mat("Rosa", Rosa);
        Material negro   = ConstructorJuegoMejorado.Mat("Ojo_Negro", Negro, 0f, 0.95f);
        Material collar  = ConstructorJuegoMejorado.Mat("Collar_Turquesa", Turquesa);
        Material dorado  = ConstructorJuegoMejorado.Mat("Dorado", Dorado, 0.9f, 0.8f);

        GameObject root = CrearRaiz(nombre, posicion, conCollider);
        Transform modelo = Vacio("Modelo", root.transform, Vector3.zero);

        // Cuerpo (pivote que se estira y respira)
        Transform cuerpo = Vacio("Cuerpo", modelo, new Vector3(0f, -0.42f, -0.05f));
        Pieza(PrimitiveType.Sphere, "Torso", cuerpo, Vector3.zero, new Vector3(0.85f, 0.72f, 1.05f), naranja);
        Pieza(PrimitiveType.Sphere, "Barriga", cuerpo, new Vector3(0f, -0.06f, 0.33f), new Vector3(0.55f, 0.45f, 0.5f), blanco);
        for (int i = 0; i < 3; i++)
            Pieza(PrimitiveType.Sphere, "Raya", cuerpo, new Vector3(0f, 0.27f, -0.28f + i * 0.24f), new Vector3(0.72f, 0.14f, 0.13f), raya);

        // Cola levantada con la punta blanca
        Transform cola = Vacio("Cola", cuerpo, new Vector3(0f, 0.05f, -0.48f));
        Pieza(PrimitiveType.Capsule, "ColaPieza", cola, new Vector3(0f, 0.28f, -0.12f), new Vector3(0.14f, 0.32f, 0.14f), naranja,
              new Vector3(-25f, 0f, 0f));
        Pieza(PrimitiveType.Sphere, "PuntaCola", cola, new Vector3(0f, 0.57f, -0.25f), Vector3.one * 0.17f, blanco);

        // Patitas con calcetines blancos
        Transform[] patas = new Transform[4];
        Vector3[] posPatas = { new Vector3(-0.24f, -0.62f, 0.27f), new Vector3(0.24f, -0.62f, 0.27f),
                               new Vector3(-0.24f, -0.62f, -0.3f), new Vector3(0.24f, -0.62f, -0.3f) };
        for (int i = 0; i < 4; i++)
        {
            patas[i] = Vacio("Pata_" + (i + 1), modelo, posPatas[i]);
            Pieza(PrimitiveType.Capsule, "Pierna", patas[i], new Vector3(0f, -0.15f, 0f), new Vector3(0.24f, 0.18f, 0.24f), naranja);
            Pieza(PrimitiveType.Sphere, "Patita", patas[i], new Vector3(0f, -0.3f, 0.03f), new Vector3(0.24f, 0.18f, 0.27f), blanco);
        }

        // Cabeza grande (estilo "chibi")
        Transform cabeza = Vacio("Cabeza", modelo, new Vector3(0f, 0f, 0.32f));
        Pieza(PrimitiveType.Sphere, "Craneo", cabeza, Vector3.zero, new Vector3(0.9f, 0.8f, 0.8f), naranja);
        Pieza(PrimitiveType.Sphere, "Hocico", cabeza, new Vector3(0f, -0.14f, 0.31f), new Vector3(0.42f, 0.26f, 0.25f), blanco);
        Pieza(PrimitiveType.Sphere, "Nariz", cabeza, new Vector3(0f, -0.06f, 0.43f), new Vector3(0.11f, 0.07f, 0.07f), rosa);
        Ojos(cabeza, negro, blanco, 0.18f, 0.06f, 0.33f, new Vector3(0.17f, 0.21f, 0.12f));
        Pieza(PrimitiveType.Sphere, "Mejilla_I", cabeza, new Vector3(-0.3f, -0.09f, 0.28f), new Vector3(0.14f, 0.08f, 0.06f), rosa);
        Pieza(PrimitiveType.Sphere, "Mejilla_D", cabeza, new Vector3(0.3f, -0.09f, 0.28f), new Vector3(0.14f, 0.08f, 0.06f), rosa);
        for (int s = -1; s <= 1; s += 2)
        {
            Pieza(PrimitiveType.Cube, "Bigote", cabeza, new Vector3(0.33f * s, -0.1f, 0.35f), new Vector3(0.32f, 0.015f, 0.015f), negro,
                  new Vector3(0f, 0f, 8f * s));
            Pieza(PrimitiveType.Cube, "Bigote", cabeza, new Vector3(0.33f * s, -0.15f, 0.35f), new Vector3(0.32f, 0.015f, 0.015f), negro,
                  new Vector3(0f, 0f, -6f * s));
        }
        Pieza(PrimitiveType.Cube, "RayaFrente", cabeza, new Vector3(-0.08f, 0.27f, 0.27f), new Vector3(0.05f, 0.12f, 0.05f), raya);
        Pieza(PrimitiveType.Cube, "RayaFrente", cabeza, new Vector3(0f, 0.3f, 0.26f), new Vector3(0.05f, 0.14f, 0.05f), raya);
        Pieza(PrimitiveType.Cube, "RayaFrente", cabeza, new Vector3(0.08f, 0.27f, 0.27f), new Vector3(0.05f, 0.12f, 0.05f), raya);

        // Orejas puntiagudas (un cubo girado 45° medio enterrado parece un triángulo)
        Transform[] orejas = new Transform[2];
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? -1f : 1f;
            orejas[i] = Vacio("Oreja", cabeza, new Vector3(0.24f * s, 0.28f, 0f));
            orejas[i].localRotation = Quaternion.Euler(0f, 0f, -15f * s);
            Pieza(PrimitiveType.Cube, "OrejaPieza", orejas[i], new Vector3(0f, 0.08f, 0f), new Vector3(0.25f, 0.25f, 0.08f), naranja,
                  new Vector3(0f, 0f, 45f));
            Pieza(PrimitiveType.Cube, "OrejaRosa", orejas[i], new Vector3(0f, 0.07f, 0.02f), new Vector3(0.15f, 0.15f, 0.07f), rosa,
                  new Vector3(0f, 0f, 45f));
        }

        // Collar con cascabel dorado
        Pieza(PrimitiveType.Cylinder, "Collar", modelo, new Vector3(0f, -0.27f, 0.2f), new Vector3(0.62f, 0.035f, 0.62f), collar);
        Pieza(PrimitiveType.Sphere, "Cascabel", modelo, new Vector3(0f, -0.34f, 0.5f), Vector3.one * 0.12f, dorado);

        Animar(root, cuerpo, cabeza, cola, patas, orejas);
        return root;
    }

    /// <summary>
    /// Crea un perrito. Devuelve el collar (cambia de color según el estado) y el signo "!" de alerta.
    /// </summary>
    public static GameObject CrearPerro(string nombre, Vector3 posicion, bool conCollider,
                                        out Renderer collarRenderer, out GameObject alerta)
    {
        Material beige  = ConstructorJuegoMejorado.Mat("Perro_Beige", Beige);
        Material crema  = ConstructorJuegoMejorado.Mat("Perro_Crema", Crema);
        Material cafe   = ConstructorJuegoMejorado.Mat("Perro_Cafe", Cafe);
        Material blanco = ConstructorJuegoMejorado.Mat("Blanco", Blanco);
        Material rosa   = ConstructorJuegoMejorado.Mat("Rosa", Rosa);
        Material negro  = ConstructorJuegoMejorado.Mat("Ojo_Negro", Negro, 0f, 0.95f);
        Material rojo   = ConstructorJuegoMejorado.Mat("Collar_Rojo", RojoCollar);
        Material dorado = ConstructorJuegoMejorado.Mat("Dorado", Dorado, 0.9f, 0.8f);
        Material alertM = ConstructorJuegoMejorado.Mat("Alerta", new Color(1f, 0.2f, 0.15f), 0f, 0.5f, new Color(1f, 0.1f, 0.05f) * 1.5f);

        GameObject root = CrearRaiz(nombre, posicion, conCollider);
        Transform modelo = Vacio("Modelo", root.transform, Vector3.zero);
        modelo.localScale = Vector3.one * 1.05f;

        Transform cuerpo = Vacio("Cuerpo", modelo, new Vector3(0f, -0.4f, -0.05f));
        Pieza(PrimitiveType.Sphere, "Torso", cuerpo, Vector3.zero, new Vector3(0.9f, 0.75f, 1.2f), beige);
        Pieza(PrimitiveType.Sphere, "Pecho", cuerpo, new Vector3(0f, -0.05f, 0.38f), new Vector3(0.55f, 0.5f, 0.45f), crema);
        Pieza(PrimitiveType.Sphere, "Mancha_1", cuerpo, new Vector3(0.36f, 0.1f, -0.15f), new Vector3(0.2f, 0.32f, 0.4f), cafe);
        Pieza(PrimitiveType.Sphere, "Mancha_2", cuerpo, new Vector3(-0.3f, 0.18f, 0.15f), new Vector3(0.25f, 0.25f, 0.3f), cafe);

        Transform cola = Vacio("Cola", cuerpo, new Vector3(0f, 0.12f, -0.58f));
        Pieza(PrimitiveType.Capsule, "ColaPieza", cola, new Vector3(0f, 0.18f, -0.06f), new Vector3(0.13f, 0.22f, 0.13f), beige,
              new Vector3(-30f, 0f, 0f));

        Transform[] patas = new Transform[4];
        Vector3[] posPatas = { new Vector3(-0.27f, -0.6f, 0.3f), new Vector3(0.27f, -0.6f, 0.3f),
                               new Vector3(-0.27f, -0.6f, -0.33f), new Vector3(0.27f, -0.6f, -0.33f) };
        for (int i = 0; i < 4; i++)
        {
            patas[i] = Vacio("Pata_" + (i + 1), modelo, posPatas[i]);
            Pieza(PrimitiveType.Capsule, "Pierna", patas[i], new Vector3(0f, -0.16f, 0f), new Vector3(0.26f, 0.19f, 0.26f), beige);
            Pieza(PrimitiveType.Sphere, "Patita", patas[i], new Vector3(0f, -0.31f, 0.03f), new Vector3(0.26f, 0.18f, 0.29f), crema);
        }

        Transform cabeza = Vacio("Cabeza", modelo, new Vector3(0f, 0.02f, 0.4f));
        Pieza(PrimitiveType.Sphere, "Craneo", cabeza, Vector3.zero, new Vector3(0.86f, 0.78f, 0.8f), beige);
        Pieza(PrimitiveType.Sphere, "Parche", cabeza, new Vector3(0.17f, 0.08f, 0.29f), new Vector3(0.27f, 0.27f, 0.1f), cafe);
        Pieza(PrimitiveType.Sphere, "Hocico", cabeza, new Vector3(0f, -0.13f, 0.35f), new Vector3(0.44f, 0.32f, 0.42f), crema);
        Pieza(PrimitiveType.Sphere, "Nariz", cabeza, new Vector3(0f, -0.05f, 0.56f), new Vector3(0.17f, 0.12f, 0.1f), negro);
        Pieza(PrimitiveType.Cube, "Lengua", cabeza, new Vector3(0f, -0.3f, 0.47f), new Vector3(0.12f, 0.15f, 0.04f), rosa,
              new Vector3(-10f, 0f, 0f));
        Ojos(cabeza, negro, blanco, 0.17f, 0.08f, 0.34f, new Vector3(0.15f, 0.18f, 0.1f));
        // Cejas un poquito enojadas (pero tiernas)
        Pieza(PrimitiveType.Cube, "Ceja_I", cabeza, new Vector3(-0.17f, 0.22f, 0.33f), new Vector3(0.16f, 0.035f, 0.04f), cafe,
              new Vector3(0f, 0f, -15f));
        Pieza(PrimitiveType.Cube, "Ceja_D", cabeza, new Vector3(0.17f, 0.22f, 0.33f), new Vector3(0.16f, 0.035f, 0.04f), cafe,
              new Vector3(0f, 0f, 15f));

        // Orejas caídas
        Transform[] orejas = new Transform[2];
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? -1f : 1f;
            orejas[i] = Vacio("Oreja", cabeza, new Vector3(0.36f * s, 0.18f, 0.02f));
            orejas[i].localRotation = Quaternion.Euler(0f, 0f, 20f * s);
            Pieza(PrimitiveType.Capsule, "OrejaPieza", orejas[i], new Vector3(0f, -0.2f, 0f), new Vector3(0.17f, 0.24f, 0.1f), cafe);
        }

        GameObject collar = Pieza(PrimitiveType.Cylinder, "Collar", modelo, new Vector3(0f, -0.22f, 0.24f),
                                  new Vector3(0.62f, 0.05f, 0.62f), rojo);
        Pieza(PrimitiveType.Cylinder, "Placa", modelo, new Vector3(0f, -0.33f, 0.54f), new Vector3(0.12f, 0.01f, 0.12f), dorado,
              new Vector3(90f, 0f, 0f));

        // Signo "!" que aparece cuando te ve
        Transform alertaT = Vacio("Alerta", modelo, new Vector3(0f, 0.8f, 0.3f));
        Pieza(PrimitiveType.Cube, "Palo", alertaT, new Vector3(0f, 0.12f, 0f), new Vector3(0.11f, 0.32f, 0.11f), alertM);
        Pieza(PrimitiveType.Sphere, "Punto", alertaT, new Vector3(0f, -0.15f, 0f), Vector3.one * 0.13f, alertM);
        alertaT.gameObject.SetActive(false);

        Animar(root, cuerpo, cabeza, cola, patas, orejas);
        collarRenderer = collar.GetComponent<Renderer>();
        alerta = alertaT.gameObject;
        return root;
    }

    // ---------------- Ayudas ----------------

    private static GameObject CrearRaiz(string nombre, Vector3 posicion, bool conCollider)
    {
        GameObject root = new GameObject(nombre);
        root.transform.position = posicion;
        if (conCollider)
        {
            // Cápsula más bajita que la original pero con el "suelo" en el mismo sitio (Y = -1)
            CapsuleCollider c = root.AddComponent<CapsuleCollider>();
            c.height = 1.3f;
            c.radius = 0.45f;
            c.center = new Vector3(0f, -0.35f, 0f);
        }
        return root;
    }

    private static void Ojos(Transform cabeza, Material negro, Material blanco, float x, float y, float z, Vector3 tam)
    {
        for (int s = -1; s <= 1; s += 2)
        {
            Pieza(PrimitiveType.Sphere, "Ojo", cabeza, new Vector3(x * s, y, z), tam, negro);
            Pieza(PrimitiveType.Sphere, "Brillo", cabeza, new Vector3(x * s - 0.03f, y + 0.05f, z + 0.05f), Vector3.one * 0.065f, blanco);
            Pieza(PrimitiveType.Sphere, "Brillo2", cabeza, new Vector3(x * s + 0.03f, y - 0.04f, z + 0.055f), Vector3.one * 0.03f, blanco);
        }
    }

    private static void Animar(GameObject root, Transform cuerpo, Transform cabeza, Transform cola, Transform[] patas, Transform[] orejas)
    {
        var anim = root.AddComponent<CuteAnimator>();
        ConstructorJuegoMejorado.AsignarRef(anim, "body", cuerpo);
        ConstructorJuegoMejorado.AsignarRef(anim, "head", cabeza);
        ConstructorJuegoMejorado.AsignarRef(anim, "tail", cola);
        ConstructorJuegoMejorado.AsignarLista(anim, "legs", patas);
        ConstructorJuegoMejorado.AsignarLista(anim, "ears", orejas);
    }

    public static Transform Vacio(string nombre, Transform padre, Vector3 posLocal)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = posLocal;
        return go.transform;
    }

    /// <summary>Crea una pieza decorativa (sin collider).</summary>
    public static GameObject Pieza(PrimitiveType tipo, string nombre, Transform padre, Vector3 posLocal, Vector3 escala,
                                   Material mat, Vector3? rotacion = null)
    {
        GameObject go = GameObject.CreatePrimitive(tipo);
        go.name = nombre;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(padre, false);
        go.transform.localPosition = posLocal;
        go.transform.localScale = escala;
        if (rotacion.HasValue) go.transform.localRotation = Quaternion.Euler(rotacion.Value);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }
}
