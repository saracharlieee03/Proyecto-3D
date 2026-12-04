using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// MEJORA - Construye "GATITO VALIENTE", la versión mejorada del juego:
/// menú  Curso 3D > Construir juego MEJORADO (3 niveles)
///
/// Crea (o vuelve a crear) las escenas:
///  - MenuPrincipal: el gatito y un perrito corriendo en círculo, cielo, montañas, flores...
///  - JuegoCurso: jardín con cerca de madera, cajas de cartón (los gatos se suben, los perros no),
///    rascador gigante con ascensor, estanque, árboles, flores, hongos, faroles, nubes que se mueven,
///    montañas, noche estrellada con luciérnagas en el nivel 3, aspas (nivel 2) y pinchos (nivel 3).
///
/// El constructor original (Construir juego completo) sigue funcionando igual.
/// </summary>
public static class ConstructorJuegoMejorado
{
    private const string ScenePath = "Assets/Scenes/JuegoCurso.unity";
    private const string MenuScenePath = "Assets/Scenes/MenuPrincipal.unity";
    private const string MaterialsFolder = "Assets/Materials";
    private const string InputPath = "Assets/InputSystem_Actions.inputactions";
    private const string AudioFolder = "Assets/Audio";

    // Paleta de flores y colores pastel
    private static readonly Color[] ColoresFlores =
    {
        new Color(1f, 0.45f, 0.6f), new Color(1f, 0.85f, 0.2f), new Color(0.6f, 0.5f, 1f),
        new Color(1f, 1f, 1f),      new Color(1f, 0.55f, 0.25f),
    };

    [MenuItem("Curso 3D/Construir juego MEJORADO (3 niveles)")]
    public static void Construir()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if ((System.IO.File.Exists(ScenePath) || System.IO.File.Exists(MenuScenePath)) &&
            !EditorUtility.DisplayDialog("Gatito Valiente",
                "Se van a (re)crear las escenas MenuPrincipal y JuegoCurso con todas las mejoras. ¿Continuar?",
                "Sí, crear", "Cancelar"))
            return;

        Random.InitState(2026); // así el escenario sale siempre igual

        // ---------- Materiales del escenario ----------
        Material matPasto     = Mat("Pasto",        new Color(0.47f, 0.78f, 0.36f), 0f, 0.2f);
        Material matPastoLejos= Mat("PastoLejano",  new Color(0.36f, 0.64f, 0.30f), 0f, 0.1f);
        Material matCamino    = Mat("Camino",       new Color(0.93f, 0.82f, 0.60f), 0f, 0.1f);
        Material matCarton    = Mat("Carton",       new Color(0.80f, 0.60f, 0.38f), 0f, 0.15f);
        Material matCinta     = Mat("Cinta",        new Color(0.92f, 0.80f, 0.55f), 0f, 0.6f);
        Material matCojinRosa = Mat("CojinRosa",    new Color(1f, 0.62f, 0.75f));
        Material matCojinLila = Mat("CojinLila",    new Color(0.72f, 0.62f, 1f));
        Material matCojinMenta= Mat("CojinMenta",   new Color(0.55f, 0.92f, 0.78f));
        Material matRascador  = Mat("Rascador",     new Color(0.88f, 0.76f, 0.58f), 0f, 0.1f);
        Material matCuerda    = Mat("Cuerda",       new Color(0.70f, 0.55f, 0.35f), 0f, 0.05f);
        Material matAscensor  = Mat("Ascensor",     new Color(0.30f, 0.65f, 1f), 0.3f, 0.7f);
        Material matMadera    = Mat("Madera",       new Color(0.62f, 0.42f, 0.25f), 0f, 0.2f);
        Material matTronco    = Mat("Tronco",       new Color(0.45f, 0.30f, 0.17f));
        Material matCopa      = Mat("Copa",         new Color(0.25f, 0.65f, 0.30f));
        Material matCopa2     = Mat("CopaClara",    new Color(0.45f, 0.78f, 0.32f));
        Material matCerezo    = Mat("Cerezo",       new Color(1f, 0.72f, 0.82f));
        Material matPino      = Mat("Pino",         new Color(0.15f, 0.48f, 0.32f));
        Material matRoca      = Mat("Roca",         new Color(0.62f, 0.62f, 0.66f), 0f, 0.3f);
        Material matAgua      = Mat("Agua",         new Color(0.30f, 0.68f, 0.98f), 0.1f, 0.95f);
        Material matNenufar   = Mat("Nenufar",      new Color(0.30f, 0.70f, 0.30f));
        Material matTallo     = Mat("Tallo",        new Color(0.30f, 0.62f, 0.25f));
        Material matHongo     = Mat("Hongo",        new Color(0.92f, 0.20f, 0.22f), 0f, 0.6f);
        Material matBlanco    = Mat("Blanco",       new Color(1f, 0.97f, 0.93f));
        Material matMetal     = Mat("Metal",        new Color(0.30f, 0.30f, 0.35f), 0.7f, 0.6f);
        Material matFarol     = Mat("Farol",        new Color(1f, 0.92f, 0.65f), 0f, 0.5f, new Color(1f, 0.8f, 0.4f) * 2f);
        Material matColina    = Mat("Colina",       new Color(0.40f, 0.70f, 0.38f), 0f, 0.1f);
        Material matMontana   = Mat("Montana",      new Color(0.52f, 0.55f, 0.78f), 0f, 0.1f);
        Material matNieve     = Mat("Nieve",        new Color(0.97f, 0.98f, 1f), 0f, 0.4f);
        Material matNube      = Mat("Nube",         new Color(1f, 1f, 1f), 0f, 0f, new Color(0.25f, 0.25f, 0.28f));
        Material matEstrella  = Mat("Estrella",     new Color(1f, 1f, 0.9f), 0f, 0f, new Color(1f, 1f, 0.85f) * 3f);
        Material matLuna      = Mat("Luna",         new Color(1f, 0.97f, 0.85f), 0f, 0f, new Color(1f, 0.95f, 0.8f) * 1.6f);
        Material matLuciernaga= Mat("Luciernaga",   new Color(1f, 1f, 0.5f), 0f, 0f, new Color(0.9f, 1f, 0.3f) * 4f);
        Material matPeligro   = Mat("Peligro",      new Color(1f, 0.45f, 0.05f));
        Material matPincho    = Mat("Pincho",       new Color(0.80f, 0.82f, 0.88f), 0.9f, 0.8f);
        Material matBase      = Mat("BasePinchos",  new Color(0.30f, 0.30f, 0.33f));
        Material[] matFlores  = ColoresFlores.Select((c, i) => Mat("Flor_" + (i + 1), c)).ToArray();

