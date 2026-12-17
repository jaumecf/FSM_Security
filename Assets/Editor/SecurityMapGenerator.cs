#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.AI;

public static class SecurityMapGenerator
{
    [MenuItem("Tools/Generar Escenari Repte FSM")]
    public static void GenerateSecurityMap()
    {
        // 1. Neteja si ja existia un escenari generat prèviament
        GameObject existing = GameObject.Find("Escenari_Seguretat_FSM");
        if (existing != null)
            Object.DestroyImmediate(existing);

        GameObject root = new GameObject("Escenari_Seguretat_FSM");
        NavMeshSurface surface = root.AddComponent<NavMeshSurface>();

        int obstacleLayer = LayerMask.NameToLayer("Obstacle");
        if (obstacleLayer == -1)
        {
            Debug.LogWarning("Avís: No s'ha trobat la Layer 'Obstacle'. Crea-la a Project Settings > Tags and Layers.");
            obstacleLayer = 0;
        }

        // 2. Terra principal (24 x 16)
        CreateBox("Terra", root.transform, new Vector3(0, -0.5f, 0), new Vector3(24, 1, 16), new Color(0.16f, 0.19f, 0.24f), 0);

        // 3. Murs exteriors
        CreateBox("Mur_Nord", root.transform, new Vector3(0, 1.5f, 8), new Vector3(24, 3, 1), new Color(0.35f, 0.38f, 0.42f), obstacleLayer);
        CreateBox("Mur_Sud", root.transform, new Vector3(0, 1.5f, -8), new Vector3(24, 3, 1), new Color(0.35f, 0.38f, 0.42f), obstacleLayer);
        CreateBox("Mur_Oest", root.transform, new Vector3(-12, 1.5f, 0), new Vector3(1, 3, 16), new Color(0.35f, 0.38f, 0.42f), obstacleLayer);
        CreateBox("Mur_Est", root.transform, new Vector3(12, 1.5f, 0), new Vector3(1, 3, 16), new Color(0.35f, 0.38f, 0.42f), obstacleLayer);

        // 4. Passadissos interiors (deixant obertures per a portes i patrulla)
        CreateBox("Paret_Int_1", root.transform, new Vector3(-4, 1.5f, 2), new Vector3(1, 3, 11), new Color(0.45f, 0.48f, 0.52f), obstacleLayer);
        CreateBox("Paret_Int_2", root.transform, new Vector3(4, 1.5f, -2), new Vector3(1, 3, 11), new Color(0.45f, 0.48f, 0.52f), obstacleLayer);

        // 5. Porta corredissa vermella amb NavMeshObstacle (Carving)
        GameObject door = CreateBox("Porta_Corredissa", root.transform, new Vector3(-4, 1.25f, -5.5f), new Vector3(0.4f, 2.5f, 4f), new Color(0.85f, 0.2f, 0.2f), obstacleLayer);
        NavMeshObstacle obstacle = door.AddComponent<NavMeshObstacle>();
        obstacle.carving = true;
        obstacle.carveOnlyStationary = false;
        door.AddComponent<SlidingDoor>();

        // 6. Zona d'alerta / corrosiva (visual lila/groc)
        GameObject alertZone = CreateBox("Zona_Alerta", root.transform, new Vector3(0, 0.02f, 0), new Vector3(6, 0.05f, 6), new Color(0.6f, 0.25f, 0.85f), 0);
        Object.DestroyImmediate(alertZone.GetComponent<Collider>());

        // 7. Punts de patrulla (Waypoints)
        CreateWaypoint("WP_1", root.transform, new Vector3(-8, 0.2f, -5));
        CreateWaypoint("WP_2", root.transform, new Vector3(-8, 0.2f, 5));
        CreateWaypoint("WP_3", root.transform, new Vector3(0, 0.2f, 5));
        CreateWaypoint("WP_4", root.transform, new Vector3(0, 0.2f, -5));

        // 8. Bake automàtic del NavMesh en mode Editor
        surface.BuildNavMesh();

        // Selecciona l'objecte arrel i marca l'escena com a modificada per poder guardar
        Selection.activeGameObject = root;
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("Escenari generat i NavMesh construït! Prem [Espai] en Play Mode per obrir/tancar la porta.");
    }

    private static GameObject CreateBox(string name, Transform parent, Vector3 pos, Vector3 scale, Color color, int layer)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent);
        obj.transform.localPosition = pos;
        obj.transform.localScale = scale;
        obj.layer = layer;

        Renderer renderer = obj.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material mat = new Material(shader) { color = color };
        renderer.sharedMaterial = mat;

        return obj;
    }

    private static void CreateWaypoint(string name, Transform parent, Vector3 pos)
    {
        GameObject wp = new GameObject(name);
        wp.transform.SetParent(parent);
        wp.transform.localPosition = pos;
    }
}
#endif