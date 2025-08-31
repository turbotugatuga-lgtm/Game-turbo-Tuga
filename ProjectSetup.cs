using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;

public class ProjectSetup : MonoBehaviour
{
    [MenuItem("TurboTuga/Generate Scenes/Forest Scene")]
    public static void CreateForestScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "ForestScene";
        // ground
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.transform.localScale = new Vector3(6,1,6);
        ground.name = "Ground";
        // lighting
        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.0f;
        lightGO.transform.rotation = Quaternion.Euler(50, -30, 0);
        // player via bootstrap prefab code
        var playerGO = new GameObject("Player");
        playerGO.tag = "Player";
        var cc = playerGO.AddComponent<CharacterController>();
        var pc = playerGO.AddComponent<PlayerController>();
        playerGO.transform.position = new Vector3(0,2,0);

        var cam = new GameObject("Main Camera");
        cam.tag = "MainCamera";
        cam.AddComponent<Camera>();
        cam.transform.position = playerGO.transform.position + new Vector3(0,3,-6);
        cam.transform.LookAt(playerGO.transform);

        // procedural level attached
        var level = new GameObject("Level").AddComponent<ProceduralLevel>();
        level.forest = true;
        level.length = 80;
        // save
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/ForestScene.unity");
        Debug.Log("Forest scene created at Assets/Scenes/ForestScene.unity");
    }

    [MenuItem("TurboTuga/Generate Scenes/City Scene")]
    public static void CreateCityScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "CityScene";
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.transform.localScale = new Vector3(6,1,6);
        ground.name = "Ground";

        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.0f;
        lightGO.transform.rotation = Quaternion.Euler(50, -30, 0);

        var playerGO = new GameObject("Player");
        playerGO.tag = "Player";
        var cc = playerGO.AddComponent<CharacterController>();
        var pc = playerGO.AddComponent<PlayerController>();
        playerGO.transform.position = new Vector3(0,2,0);

        var cam = new GameObject("Main Camera");
        cam.tag = "MainCamera";
        cam.AddComponent<Camera>();
        cam.transform.position = playerGO.transform.position + new Vector3(0,3,-6);
        cam.transform.LookAt(playerGO.transform);

        var level = new GameObject("Level").AddComponent<ProceduralLevel>();
        level.forest = false;
        level.length = 80;

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/CityScene.unity");
        Debug.Log("City scene created at Assets/Scenes/CityScene.unity");
    }

    [MenuItem("TurboTuga/Setup/Generate Prefabs")]
    public static void GeneratePrefabs()
    {
        if (!Directory.Exists("Assets/Prefabs")) Directory.CreateDirectory("Assets/Prefabs");
        // create simple turtle prefab from capsule + texture
        var t = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        t.name = "TurtlePlaceholder";
        t.transform.localScale = new Vector3(1.2f,1.2f,1.2f);
        var mat = new Material(Shader.Find("Standard"));
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Logo.png");
        if (tex) mat.mainTexture = tex;
        t.GetComponent<Renderer>().material = mat;
        PrefabUtility.SaveAsPrefabAsset(t, "Assets/Prefabs/TurtlePlaceholder.prefab");
        GameObject.DestroyImmediate(t);

        Debug.Log("Prefabs generated in Assets/Prefabs");
    }
}