        // Objetos que se recogen
        Material matPescado   = Mat("PescadoDorado", new Color(1f, 0.78f, 0.15f), 0.9f, 0.85f, new Color(0.45f, 0.3f, 0f));
        Material matCorazon   = Mat("Corazon",       new Color(1f, 0.25f, 0.40f), 0f, 0.7f, new Color(0.5f, 0.05f, 0.12f));
        Material matGatera    = Mat("HierbaGatera",  new Color(0.48f, 0.85f, 0.34f), 0f, 0.4f, new Color(0.1f, 0.3f, 0.05f));
        Material matMaceta    = Mat("Maceta",        new Color(0.85f, 0.45f, 0.30f));
        Material matHielo     = Mat("Hielo",         new Color(0.55f, 0.88f, 1f), 0.2f, 0.95f, new Color(0.1f, 0.4f, 0.6f));
        Material matOjo       = Mat("Ojo_Negro",     new Color(0.10f, 0.08f, 0.10f), 0f, 0.95f);

        PhysicsMaterial sinFriccion = CrearMaterialFisico();
        Material cielo = CrearCielo();

        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");

        AudioClip sonidoSalto  = Audio("Salto");
        AudioClip sonidoAlerta = Audio("Alerta");
        AudioClip sonidoGolpe  = Audio("Golpe");

        // =====================================================
        //  ESCENA 1: MENÚ PRINCIPAL
        // =====================================================
        var menuScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        ConfigurarAmbiente(cielo);

        Camera menuCam = Object.FindFirstObjectByType<Camera>();
        menuCam.transform.position = new Vector3(0f, 5.5f, -12f);
        menuCam.transform.LookAt(new Vector3(0f, 1f, 2f));

        GameObject sueloMenu = GameObject.CreatePrimitive(PrimitiveType.Plane);
        sueloMenu.name = "Pasto";
        sueloMenu.transform.localScale = new Vector3(3f, 1f, 3f);
        PonerMaterial(sueloMenu, matPasto);
        CrearPaisajeLejano(matPastoLejos, matColina, matMontana, matNieve, matNube, 22f);

        GameObject gatoMenu  = ConstructorAnimales.CrearGato("Gatito_Menu", new Vector3(5f, 1f, 0f), false);
        GameObject perroMenu = ConstructorAnimales.CrearPerro("Perrito_Menu", new Vector3(5f, 1f, 0f), false, out _, out GameObject alertaMenu);
        alertaMenu.SetActive(true); // en el menú el perrito siempre "te ha visto"
        var orbitaGato  = gatoMenu.AddComponent<MenuOrbit>();
        var orbitaPerro = perroMenu.AddComponent<MenuOrbit>();
        AsignarFloat(orbitaGato,  "startAngle", 0f);
        AsignarFloat(orbitaPerro, "startAngle", -40f);

        for (int i = 0; i < 5; i++)
        {
            float ang = i * Mathf.PI * 2f / 5f;
            CrearPescadoDecorativo(new Vector3(Mathf.Cos(ang) * 2.2f, 1.3f, Mathf.Sin(ang) * 2.2f), matPescado, matOjo);
        }
        CrearArbol(new Vector3(-9f, 0f, 6f), matTronco, matCerezo, 1.2f);
        CrearArbol(new Vector3(9f, 0f, 7f), matTronco, matCopa, 1f);
        CrearPino(new Vector3(-12f, 0f, 1f), matTronco, matPino, 1.1f);
        CrearArbol(new Vector3(12f, 0f, -1f), matTronco, matCopa2, 0.9f);
        CrearCaja("Caja", null, new Vector3(-7f, 0.5f, -3f), new Vector3(1.4f, 1f, 1.4f), matCarton, matCinta);
        CrearCaja("Caja", null, new Vector3(7.5f, 0.5f, -3.5f), new Vector3(1.2f, 1f, 1.2f), matCarton, matCinta);
        GameObject floresMenu = new GameObject("Flores");
        for (int i = 0; i < 45; i++)
        {
            Vector2 p = Random.insideUnitCircle * 14f;
            if (p.magnitude < 7f) continue; // dejamos libre la pista circular
            CrearFlor(new Vector3(p.x, 0f, p.y), matTallo, matFlores[Random.Range(0, matFlores.Length)], floresMenu.transform);
        }

        new GameObject("MenuPrincipal").AddComponent<MainMenu>();
        CrearAudioManager();
        EditorSceneManager.SaveScene(menuScene, MenuScenePath);

        // =====================================================
        //  ESCENA 2: EL JUEGO
        // =====================================================
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Light sol = ConfigurarAmbiente(cielo);

        InputActionReference moveRef   = BuscarAccion("Player", "Move");
        InputActionReference jumpRef   = BuscarAccion("Player", "Jump");
        InputActionReference sprintRef = BuscarAccion("Player", "Sprint");

        GameObject nivel = new GameObject("Nivel");

        // ---------- Suelo, caminos y estanque ----------
        GameObject suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        suelo.name = "Pasto";
        suelo.transform.SetParent(nivel.transform);
        suelo.transform.localScale = new Vector3(4f, 1f, 4f); // 40 x 40 m
        PonerMaterial(suelo, matPasto);

        GameObject caminos = new GameObject("Caminos");
        caminos.transform.SetParent(nivel.transform);
        ConstructorAnimales.Pieza(PrimitiveType.Cube, "Camino_NS", caminos.transform, new Vector3(0f, 0.005f, 0f), new Vector3(2.6f, 0.01f, 39f), matCamino);
        ConstructorAnimales.Pieza(PrimitiveType.Cube, "Camino_EO", caminos.transform, new Vector3(0f, 0.006f, 0f), new Vector3(39f, 0.01f, 2.6f), matCamino);
        ConstructorAnimales.Pieza(PrimitiveType.Cylinder, "Plaza", caminos.transform, new Vector3(0f, 0.007f, 0f), new Vector3(6f, 0.005f, 6f), matCamino);

        CrearEstanque(new Vector3(-15.5f, 0f, -16f), nivel.transform, matAgua, matNenufar, matRoca, matFlores[0]);

