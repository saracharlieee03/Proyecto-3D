using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Construye automáticamente el juego del curso:
/// menú  Curso 3D > Construir juego completo (menú + nivel)
///
/// Crea DOS escenas:
///  - MenuPrincipal: menú con Jugar / Cómo jugar / Salir.
///  - JuegoCurso: suelo, muros, cubos para saltar, jugador VERDE (movimiento + salto + vida),
///    cámara que sigue, enemigo ROJO con la misma forma (deambula y persigue),
///    menú de pausa / Game Over y el AudioManager con la música.
/// Y las pone en Build Profiles (menú = 0, juego = 1).
/// </summary>
public static class ConstructorEscena
{
    private const string ScenePath = "Assets/Scenes/JuegoCurso.unity";
    private const string MaterialsFolder = "Assets/Materials";
    private const string InputPath = "Assets/InputSystem_Actions.inputactions";
    private const string AudioFolder = "Assets/Audio";

    private const string MenuScenePath = "Assets/Scenes/MenuPrincipal.unity";

    [MenuItem("Curso 3D/Construir juego completo (menú + nivel)")]
    public static void Construir()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if ((System.IO.File.Exists(ScenePath) || System.IO.File.Exists(MenuScenePath)) &&
            !EditorUtility.DisplayDialog("Curso 3D",
                "Se van a (re)crear las escenas MenuPrincipal y JuegoCurso. ¿Continuar?", "Sí, crear", "Cancelar"))
            return;

        // ---------- Materiales ----------
        Material matSuelo      = CrearMaterial("Suelo",      new Color(0.36f, 0.62f, 0.36f));
        Material matPlataforma = CrearMaterial("Plataforma", new Color(0.62f, 0.62f, 0.68f));
        Material matMuro       = CrearMaterial("Muro",       new Color(0.35f, 0.35f, 0.40f));
        Material matJugador    = CrearMaterial("Jugador",    new Color(0.20f, 0.80f, 0.30f)); // VERDE
        Material matNariz      = CrearMaterial("Nariz",      new Color(0.10f, 0.10f, 0.15f));
        Material matEnemigo    = CrearMaterial("Enemigo",    new Color(0.85f, 0.10f, 0.10f)); // ROJO
        PhysicsMaterial sinFriccion = CrearMaterialFisico();

        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");

        // =====================================================
        //  ESCENA 1: MENÚ PRINCIPAL
        // =====================================================
        var menuScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera menuCam = Object.FindFirstObjectByType<Camera>();
        menuCam.transform.position = new Vector3(0f, 7f, -11f);
        menuCam.transform.LookAt(new Vector3(0f, 0f, 1f));

        GameObject sueloMenu = GameObject.CreatePrimitive(PrimitiveType.Plane);
        sueloMenu.name = "Suelo";
        sueloMenu.transform.localScale = new Vector3(3f, 1f, 3f);
        PonerMaterial(sueloMenu, matSuelo);

        // El rojo persigue al verde dando vueltas (solo decoración)
        GameObject verdeMenu = CrearPersonaje("Jugador_Menu", new Vector3(5f, 1f, 0f), matJugador, matNariz, false);
        GameObject rojoMenu  = CrearPersonaje("Enemigo_Menu", new Vector3(5f, 1f, 0f), matEnemigo, matNariz, false);
        var orbitaVerde = verdeMenu.AddComponent<MenuOrbit>();
        var orbitaRoja  = rojoMenu.AddComponent<MenuOrbit>();
        AsignarFloat(orbitaVerde, "startAngle", 0f);
        AsignarFloat(orbitaRoja,  "startAngle", -40f);

        new GameObject("MenuPrincipal").AddComponent<MainMenu>();

        EditorSceneManager.SaveScene(menuScene, MenuScenePath);

