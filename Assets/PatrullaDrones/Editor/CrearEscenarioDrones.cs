using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PatrullaDrones
{
    public sealed class CrearEscenarioDrones : EditorWindow
    {
        private const string NombreRaiz = "PatrullaDrones_100x70";
        private const string RutaMateriales = "Assets/PatrullaDrones/Materiales";
        [SerializeField] private int capa;
        [SerializeField] private bool usarColores = true;

        [MenuItem("Tools/IA/Crear escenario de drones")]
        private static void Abrir()
        {
            var ventana = GetWindow<CrearEscenarioDrones>(true, "Patrulla de drones");
            ventana.minSize = new Vector2(394f, 270f);
            ventana.maxSize = new Vector2(560f, 345f);
            ventana.Show();
        }

        private void OnEnable()
        {
            if (capa != 0) return;
            foreach (string nombre in new[] { "Obstacles", "Obstacle", "Obstaculos", "Obstáculo", "Obstáculos" })
            {
                int indice = LayerMask.NameToLayer(nombre);
                if (indice < 0) continue;
                capa = indice;
                return;
            }
        }

        private void OnGUI()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Escenario de 100 × 70 m", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("12 bloques fijos, 4 móviles, 4 muros y 30 destinos.");
            EditorGUILayout.Space();
            capa = EditorGUILayout.LayerField("Capa de obstáculos", capa);
            if (capa == 0)
                EditorGUILayout.HelpBox("Si usas Default, el suelo irá en Ignore Raycast. Para distinguir los drones, es preferible elegir la capa que usa tu ObstacleAvoidance.", MessageType.Warning);
            else
                EditorGUILayout.HelpBox("Incluye la capa elegida en la máscara de ObstacleAvoidance. El suelo queda en Default.", MessageType.Info);

            usarColores = EditorGUILayout.ToggleLeft("Usar los colores del plano", usarColores);
            EditorGUILayout.LabelField(usarColores
                ? "Crea o reutiliza cuatro materiales en Assets/PatrullaDrones/Materiales."
                : "Los objetos usarán el material predeterminado del proyecto.", EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Se añade un grupo en la escena activa. Conserva tu cámara, tus luces y tus agentes.", EditorStyles.wordWrappedLabel);
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode || capa < 0))
            {
                if (GUILayout.Button("Crear en la escena activa", GUILayout.Height(30f)) && Crear())
                    Close();
            }
        }

        private bool Crear()
        {
            Scene escena = SceneManager.GetActiveScene();
            if (!escena.IsValid() || !escena.isLoaded) return false;
            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                EditorUtility.DisplayDialog("Patrulla de drones", "Sal del modo de edición del prefab para crear el escenario en tu escena.", "Aceptar");
                return false;
            }
            foreach (GameObject obj in escena.GetRootGameObjects())
            {
                if (obj.name != NombreRaiz) continue;
                Selection.activeGameObject = obj;
                EditorUtility.DisplayDialog("Patrulla de drones", "El escenario ya está en esta escena. Se ha seleccionado el grupo existente.", "Aceptar");
                return false;
            }

            GameObject raiz = new GameObject(NombreRaiz);
            try
            {
                Transform grupo = raiz.transform;
                var datos = raiz.AddComponent<DroneMap>();
                GameObject suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
                suelo.name = "Suelo";
                suelo.transform.SetParent(grupo, false);
                suelo.transform.localScale = new Vector3(10f, 1f, 7f);
                suelo.layer = capa == 0 ? 2 : 0;

                Material baseProyecto = suelo.GetComponent<Renderer>().sharedMaterial;
                Material piso = MaterialPara(baseProyecto, "Suelo", new Color32(218, 228, 230, 255));
                Material fijo = MaterialPara(baseProyecto, "Fijo", new Color32(39, 72, 96, 255));
                Material movil = MaterialPara(baseProyecto, "Movil", new Color32(229, 98, 24, 255));
                Material muro = MaterialPara(baseProyecto, "Muro", new Color32(96, 124, 142, 255));
                if (piso != null) suelo.GetComponent<Renderer>().sharedMaterial = piso;

                Transform fijos = Vacio(grupo, "Fijos", 0, 0, 0);
                Transform muros = Vacio(grupo, "Muros", 0, 0, 0);
                Transform moviles = Vacio(grupo, "Moviles", 0, 0, 0);
                Transform extremos = Vacio(grupo, "Extremos", 0, 0, 0);
                Transform destinos = Vacio(grupo, "Destinos", 0, 0, 0);

                // Centro X, Z y dimensiones X, Z. Todos los cubos tienen 4 m de alto.
                Bloque(fijos, fijo, "F01", -34, 21, 10, 4);
                Bloque(fijos, fijo, "F02", -18, 21, 4, 10);
                Bloque(fijos, fijo, "F03", 20, 21, 6, 6);
                Bloque(fijos, fijo, "F04", 34, 21, 4, 10);
                Bloque(fijos, fijo, "F05", -16, 7, 10, 4);
                Bloque(fijos, fijo, "F06", 14, 7, 6, 6);
                Bloque(fijos, fijo, "F07", -14, -7, 6, 6);
                Bloque(fijos, fijo, "F08", 16, -7, 10, 4);
                Bloque(fijos, fijo, "F09", -34, -21, 4, 10);
                Bloque(fijos, fijo, "F10", -20, -21, 6, 6);
                Bloque(fijos, fijo, "F11", 18, -21, 4, 10);
                Bloque(fijos, fijo, "F12", 34, -21, 10, 4);

                Bloque(muros, muro, "N", 0, 35.5f, 102, 1);
                Bloque(muros, muro, "S", 0, -35.5f, 102, 1);
                Bloque(muros, muro, "O", -50.5f, 0, 1, 70);
                Bloque(muros, muro, "E", 50.5f, 0, 1, 70);

                // Extremos en XZ seguidos de la velocidad en metros por segundo.
                Movil(moviles, extremos, movil, "M1", -10, 21, 10, 21, 2.0f);
                Movil(moviles, extremos, movil, "M2", 32, 10, 32, -10, 2.5f);
                Movil(moviles, extremos, movil, "M3", 10, -21, -10, -21, 1.6f);
                Movil(moviles, extremos, movil, "M4", -32, -10, -32, 10, 3.0f);

                int[] columnas = { -40, -24, -8, 8, 24, 40 };
                int[] filas = { 28, 14, 0, -14, -28 };
                datos.PatrolPoints = new Transform[columnas.Length * filas.Length];
                int i = 0;
                foreach (int z in filas)
                foreach (int x in columnas)
                {
                    datos.PatrolPoints[i] = Vacio(destinos, "P" + (i + 1).ToString("00"), x, 2, z);
                    i++;
                }
                datos.PlayerStart = Vacio(grupo, "InicioJugador", 0, 2, 0);
            }
            catch
            {
                Object.DestroyImmediate(raiz);
                throw;
            }

            Undo.RegisterCreatedObjectUndo(raiz, "Crear escenario de drones");
            EditorSceneManager.MarkSceneDirty(escena);
            Selection.activeGameObject = raiz;
            if (SceneView.lastActiveSceneView != null)
                SceneView.lastActiveSceneView.FrameSelected();
            return true;
        }

        private static Transform Vacio(Transform padre, string nombre, float x, float y, float z)
        {
            Transform t = new GameObject(nombre).transform;
            t.SetParent(padre, false);
            t.localPosition = new Vector3(x, y, z);
            return t;
        }

        private GameObject Bloque(Transform padre, Material material, string nombre,
            float x, float z, float ancho, float fondo)
        {
            GameObject caja = GameObject.CreatePrimitive(PrimitiveType.Cube);
            caja.name = nombre;
            caja.layer = capa;
            caja.transform.SetParent(padre, false);
            caja.transform.localPosition = new Vector3(x, 2f, z);
            caja.transform.localScale = new Vector3(ancho, 4f, fondo);
            if (material != null) caja.GetComponent<Renderer>().sharedMaterial = material;
            return caja;
        }

        private void Movil(Transform padre, Transform extremos, Material material, string nombre,
            float ax, float az, float bx, float bz, float velocidad)
        {
            GameObject caja = Bloque(padre, material, nombre, ax, az, 4, 4);
            var rg = caja.AddComponent<Rigidbody>();
            rg.useGravity = false;
            rg.isKinematic = true;
            var recorrido = caja.AddComponent<MovingBlock>();
            recorrido.PointA = Vacio(extremos, nombre + "_A", ax, 2, az);
            recorrido.PointB = Vacio(extremos, nombre + "_B", bx, 2, bz);
            recorrido.Speed = velocidad;
        }

        private Material MaterialPara(Material baseProyecto, string nombre, Color32 color)
        {
            if (!usarColores || baseProyecto == null) return null;
            if (!AssetDatabase.IsValidFolder("Assets/PatrullaDrones"))
                AssetDatabase.CreateFolder("Assets", "PatrullaDrones");
            if (!AssetDatabase.IsValidFolder(RutaMateriales))
                AssetDatabase.CreateFolder("Assets/PatrullaDrones", "Materiales");

            string ruta = RutaMateriales + "/Patrulla_" + nombre + ".mat";
            Material existente = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (existente != null) return existente;

            var mat = new Material(baseProyecto) { name = "Patrulla_" + nombre };
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            AssetDatabase.CreateAsset(mat, AssetDatabase.GenerateUniqueAssetPath(ruta));
            return mat;
        }
    }
}