        // ---------- Cerca de madera (los muros siguen ahí pero invisibles) ----------
        GameObject muros = new GameObject("Muros_Invisibles");
        muros.transform.SetParent(nivel.transform);
        CrearMuroInvisible("Muro_Norte", muros.transform, new Vector3(0f, 2f,  20.5f), new Vector3(42f, 4f, 1f));
        CrearMuroInvisible("Muro_Sur",   muros.transform, new Vector3(0f, 2f, -20.5f), new Vector3(42f, 4f, 1f));
        CrearMuroInvisible("Muro_Este",  muros.transform, new Vector3( 20.5f, 2f, 0f), new Vector3(1f, 4f, 40f));
        CrearMuroInvisible("Muro_Oeste", muros.transform, new Vector3(-20.5f, 2f, 0f), new Vector3(1f, 4f, 40f));
        CrearCerca(nivel.transform, matMadera);

        // ---------- Cajas de cartón: refugio del gatito ----------
        GameObject cajas = new GameObject("Cajas");
        cajas.transform.SetParent(nivel.transform);
        Vector3 tam = new Vector3(2f, 1.5f, 2f);
        Vector3[] posCubos =
        {
            new Vector3(  4f, 0.75f, -4f), new Vector3( -4f, 0.75f, -6f), new Vector3(  8f, 0.75f,  3f),
            new Vector3(  0f, 0.75f,  9f), new Vector3( 12f, 0.75f, -8f), new Vector3(-12f, 0.75f, -11f),
            new Vector3( 15f, 0.75f, 14f), new Vector3(  6f, 0.75f, 15f), new Vector3(-15f, 0.75f,  15f),
            new Vector3(-16f, 0.75f, -3f), new Vector3(  0f, 0.75f, -14f), new Vector3( 16f, 0.75f,  2f),
        };
        for (int i = 0; i < posCubos.Length; i++)
            CrearCaja("Caja_" + (i + 1), cajas.transform, posCubos[i], tam, matCarton, matCinta);

        // Escalera de cojines de colores (cada uno 1,4 m más alto)
        CrearCubo("Cojin_1", nivel.transform, new Vector3(-5f,   0.7f, 5f), new Vector3(3f, 1.4f, 3f), matCojinMenta);
        CrearCubo("Cojin_2", nivel.transform, new Vector3(-8.5f, 1.4f, 5f), new Vector3(3f, 2.8f, 3f), matCojinLila);
        CrearCubo("Cojin_3", nivel.transform, new Vector3(-12f,  2.1f, 5f), new Vector3(3f, 4.2f, 3f), matCojinRosa);