        // =====================================================
        //  ESCENA 2: EL JUEGO
        // =====================================================
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // ---------- Input y audio ----------
        InputActionReference moveRef = BuscarAccion("Player", "Move");
        InputActionReference jumpRef = BuscarAccion("Player", "Jump");
        AudioClip sonidoSalto  = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioFolder}/Salto.wav");
        AudioClip sonidoAlerta = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioFolder}/Alerta.wav");
        AudioClip sonidoGolpe  = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioFolder}/Golpe.wav");
        AudioClip musica       = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioFolder}/Musica_Loop.wav");

        // ---------- Nivel ----------
        GameObject nivel = new GameObject("Nivel");

        GameObject suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        suelo.name = "Suelo";
        suelo.transform.SetParent(nivel.transform);
        suelo.transform.localScale = new Vector3(4f, 1f, 4f); // 40 x 40 metros (de -20 a 20)
        PonerMaterial(suelo, matSuelo);

        // Muros alrededor para no caerse del mapa (y para que el enemigo no se salga)
        GameObject muros = new GameObject("Muros");
        muros.transform.SetParent(nivel.transform);
        CrearCubo("Muro_Norte", muros.transform, new Vector3(0f, 1.5f,  20.5f), new Vector3(42f, 3f, 1f), matMuro);
        CrearCubo("Muro_Sur",   muros.transform, new Vector3(0f, 1.5f, -20.5f), new Vector3(42f, 3f, 1f), matMuro);
        CrearCubo("Muro_Este",  muros.transform, new Vector3( 20.5f, 1.5f, 0f), new Vector3(1f, 3f, 40f), matMuro);
        CrearCubo("Muro_Oeste", muros.transform, new Vector3(-20.5f, 1.5f, 0f), new Vector3(1f, 3f, 40f), matMuro);

        // Cubos refugio: miden 1,5 m de alto. El jugador salta ~1,8 m, así que SÍ puede subir.
        // El enemigo no salta, así que NO puede subir: arriba estás a salvo.
        GameObject cubos = new GameObject("Cubos");
        cubos.transform.SetParent(nivel.transform);
        Vector3 tam = new Vector3(2f, 1.5f, 2f);
        Vector3[] posCubos =
        {
            new Vector3(  4f, 0.75f, -4f), new Vector3( -4f, 0.75f, -6f), new Vector3(  8f, 0.75f,  3f),
            new Vector3(  0f, 0.75f,  9f), new Vector3( 12f, 0.75f, -8f), new Vector3(-12f, 0.75f, -11f),
            new Vector3( 15f, 0.75f, 14f), new Vector3(  6f, 0.75f, 15f), new Vector3(-15f, 0.75f,  15f),
            new Vector3(-16f, 0.75f, -3f), new Vector3(  0f, 0.75f, -14f), new Vector3( 16f, 0.75f,  2f),
        };
        for (int i = 0; i < posCubos.Length; i++)
            CrearCubo("Cubo_" + (i + 1), cubos.transform, posCubos[i], tam, matPlataforma);

        // Escalera de plataformas: cada una 1,4 m más alta que la anterior
        CrearCubo("Plataforma_1", nivel.transform, new Vector3(-5f,   0.7f, 5f), new Vector3(3f, 1.4f, 3f), matPlataforma);
        CrearCubo("Plataforma_2", nivel.transform, new Vector3(-8.5f, 1.4f, 5f), new Vector3(3f, 2.8f, 3f), matPlataforma);
        CrearCubo("Plataforma_3", nivel.transform, new Vector3(-12f,  2.1f, 5f), new Vector3(3f, 4.2f, 3f), matPlataforma);

        // ---------- Jugador (cápsula VERDE) ----------
        GameObject jugador = CrearPersonaje("Jugador", new Vector3(0f, 1f, 0f), matJugador, matNariz, true);
        jugador.tag = "Player";
        if (sinFriccion != null) jugador.GetComponent<Collider>().sharedMaterial = sinFriccion;

        var movimiento = jugador.AddComponent<PlayerMovement>(); // añade el Rigidbody solo (RequireComponent)
        var salto      = jugador.AddComponent<PlayerJump>();
        var vida       = jugador.AddComponent<PlayerHealth>();
        var fuenteJugador = jugador.AddComponent<AudioSource>();
        fuenteJugador.playOnAwake = false;

        Rigidbody rb = jugador.GetComponent<Rigidbody>();
        rb.mass = 1f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // ---------- Cámara ----------
        Camera cam = Object.FindFirstObjectByType<Camera>();
        cam.transform.position = jugador.transform.position + new Vector3(0f, 5f, -7f);
        cam.transform.LookAt(jugador.transform.position + Vector3.up);
        var seguir = cam.gameObject.AddComponent<CameraFollow>();

        // Asignamos los campos privados [SerializeField] con SerializedObject
        Asignar(movimiento, "moveAction", moveRef);
        Asignar(movimiento, "cameraTransform", cam.transform);
        Asignar(salto, "jumpAction", jumpRef);
        Asignar(salto, "jumpSound", sonidoSalto);
        Asignar(vida, "hurtSound", sonidoGolpe);
        Asignar(seguir, "target", jugador.transform);

        // ---------- Enemigo (MISMA forma que el jugador, pero ROJO) ----------
        GameObject enemigo = CrearPersonaje("Enemigo", new Vector3(9f, 1f, 9f), matEnemigo, matNariz, true);
        if (sinFriccion != null) enemigo.GetComponent<Collider>().sharedMaterial = sinFriccion;

        var fuenteEnemigo = enemigo.AddComponent<AudioSource>();
        fuenteEnemigo.playOnAwake = false;
        fuenteEnemigo.spatialBlend = 1f; // sonido 3D: se oye más fuerte cuanto más cerca
        fuenteEnemigo.rolloffMode = AudioRolloffMode.Linear;
        fuenteEnemigo.minDistance = 3f;
        fuenteEnemigo.maxDistance = 30f;

        // Sin waypoints: el enemigo deambula al azar alrededor de donde empieza
        var ia = enemigo.AddComponent<EnemyStateMachine>(); // añade el Rigidbody solo (RequireComponent)
        Rigidbody rbEnemigo = enemigo.GetComponent<Rigidbody>();
        rbEnemigo.mass = 3f; // más pesado: el jugador no lo empuja fácil
        rbEnemigo.interpolation = RigidbodyInterpolation.Interpolate;
        rbEnemigo.constraints = RigidbodyConstraints.FreezeRotation;

        Asignar(ia, "player", jugador.transform);
        Asignar(ia, "alertSound", sonidoAlerta);
        Asignar(ia, "attackSound", sonidoGolpe);

        // ---------- Menú de pausa / Game Over ----------
        new GameObject("GameMenu").AddComponent<GameMenu>();

        // ---------- Audio global ----------
        GameObject gestorAudio = new GameObject("AudioManager");
        var audioManager = gestorAudio.AddComponent<AudioManager>();
        Asignar(audioManager, "backgroundMusic", musica);

        // ---------- Guardar ----------
        EditorSceneManager.SaveScene(scene, ScenePath);
        ConfigurarBuild(MenuScenePath, ScenePath); // menú = escena 0, juego = escena 1
        AssetDatabase.SaveAssets();

        // Dejamos abierto el menú para que al dar Play empiece desde ahí
        EditorSceneManager.OpenScene(MenuScenePath);

        if (moveRef == null || jumpRef == null)
            Debug.LogError("No encontré las acciones Player/Move o Player/Jump en " + InputPath +
                           ". Asígnalas a mano en PlayerMovement y PlayerJump.");
        if (musica == null || sonidoSalto == null)
            Debug.LogWarning("Faltan audios en " + AudioFolder + ". Los sonidos quedarán vacíos.");

        Debug.Log("Listo: escenas MenuPrincipal y JuegoCurso creadas. Abre MenuPrincipal y pulsa Play.");
    }

    // Crea una cápsula con "nariz" (así se ve hacia dónde mira). Jugador y enemigo usan la misma.
    private static GameObject CrearPersonaje(string nombre, Vector3 posicion, Material cuerpo, Material nariz, bool conCollider)
    {
        GameObject personaje = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        personaje.name = nombre;
        personaje.transform.position = posicion;
        PonerMaterial(personaje, cuerpo);
        if (!conCollider) Object.DestroyImmediate(personaje.GetComponent<Collider>());

        GameObject n = GameObject.CreatePrimitive(PrimitiveType.Cube);
        n.name = "Nariz";
        n.transform.SetParent(personaje.transform);
        n.transform.localPosition = new Vector3(0f, 0.5f, 0.5f);
        n.transform.localScale = new Vector3(0.3f, 0.2f, 0.3f);
        Object.DestroyImmediate(n.GetComponent<Collider>());
        PonerMaterial(n, nariz);

        return personaje;
    }

    // ================== Funciones de ayuda ==================

    private static Material CrearMaterial(string nombre, Color color)
    {
        if (!AssetDatabase.IsValidFolder(MaterialsFolder)) AssetDatabase.CreateFolder("Assets", "Materials");
        string path = $"{MaterialsFolder}/{nombre}.mat";

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.color = color;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static PhysicsMaterial CrearMaterialFisico()
    {
        string path = $"{MaterialsFolder}/SinFriccion.physicMaterial";
        var pm = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
        if (pm != null) return pm;
        try
        {
            pm = new PhysicsMaterial("SinFriccion")
            {
                dynamicFriction = 0f,
                staticFriction = 0f,
                frictionCombine = PhysicsMaterialCombine.Minimum
            };
            AssetDatabase.CreateAsset(pm, path);
            return pm;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("No se pudo crear el material sin fricción: " + e.Message);
            return null;
        }
    }

    private static void CrearCubo(string nombre, Transform padre, Vector3 posicion, Vector3 escala, Material mat)
    {
        GameObject cubo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cubo.name = nombre;
        cubo.transform.SetParent(padre);
        cubo.transform.position = posicion;
        cubo.transform.localScale = escala;
        PonerMaterial(cubo, mat);
    }

    private static void PonerMaterial(GameObject go, Material mat)
    {
        go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static InputActionReference BuscarAccion(string mapa, string accion)
    {
        return AssetDatabase.LoadAllAssetsAtPath(InputPath)
            .OfType<InputActionReference>()
            .FirstOrDefault(r => r.action != null &&
                                 r.action.name == accion &&
                                 r.action.actionMap != null &&
                                 r.action.actionMap.name == mapa);
    }

    // Asigna un campo privado marcado con [SerializeField]
    private static void Asignar(Component componente, string campo, Object valor)
    {
        if (valor == null) return;
        var so = new SerializedObject(componente);
        SerializedProperty prop = so.FindProperty(campo);
        if (prop == null)
        {
            Debug.LogWarning($"El campo '{campo}' no existe en {componente.GetType().Name}");
            return;
        }
        prop.objectReferenceValue = valor;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Asigna un campo float privado marcado con [SerializeField]
    private static void AsignarFloat(Component componente, string campo, float valor)
    {
        var so = new SerializedObject(componente);
        SerializedProperty prop = so.FindProperty(campo);
        if (prop == null) return;
        prop.floatValue = valor;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Pone el menú como escena 0 y el juego como escena 1 (conserva las demás escenas que tengas)
    private static void ConfigurarBuild(string menu, string juego)
    {
        var escenas = EditorBuildSettings.scenes.Where(s => s.path != menu && s.path != juego).ToList();
        escenas.Insert(0, new EditorBuildSettingsScene(juego, true));
        escenas.Insert(0, new EditorBuildSettingsScene(menu, true));
        EditorBuildSettings.scenes = escenas.ToArray();
    }
}