        // ---------- Rascador gigante con ascensor ----------
        CrearCubo("Rascador_Gigante", nivel.transform, new Vector3(15f, 2.25f, -15f), new Vector3(4f, 4.5f, 4f), matRascador);
        for (int i = 0; i < 4; i++) // anillos de cuerda
            ConstructorAnimales.Pieza(PrimitiveType.Cube, "Cuerda", nivel.transform, new Vector3(15f, 0.6f + i * 1.05f, -15f),
                                      new Vector3(4.1f, 0.25f, 4.1f), matCuerda);
        ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Cojin_Arriba", nivel.transform, new Vector3(15.6f, 4.55f, -15.6f),
                                  new Vector3(2.2f, 0.35f, 2.2f), matCojinRosa);

        GameObject ascensor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ascensor.name = "Ascensor";
        ascensor.transform.SetParent(nivel.transform);
        ascensor.transform.position = new Vector3(11.5f, 0.1f, -15f);
        ascensor.transform.localScale = new Vector3(3f, 0.2f, 3f);
        PonerMaterial(ascensor, matAscensor);
        ascensor.AddComponent<Rigidbody>();
        var movil = ascensor.AddComponent<MovingPlatform>();
        AsignarVector3(movil, "offset", new Vector3(0f, 4.3f, 0f));
        AsignarFloat(movil, "speed", 1.4f);
        AsignarFloat(movil, "waitTime", 1.5f);

        // ---------- Decoración del jardín ----------
        GameObject deco = new GameObject("Decoracion");
        deco.transform.SetParent(nivel.transform);
        Material[] copas = { matCopa, matCerezo, matCopa2 };
        Vector3[] arboles =
        {
            new Vector3(-18f, 0f, -11f), new Vector3(18f, 0f, 18f), new Vector3(-18f, 0f, 10f), new Vector3(18f, 0f, 8f),
            new Vector3(-6f, 0f, 18.5f), new Vector3(4f, 0f, -18.5f), new Vector3(-18.5f, 0f, -7f), new Vector3(18.5f, 0f, -4f),
        };
        for (int i = 0; i < arboles.Length; i++)
        {
            GameObject a = i % 3 == 2
                ? CrearPino(arboles[i], matTronco, matPino, Random.Range(0.9f, 1.2f))
                : CrearArbol(arboles[i], matTronco, copas[i % copas.Length], Random.Range(0.85f, 1.25f));
            a.transform.SetParent(deco.transform);
        }

        Vector3[] rocas =
        {
            new Vector3(-7f, 0.3f, -17f), new Vector3(12f, 0.3f, 18f), new Vector3(-18f, 0.3f, 2f), new Vector3(1f, 0.3f, 17.5f),
        };
        foreach (var p in rocas)
        {
            GameObject roca = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            roca.name = "Roca";
            roca.transform.SetParent(deco.transform);
            roca.transform.position = p;
            roca.transform.localScale = new Vector3(1.4f, 0.8f, 1.1f);
            roca.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            PonerMaterial(roca, matRoca);
        }

        Vector3[] faroles = { new Vector3(-3f, 0f, -3f), new Vector3(3f, 0f, 3f), new Vector3(-13.5f, 0f, 9.5f), new Vector3(10f, 0f, -11f) };
        foreach (var p in faroles) CrearFarol(p, matMetal, matFarol).transform.SetParent(deco.transform);

        Vector3[] hongos = { new Vector3(-17f, 0f, -9f), new Vector3(-16.5f, 0f, -8.3f), new Vector3(17f, 0f, 9.5f),
                             new Vector3(-5.5f, 0f, 17.5f), new Vector3(5f, 0f, -17.5f), new Vector3(17.5f, 0f, 16.5f) };
        foreach (var p in hongos) CrearHongo(p, matBlanco, matHongo, Random.Range(0.7f, 1.2f), deco.transform);

        // Flores por todo el jardín (evitando cajas y caminos)
        GameObject flores = new GameObject("Flores");
        flores.transform.SetParent(deco.transform);
        int puestas = 0;
        for (int intento = 0; intento < 600 && puestas < 110; intento++)
        {
            Vector3 p = new Vector3(Random.Range(-19.3f, 19.3f), 0f, Random.Range(-19.3f, 19.3f));
            if (Mathf.Abs(p.x) < 1.6f || Mathf.Abs(p.z) < 1.6f) continue;                       // caminos
            if (posCubos.Any(c => Mathf.Abs(c.x - p.x) < 1.3f && Mathf.Abs(c.z - p.z) < 1.3f)) continue;
            if (p.x > 9.5f && p.z < -12.5f) continue;                                           // rascador
            if (p.x < -11.5f && p.z < -12.5f) continue;                                         // estanque
            if (p.x < -3f && p.x > -14f && p.z > 3f && p.z < 7f) continue;                      // cojines
            CrearFlor(p, matTallo, matFlores[Random.Range(0, matFlores.Length)], flores.transform);
            puestas++;
        }

        // Paisaje de fondo: colinas, montañas nevadas y nubes que se mueven
        CrearPaisajeLejano(matPastoLejos, matColina, matMontana, matNieve, matNube, 38f);

        // Decoración de NOCHE (nivel 3): estrellas, luna y luciérnagas
        GameObject noche = new GameObject("Decoracion_Noche");
        for (int i = 0; i < 140; i++)
        {
            Vector3 dir = Random.onUnitSphere;
            dir.y = Mathf.Abs(dir.y) * 0.85f + 0.15f;
            ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Estrella", noche.transform, dir.normalized * 75f,
                                      Vector3.one * Random.Range(0.25f, 0.6f), matEstrella);
        }
        ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Luna", noche.transform, new Vector3(-35f, 45f, 50f), Vector3.one * 7f, matLuna);
        for (int i = 0; i < 30; i++)
        {
            GameObject l = ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Luciernaga", noche.transform,
                new Vector3(Random.Range(-18f, 18f), Random.Range(0.6f, 2.5f), Random.Range(-18f, 18f)), Vector3.one * 0.1f, matLuciernaga);
            var vuelo = l.AddComponent<CloudDrift>();
            AsignarFloat(vuelo, "speed", Random.Range(-0.6f, 0.6f));
            AsignarFloat(vuelo, "limit", 19f);
            AsignarFloat(vuelo, "bobHeight", 0.5f);
            AsignarFloat(vuelo, "bobSpeed", Random.Range(0.8f, 1.6f));
        }
        noche.SetActive(false);

        // ---------- Obstáculos del nivel 2 (aspas giratorias) ----------
        GameObject obst2 = new GameObject("Obstaculos_Nivel2");
        CrearAspa("Aspa_1", obst2.transform, new Vector3(-9f, 0.5f, -1f), 80f, matMetal, matPeligro);
        CrearAspa("Aspa_2", obst2.transform, new Vector3(6f, 0.5f, -9.5f), -100f, matMetal, matPeligro);

        // ---------- Obstáculos del nivel 3 (pinchos) ----------
        GameObject obst3 = new GameObject("Obstaculos_Nivel3");
        Vector3[] pinchos = { new Vector3(3f, 0f, 5f), new Vector3(11f, 0f, -2f), new Vector3(-10f, 0f, 12f), new Vector3(-3f, 0f, -10f) };
        for (int i = 0; i < pinchos.Length; i++)
            CrearPinchos("Pinchos_" + (i + 1), obst3.transform, pinchos[i], i * 0.8f, matBase, matPincho);

        // ---------- Puntos donde aparecen pescados y power-ups ----------
        GameObject puntos = new GameObject("PuntosObjetos");
        List<Transform> spots = new List<Transform>();
        foreach (var c in posCubos) spots.Add(CrearPunto("Sobre_caja", puntos.transform, new Vector3(c.x, 2.3f, c.z)));
        spots.Add(CrearPunto("Sobre_cojin_2", puntos.transform, new Vector3(-8.5f, 3.6f, 5f)));
        spots.Add(CrearPunto("Sobre_cojin_3", puntos.transform, new Vector3(-12f, 5.0f, 5f)));
        spots.Add(CrearPunto("Sobre_rascador_1", puntos.transform, new Vector3(14f, 5.4f, -14f)));
        spots.Add(CrearPunto("Sobre_rascador_2", puntos.transform, new Vector3(16f, 5.4f, -16f)));
        Vector3[] suelos =
        {
            new Vector3(1f, 1f, 2f),    new Vector3(-4.5f, 1f, -0.5f), new Vector3(6f, 1f, -2f),  new Vector3(-8f, 1f, -9f),
            new Vector3(10f, 1f, 6f),   new Vector3(-2f, 1f, 15f),     new Vector3(12f, 1f, 16f), new Vector3(-17f, 1f, 8f),
            new Vector3(17f, 1f, -6f),  new Vector3(-4f, 1f, -17f),    new Vector3(5f, 1f, -17f), new Vector3(-14f, 1f, 1f),
            new Vector3(3f, 1f, 11f),   new Vector3(9f, 1f, 12f),      new Vector3(-10f, 1f, -5f),
        };
        foreach (var p in suelos) spots.Add(CrearPunto("Suelo", puntos.transform, p));

        GameObject puntosEnemigos = new GameObject("PuntosPerritos");
        Transform[] spawnEnemigos =
        {
            CrearPunto("Perrito_A", puntosEnemigos.transform, new Vector3(12f, 1f, 11f)),
            CrearPunto("Perrito_B", puntosEnemigos.transform, new Vector3(-14f, 1f, -7f)),
            CrearPunto("Perrito_C", puntosEnemigos.transform, new Vector3(8f, 1f, -14f)),
        };

        // ---------- GATITO (jugador) ----------
        GameObject jugador = ConstructorAnimales.CrearGato("Gatito", new Vector3(0f, 1f, 0f), true);
        jugador.tag = "Player";
        if (sinFriccion != null) jugador.GetComponent<Collider>().sharedMaterial = sinFriccion;

        var movimiento = jugador.AddComponent<PlayerMovement>(); // añade el Rigidbody solo
        var salto      = jugador.AddComponent<PlayerJump>();
        var vida       = jugador.AddComponent<PlayerHealth>();
        var fuenteJugador = jugador.AddComponent<AudioSource>();
        fuenteJugador.playOnAwake = false;

        Rigidbody rb = jugador.GetComponent<Rigidbody>();
        rb.mass = 1f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        Camera cam = Object.FindFirstObjectByType<Camera>();
        cam.transform.position = jugador.transform.position + new Vector3(0f, 4.2f, -6.5f);
        cam.transform.LookAt(jugador.transform.position + Vector3.up * 0.2f);
        var seguir = cam.gameObject.AddComponent<CameraFollow>();
        AsignarVector3(seguir, "offset", new Vector3(0f, 4.2f, -6.5f));
        AsignarFloat(seguir, "lookHeight", 0.2f);

        AsignarRef(movimiento, "moveAction", moveRef);
        AsignarRef(movimiento, "sprintAction", sprintRef);
        AsignarRef(movimiento, "cameraTransform", cam.transform);
        AsignarRef(salto, "jumpAction", jumpRef);
        AsignarRef(salto, "jumpSound", sonidoSalto);
        AsignarRef(vida, "hurtSound", sonidoGolpe);
        AsignarRef(seguir, "target", jugador.transform);

        // ---------- PERRITO plantilla (el LevelManager hace copias) ----------
        GameObject perro = ConstructorAnimales.CrearPerro("Perrito_Plantilla", spawnEnemigos[0].position, true,
                                                          out Renderer collar, out GameObject alerta);
        if (sinFriccion != null) perro.GetComponent<Collider>().sharedMaterial = sinFriccion;

        var fuentePerro = perro.AddComponent<AudioSource>();
        fuentePerro.playOnAwake = false;
        fuentePerro.spatialBlend = 1f;
        fuentePerro.rolloffMode = AudioRolloffMode.Linear;
        fuentePerro.minDistance = 3f;
        fuentePerro.maxDistance = 30f;

        var ia = perro.AddComponent<EnemyStateMachine>();
        Rigidbody rbPerro = perro.GetComponent<Rigidbody>();
        rbPerro.mass = 3f;
        rbPerro.interpolation = RigidbodyInterpolation.Interpolate;
        rbPerro.constraints = RigidbodyConstraints.FreezeRotation;

        AsignarRef(ia, "player", jugador.transform);
        AsignarRef(ia, "alertSound", sonidoAlerta);
        AsignarRef(ia, "attackSound", sonidoGolpe);
        AsignarRef(ia, "stateRenderer", collar);
        AsignarRef(ia, "alertIcon", alerta);
        perro.SetActive(false); // es solo un molde

        // ---------- Gestores ----------
        new GameObject("GameMenu").AddComponent<GameMenu>();

        var hud = new GameObject("GameHUD").AddComponent<GameHUD>();
        AsignarRef(hud, "playerHealth", vida);
        AsignarRef(hud, "playerMovement", movimiento);

        var niveles = new GameObject("LevelManager").AddComponent<LevelManager>();
        AsignarRef(niveles, "player", jugador.transform);
        AsignarRef(niveles, "enemyTemplate", perro);
        AsignarLista(niveles, "enemySpawnPoints", spawnEnemigos);
        AsignarLista(niveles, "itemSpawnPoints", spots.ToArray());
        AsignarRef(niveles, "obstaclesLevel2", obst2);
        AsignarRef(niveles, "obstaclesLevel3", obst3);
        AsignarRef(niveles, "sun", sol);
        AsignarRef(niveles, "nightDecoration", noche);
        AsignarRef(niveles, "coinMaterial", matPescado);
        AsignarRef(niveles, "heartMaterial", matCorazon);
        AsignarRef(niveles, "speedMaterial", matGatera);
        AsignarRef(niveles, "freezeMaterial", matHielo);
        AsignarRef(niveles, "darkMaterial", matOjo);
        AsignarRef(niveles, "potMaterial", matMaceta);

        CrearAudioManager();

        EditorSceneManager.SaveScene(scene, ScenePath);
        ConfigurarBuild(MenuScenePath, ScenePath);
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(MenuScenePath);

        if (moveRef == null || jumpRef == null)
            Debug.LogError("No encontré Player/Move o Player/Jump en " + InputPath + ". Asígnalas a mano.");
        if (sprintRef == null)
            Debug.LogWarning("No encontré Player/Sprint: se usará Shift izquierdo directamente.");

        Debug.Log("¡Listo! Gatito Valiente creado (MenuPrincipal + JuegoCurso). Abre MenuPrincipal y pulsa Play.");
    }

    // =====================================================
    //  CIELO Y LUZ
    // =====================================================

    private static Material CrearCielo()
    {
        string path = $"{MaterialsFolder}/CieloBonito.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("Skybox/Procedural");
        if (shader == null) return null;
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.shader = shader;
        mat.SetFloat("_SunSize", 0.06f);
        mat.SetFloat("_SunSizeConvergence", 4f);
        mat.SetFloat("_AtmosphereThickness", 0.9f);
        mat.SetColor("_SkyTint", new Color(0.45f, 0.62f, 1f));
        mat.SetColor("_GroundColor", new Color(0.55f, 0.72f, 0.5f));
        mat.SetFloat("_Exposure", 1.35f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static Light ConfigurarAmbiente(Material cielo)
    {
        if (cielo != null) RenderSettings.skybox = cielo;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.75f, 0.85f, 0.95f);
        RenderSettings.fogDensity = 0.003f;

        Light sol = Object.FindFirstObjectByType<Light>();
        if (sol != null)
        {
            sol.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            sol.color = new Color(1f, 0.96f, 0.88f);
            sol.intensity = 1.3f;
            sol.shadows = LightShadows.Soft;
            RenderSettings.sun = sol;
        }
        return sol;
    }

    // =====================================================
    //  PIEZAS DEL ESCENARIO
    // =====================================================

    private static void CrearPaisajeLejano(Material pastoLejos, Material colina, Material montana, Material nieve, Material nube,
                                           float radioColinas)
    {
        GameObject paisaje = new GameObject("Paisaje");

        GameObject piso = GameObject.CreatePrimitive(PrimitiveType.Plane);
        piso.name = "PastoLejano";
        piso.transform.SetParent(paisaje.transform);
        piso.transform.position = new Vector3(0f, -0.03f, 0f);
        piso.transform.localScale = new Vector3(40f, 1f, 40f);
        Object.DestroyImmediate(piso.GetComponent<Collider>());
        PonerMaterial(piso, pastoLejos);

        for (int i = 0; i < 14; i++)
        {
            float ang = i / 14f * Mathf.PI * 2f + Random.Range(-0.15f, 0.15f);
            float r = radioColinas + Random.Range(5f, 20f);
            Vector3 pos = new Vector3(Mathf.Cos(ang) * r, -3f, Mathf.Sin(ang) * r);
            float s = Random.Range(18f, 32f);
            ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Colina", paisaje.transform, pos,
                                      new Vector3(s, Random.Range(8f, 13f), s), colina);
        }

        for (int i = 0; i < 10; i++)
        {
            float ang = i / 10f * Mathf.PI * 2f + Random.Range(-0.2f, 0.2f);
            float r = Random.Range(105f, 125f);
            float alto = Random.Range(35f, 55f);
            Vector3 pos = new Vector3(Mathf.Cos(ang) * r, -6f, Mathf.Sin(ang) * r);
            ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Montana", paisaje.transform, pos, new Vector3(50f, alto, 50f), montana);
            ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Nieve", paisaje.transform, pos + Vector3.up * (alto * 0.5f - 7f),
                                      new Vector3(22f, 10f, 22f), nieve);
        }

        for (int i = 0; i < 14; i++)
        {
            Vector3 centro = new Vector3(Random.Range(-100f, 100f), Random.Range(26f, 40f), Random.Range(-70f, 90f));
            GameObject n = new GameObject("Nube");
            n.transform.SetParent(paisaje.transform);
            n.transform.position = centro;
            int bolas = Random.Range(4, 7);
            for (int b = 0; b < bolas; b++)
            {
                float s = Random.Range(4f, 7.5f);
                ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Bola", n.transform,
                    new Vector3((b - bolas / 2f) * 3.2f, Random.Range(-0.8f, 1.2f), Random.Range(-1.5f, 1.5f)),
                    new Vector3(s, s * 0.7f, s), nube);
            }
            var drift = n.AddComponent<CloudDrift>();
            AsignarFloat(drift, "speed", Random.Range(0.8f, 2f));
        }
    }

    private static void CrearMuroInvisible(string nombre, Transform padre, Vector3 pos, Vector3 escala)
    {
        GameObject muro = GameObject.CreatePrimitive(PrimitiveType.Cube);
        muro.name = nombre;
        muro.transform.SetParent(padre);
        muro.transform.position = pos;
        muro.transform.localScale = escala;
        muro.GetComponent<Renderer>().enabled = false; // solo choca, no se ve
    }

    private static void CrearCerca(Transform padre, Material madera)
    {
        GameObject cerca = new GameObject("Cerca");
        cerca.transform.SetParent(padre);
        float l = 20.2f;
        for (float x = -l; x <= l + 0.01f; x += 2.5f)
        {
            Poste(cerca.transform, new Vector3(x, 0f, l), madera);
            Poste(cerca.transform, new Vector3(x, 0f, -l), madera);
        }
        for (float z = -l + 2.5f; z < l; z += 2.5f)
        {
            Poste(cerca.transform, new Vector3(l, 0f, z), madera);
            Poste(cerca.transform, new Vector3(-l, 0f, z), madera);
        }
        foreach (float y in new[] { 0.55f, 1.05f })
        {
            ConstructorAnimales.Pieza(PrimitiveType.Cube, "Tabla", cerca.transform, new Vector3(0f, y, l), new Vector3(l * 2f, 0.18f, 0.1f), madera);
            ConstructorAnimales.Pieza(PrimitiveType.Cube, "Tabla", cerca.transform, new Vector3(0f, y, -l), new Vector3(l * 2f, 0.18f, 0.1f), madera);
            ConstructorAnimales.Pieza(PrimitiveType.Cube, "Tabla", cerca.transform, new Vector3(l, y, 0f), new Vector3(0.1f, 0.18f, l * 2f), madera);
            ConstructorAnimales.Pieza(PrimitiveType.Cube, "Tabla", cerca.transform, new Vector3(-l, y, 0f), new Vector3(0.1f, 0.18f, l * 2f), madera);
        }
    }

    private static void Poste(Transform padre, Vector3 pos, Material madera)
    {
        ConstructorAnimales.Pieza(PrimitiveType.Cube, "Poste", padre, pos + Vector3.up * 0.7f, new Vector3(0.25f, 1.4f, 0.25f), madera);
        ConstructorAnimales.Pieza(PrimitiveType.Cube, "Punta", padre, pos + Vector3.up * 1.4f, new Vector3(0.18f, 0.18f, 0.25f), madera,
                                  new Vector3(0f, 0f, 45f));
    }

    // Caja de cartón con cinta adhesiva y solapas (con collider: el gatito se sube)
    private static void CrearCaja(string nombre, Transform padre, Vector3 pos, Vector3 tam, Material carton, Material cinta)
    {
        CrearCubo(nombre, padre, pos, tam, carton);
        Transform t = new GameObject(nombre + "_Detalles").transform;
        if (padre != null) t.SetParent(padre);
        float top = pos.y + tam.y / 2f;
        ConstructorAnimales.Pieza(PrimitiveType.Cube, "Cinta", t, new Vector3(pos.x, top + 0.01f, pos.z), new Vector3(0.35f, 0.02f, tam.z + 0.02f), cinta);
        ConstructorAnimales.Pieza(PrimitiveType.Cube, "CintaFrente", t, new Vector3(pos.x, top - 0.25f, pos.z - tam.z / 2f - 0.01f),
                                  new Vector3(0.35f, 0.5f, 0.02f), cinta);
        ConstructorAnimales.Pieza(PrimitiveType.Cube, "Solapa", t, new Vector3(pos.x - tam.x * 0.3f, top + 0.12f, pos.z),
                                  new Vector3(tam.x * 0.45f, 0.03f, tam.z * 0.95f), carton, new Vector3(0f, 0f, 25f));
        ConstructorAnimales.Pieza(PrimitiveType.Cube, "Solapa", t, new Vector3(pos.x + tam.x * 0.3f, top + 0.12f, pos.z),
                                  new Vector3(tam.x * 0.45f, 0.03f, tam.z * 0.95f), carton, new Vector3(0f, 0f, -25f));
    }

    private static GameObject CrearArbol(Vector3 pos, Material tronco, Material copa, float escala)
    {
        GameObject arbol = new GameObject("Arbol");
        arbol.transform.position = pos;

        GameObject t = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        t.name = "Tronco";
        t.transform.SetParent(arbol.transform, false);
        t.transform.localPosition = new Vector3(0f, 1.2f * escala, 0f);
        t.transform.localScale = new Vector3(0.45f, 1.2f, 0.45f) * escala;
        PonerMaterial(t, tronco);

        ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Copa", arbol.transform, new Vector3(0f, 3.0f * escala, 0f),
                                  new Vector3(2.6f, 2.3f, 2.6f) * escala, copa);
        ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Copa", arbol.transform, new Vector3(0.6f * escala, 3.8f * escala, -0.2f),
                                  new Vector3(1.7f, 1.6f, 1.7f) * escala, copa);
        ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Copa", arbol.transform, new Vector3(-0.7f * escala, 3.5f * escala, 0.4f),
                                  new Vector3(1.6f, 1.5f, 1.6f) * escala, copa);
        return arbol;
    }

    private static GameObject CrearPino(Vector3 pos, Material tronco, Material hojas, float escala)
    {
        GameObject pino = new GameObject("Pino");
        pino.transform.position = pos;

        GameObject t = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        t.name = "Tronco";
        t.transform.SetParent(pino.transform, false);
        t.transform.localPosition = new Vector3(0f, 0.8f * escala, 0f);
        t.transform.localScale = new Vector3(0.4f, 0.8f, 0.4f) * escala;
        PonerMaterial(t, tronco);

        // Tres "pisos" de cubos girados 45° que se hacen pequeños hacia arriba
        for (int i = 0; i < 3; i++)
        {
            float s = (2.6f - i * 0.7f) * escala;
            ConstructorAnimales.Pieza(PrimitiveType.Cube, "Hojas", pino.transform, new Vector3(0f, (1.8f + i * 1.0f) * escala, 0f),
                                      new Vector3(s, 1.0f * escala, s), hojas, new Vector3(0f, 45f * i, 0f));
        }
        return pino;
    }

    private static void CrearFlor(Vector3 pos, Material tallo, Material petalo, Transform padre)
    {
        float h = Random.Range(0.18f, 0.35f);
        ConstructorAnimales.Pieza(PrimitiveType.Cylinder, "Tallo", padre, pos + Vector3.up * h / 2f, new Vector3(0.04f, h / 2f, 0.04f), tallo);
        ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Flor", padre, pos + Vector3.up * h, new Vector3(0.22f, 0.12f, 0.22f), petalo);
    }

    private static void CrearHongo(Vector3 pos, Material pie, Material sombrero, float escala, Transform padre)
    {
        GameObject h = new GameObject("Hongo");
        h.transform.SetParent(padre);
        h.transform.position = pos;
        ConstructorAnimales.Pieza(PrimitiveType.Cylinder, "Pie", h.transform, new Vector3(0f, 0.2f, 0f) * escala,
                                  new Vector3(0.2f, 0.2f, 0.2f) * escala, pie);
        ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Sombrero", h.transform, new Vector3(0f, 0.42f, 0f) * escala,
                                  new Vector3(0.6f, 0.35f, 0.6f) * escala, sombrero);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 2f / 5f;
            ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Lunar", h.transform,
                new Vector3(Mathf.Cos(a) * 0.19f, 0.5f, Mathf.Sin(a) * 0.19f) * escala, Vector3.one * 0.08f * escala, pie);
        }
    }

    private static void CrearEstanque(Vector3 pos, Transform padre, Material agua, Material nenufar, Material roca, Material flor)
    {
        GameObject e = new GameObject("Estanque");
        e.transform.SetParent(padre);
        e.transform.position = pos;
        ConstructorAnimales.Pieza(PrimitiveType.Cylinder, "Agua", e.transform, new Vector3(0f, 0.02f, 0f), new Vector3(6f, 0.01f, 4.5f), agua);
        for (int i = 0; i < 14; i++)
        {
            float a = i / 14f * Mathf.PI * 2f;
            ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Piedra", e.transform,
                new Vector3(Mathf.Cos(a) * 3.1f, 0.08f, Mathf.Sin(a) * 2.35f), new Vector3(0.6f, 0.3f, 0.5f) * Random.Range(0.8f, 1.2f), roca);
        }
        Vector3[] hojas = { new Vector3(-1f, 0.035f, 0.5f), new Vector3(1.2f, 0.035f, -0.6f), new Vector3(0.2f, 0.035f, 1.2f) };
        foreach (var h in hojas)
        {
            ConstructorAnimales.Pieza(PrimitiveType.Cylinder, "Nenufar", e.transform, h, new Vector3(0.7f, 0.005f, 0.7f), nenufar);
        }
        ConstructorAnimales.Pieza(PrimitiveType.Sphere, "FlorAgua", e.transform, hojas[0] + Vector3.up * 0.06f, new Vector3(0.25f, 0.12f, 0.25f), flor);
    }

    private static GameObject CrearFarol(Vector3 pos, Material metal, Material luz)
    {
        GameObject farol = new GameObject("Farol");
        farol.transform.position = pos;

        GameObject poste = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        poste.name = "Poste";
        poste.transform.SetParent(farol.transform, false);
        poste.transform.localPosition = new Vector3(0f, 1.5f, 0f);
        poste.transform.localScale = new Vector3(0.15f, 1.5f, 0.15f);
        PonerMaterial(poste, metal);

        ConstructorAnimales.Pieza(PrimitiveType.Cube, "Tapa", farol.transform, new Vector3(0f, 3.5f, 0f), new Vector3(0.6f, 0.08f, 0.6f), metal,
                                  new Vector3(0f, 45f, 0f));
        GameObject bombilla = ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Bombilla", farol.transform, new Vector3(0f, 3.2f, 0f),
                                                        Vector3.one * 0.5f, luz);
        Light l = bombilla.AddComponent<Light>();
        l.type = LightType.Point;
        l.range = 9f;
        l.intensity = 2.5f;
        l.color = new Color(1f, 0.85f, 0.55f);
        return farol;
    }

    private static void CrearAspa(string nombre, Transform padre, Vector3 pos, float velocidad, Material metal, Material peligro)
    {
        GameObject aspa = new GameObject(nombre);
        aspa.transform.SetParent(padre);
        aspa.transform.position = pos;
        aspa.AddComponent<Rigidbody>();
        var spinner = aspa.AddComponent<Spinner>();
        AsignarFloat(spinner, "degreesPerSecond", velocidad);

        GameObject poste = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        poste.name = "Poste";
        poste.transform.SetParent(aspa.transform, false);
        poste.transform.localPosition = new Vector3(0f, 0.25f, 0f);
        poste.transform.localScale = new Vector3(0.6f, 0.75f, 0.6f);
        PonerMaterial(poste, metal);

        GameObject barra = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barra.name = "Barra";
        barra.transform.SetParent(aspa.transform, false);
        barra.transform.localPosition = Vector3.zero;
        barra.transform.localScale = new Vector3(7f, 0.35f, 0.35f);
        barra.GetComponent<Collider>().isTrigger = true;
        barra.AddComponent<Hazard>();
        PonerMaterial(barra, peligro);
    }

    private static void CrearPinchos(string nombre, Transform padre, Vector3 pos, float desfase, Material matBase, Material metal)
    {
        GameObject trampa = new GameObject(nombre);
        trampa.transform.SetParent(padre);
        trampa.transform.position = pos;

        GameObject placa = ConstructorAnimales.Pieza(PrimitiveType.Cube, "Base", trampa.transform, new Vector3(0f, 0.03f, 0f),
                                                     new Vector3(3f, 0.06f, 3f), matBase);

        Transform grupo = ConstructorAnimales.Vacio("Pinchos", trampa.transform, new Vector3(0f, -0.6f, 0f));
        for (int x = -1; x <= 1; x++)
        for (int z = -1; z <= 1; z++)
            ConstructorAnimales.Pieza(PrimitiveType.Cube, "Pincho", grupo, new Vector3(x * 0.95f, 0f, z * 0.95f),
                                      new Vector3(0.22f, 0.7f, 0.22f), metal, new Vector3(0f, 45f, 0f));

        BoxCollider zona = trampa.AddComponent<BoxCollider>();
        zona.isTrigger = true;
        zona.center = new Vector3(0f, 0.5f, 0f);
        zona.size = new Vector3(3f, 1f, 3f);
        var hazard = trampa.AddComponent<Hazard>();

        var spike = trampa.AddComponent<SpikeTrap>();
        AsignarRef(spike, "spikes", grupo);
        AsignarRef(spike, "hazard", hazard);
        AsignarRef(spike, "baseRenderer", placa.GetComponent<Renderer>());
        AsignarFloat(spike, "timeOffset", desfase);
    }

    private static void CrearPescadoDecorativo(Vector3 pos, Material oro, Material ojo)
    {
        GameObject p = new GameObject("Pescado_Menu");
        p.transform.position = pos;
        ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Cuerpo", p.transform, Vector3.zero, new Vector3(0.22f, 0.42f, 0.7f), oro);
        ConstructorAnimales.Pieza(PrimitiveType.Cube, "Cola", p.transform, new Vector3(0f, 0f, -0.42f), new Vector3(0.05f, 0.3f, 0.3f), oro,
                                  new Vector3(45f, 0f, 0f));
        ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Ojo", p.transform, new Vector3(0.1f, 0.06f, 0.2f), Vector3.one * 0.08f, ojo);
        ConstructorAnimales.Pieza(PrimitiveType.Sphere, "Ojo", p.transform, new Vector3(-0.1f, 0.06f, 0.2f), Vector3.one * 0.08f, ojo);
        p.AddComponent<Collectible>(); // solo para que gire y flote
    }

    private static Transform CrearPunto(string nombre, Transform padre, Vector3 pos)
    {
        GameObject p = new GameObject(nombre);
        p.transform.SetParent(padre);
        p.transform.position = pos;
        return p.transform;
    }

    private static void CrearAudioManager()
    {
        var am = new GameObject("AudioManager").AddComponent<AudioManager>();
        AsignarRef(am, "backgroundMusic", Audio("Musica_Loop"));
        AsignarRef(am, "clickSound",    Audio("Click"));
        AsignarRef(am, "coinSound",     Audio("Moneda"));
        AsignarRef(am, "powerUpSound",  Audio("PowerUp"));
        AsignarRef(am, "levelUpSound",  Audio("Nivel"));
        AsignarRef(am, "victorySound",  Audio("Victoria"));
        AsignarRef(am, "gameOverSound", Audio("GameOver"));
        AsignarRef(am, "beepSound",     Audio("Beep"));
    }

    // =====================================================
    //  FUNCIONES DE AYUDA (también las usa ConstructorAnimales)
    // =====================================================

    private static AudioClip Audio(string nombre)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioFolder}/{nombre}.wav");
    }

    /// <summary>Crea (o actualiza) un material URP Lit con color, brillo y emisión opcional.</summary>
    public static Material Mat(string nombre, Color color, float metalico = 0f, float suavidad = 0.5f, Color? emision = null)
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
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metalico);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", suavidad);
        if (emision.HasValue && mat.HasProperty("_EmissionColor"))
        {
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            mat.SetColor("_EmissionColor", emision.Value);
        }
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
        if (padre != null) cubo.transform.SetParent(padre);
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

    /// <summary>Asigna un campo privado [SerializeField] que guarda una referencia.</summary>
    public static void AsignarRef(Component componente, string campo, Object valor)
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

    /// <summary>Asigna una lista (array) de referencias.</summary>
    public static void AsignarLista(Component componente, string campo, Object[] valores)
    {
        var so = new SerializedObject(componente);
        SerializedProperty prop = so.FindProperty(campo);
        if (prop == null || !prop.isArray)
        {
            Debug.LogWarning($"El campo '{campo}' no existe o no es una lista en {componente.GetType().Name}");
            return;
        }
        prop.arraySize = valores.Length;
        for (int i = 0; i < valores.Length; i++)
            prop.GetArrayElementAtIndex(i).objectReferenceValue = valores[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AsignarFloat(Component componente, string campo, float valor)
    {
        var so = new SerializedObject(componente);
        SerializedProperty prop = so.FindProperty(campo);
        if (prop == null) return;
        prop.floatValue = valor;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AsignarVector3(Component componente, string campo, Vector3 valor)
    {
        var so = new SerializedObject(componente);
        SerializedProperty prop = so.FindProperty(campo);
        if (prop == null) return;
        prop.vector3Value = valor;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigurarBuild(string menu, string juego)
    {
        var escenas = EditorBuildSettings.scenes.Where(s => s.path != menu && s.path != juego).ToList();
        escenas.Insert(0, new EditorBuildSettingsScene(juego, true));
        escenas.Insert(0, new EditorBuildSettingsScene(menu, true));
        EditorBuildSettings.scenes = escenas.ToArray();
    }
}
