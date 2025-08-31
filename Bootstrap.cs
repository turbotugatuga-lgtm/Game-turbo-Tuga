using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Bootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Ensure()
    {
        if (GameObject.FindObjectOfType<GameManager>() == null)
        {
            var go = new GameObject("~GameSystems");
            go.AddComponent<GameManager>();
            go.AddComponent<AdManager>();
            go.AddComponent<AudioManager>();
        }

        if (SceneManager.sceneCount == 1 && SceneManager.GetActiveScene().name == "SampleScene")
        {
            // cria a cena runtime
            var playerGO = CreateTurtlePlayer();
            playerGO.tag = "Player";
            var cc = playerGO.AddComponent<CharacterController>();
            var pc = playerGO.AddComponent<PlayerController>();
            playerGO.transform.position = new Vector3(0,1.2f,0);

            var cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            var camComp = cam.AddComponent<Camera>();
            cam.transform.position = playerGO.transform.position + new Vector3(0,3,-6);
            cam.transform.LookAt(playerGO.transform);
            cam.AddComponent<AudioListener>();

            // light
            var lightGO = new GameObject("Directional Light");
            var l = lightGO.AddComponent<Light>();
            l.type = LightType.Directional;
            lightGO.transform.rotation = Quaternion.Euler(50, -30, 0);

            // UI
            CreateUI(playerGO);

            // Level generator
            var levelGO = new GameObject("Level").AddComponent<ProceduralLevel>();
            // create simple prefabs by reference: coin, obstacle, enemy
            levelGO.coinPrefab = CreateCoinPrefab();
            levelGO.obstaclePrefab = CreateObstaclePrefab();
            levelGO.enemyPrefab = CreateEnemyPrefab();
        }
    }

    static GameObject CreateTurtlePlayer()
    {
        var player = new GameObject("TurboTuga");
        // body
        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.transform.SetParent(player.transform, false);
        body.transform.localScale = new Vector3(0.9f, 0.7f, 1.2f);
        body.transform.localPosition = new Vector3(0,0.2f,0);
        body.name = "Body";

        // shell (scaled sphere)
        var shell = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shell.transform.SetParent(player.transform, false);
        shell.transform.localScale = new Vector3(1.6f, 0.6f, 1.6f);
        shell.transform.localPosition = new Vector3(0,0.6f,0);
        shell.name = "Shell";

        // head
        var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.transform.SetParent(player.transform, false);
        head.transform.localScale = new Vector3(0.45f, 0.45f, 0.6f);
        head.transform.localPosition = new Vector3(0,0.3f,0.9f);
        head.name = "Head";

        // simple material colors
        var green = new Material(Shader.Find("Standard")){ color = new Color(0.1f,0.7f,0.2f) };
        var brown = new Material(Shader.Find("Standard")){ color = new Color(0.45f,0.25f,0.08f) };
        body.GetComponent<Renderer>().material = green;
        head.GetComponent<Renderer>().material = green;
        shell.GetComponent<Renderer>().material = brown;

        // attach gameplay components
        var shield = player.AddComponent<Shield>();
        shield.visual = null;
        var tool = player.AddComponent<Tool>();
        var pc = player.AddComponent<PlayerController>();
        pc.shield = shield;
        pc.tool = tool;

        // make small bob animation
        player.AddComponent<SimpleBob>();

        return player;
    }

    static void CreateUI(GameObject player)
    {
        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.AddComponent<GraphicRaycaster>();

        // coins text
        var coinsGO = new GameObject("CoinsText");
        coinsGO.transform.SetParent(canvasGO.transform, false);
        var coinsTxt = coinsGO.AddComponent<TextMeshProUGUI>();
        coinsTxt.fontSize = 32;
        coinsTxt.alignment = TextAlignmentOptions.Left;
        coinsTxt.rectTransform.anchorMin = new Vector2(0,1);
        coinsTxt.rectTransform.anchorMax = new Vector2(0,1);
        coinsTxt.rectTransform.pivot = new Vector2(0,1);
        coinsTxt.rectTransform.anchoredPosition = new Vector2(10,-10);
        coinsTxt.text = "Coins: 0";

        var uiManagerGO = new GameObject("UIManager");
        var ui = uiManagerGO.AddComponent<UIManager>();
        ui.coinsText = coinsTxt;

        // shop panel (simple)
        var shopGO = new GameObject("ShopPanel");
        shopGO.transform.SetParent(canvasGO.transform, false);
        var img = shopGO.AddComponent<Image>();
        img.color = new Color(0,0,0,0.5f);
        shopGO.GetComponent<RectTransform>().anchoredPosition = new Vector2(-10, -60);
        shopGO.GetComponent<RectTransform>().sizeDelta = new Vector2(250,120);
        shopGO.SetActive(false);
        ui.shopPanel = shopGO;

        // buttons
        var btn1 = CreateButton(canvasGO.transform, "BuyShield", new Vector2(0,-70), "Buy Shield");
        btn1.onClick.AddListener(()=>{ var shop = new GameObject().AddComponent<ShopManager>(); shop.player = player.GetComponent<PlayerController>(); shop.BuyShield(); Destroy(shop.gameObject); });
        var btn2 = CreateButton(canvasGO.transform, "BuyTool", new Vector2(0,-100), "Buy Tool");
        btn2.onClick.AddListener(()=>{ var shop = new GameObject().AddComponent<ShopManager>(); shop.player = player.GetComponent<PlayerController>(); shop.BuyTool(); Destroy(shop.gameObject); });
    }

    static UnityEngine.UI.Button CreateButton(Transform parent, string name, Vector2 pos, string text)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = new Color(1,1,1,0.9f);
        var btn = go.AddComponent<UnityEngine.UI.Button>();
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(180,24);
        rect.anchoredPosition = pos;

        var txt = new GameObject("Text").AddComponent<TextMeshProUGUI>();
        txt.transform.SetParent(go.transform, false);
        txt.text = text;
        txt.alignment = TextAlignmentOptions.Center;
        txt.rectTransform.sizeDelta = rect.sizeDelta;
        txt.fontSize = 18;
        return btn;
    }

    static GameObject CreateCoinPrefab()
    {
        var coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.transform.localScale = new Vector3(0.3f,0.05f,0.3f);
        coin.AddComponent<BoxCollider>().isTrigger = true;
        coin.AddComponent<Coin>();
        coin.name = "CoinPrefab";
        coin.SetActive(false);
        return coin;
    }

    static GameObject CreateObstaclePrefab()
    {
        var obs = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obs.transform.localScale = new Vector3(1.5f,1.5f,1.5f);
        obs.AddComponent<Rigidbody>().isKinematic = true;
        obs.AddComponent<BoxCollider>();
        obs.AddComponent<Obstacle>();
        obs.tag = "Obstacle";
        obs.name = "ObstaclePrefab";
        obs.SetActive(false);
        return obs;
    }

    static GameObject CreateEnemyPrefab()
    {
        var enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.transform.localScale = new Vector3(0.8f,1.0f,0.8f);
        enemy.AddComponent<NavMeshAgentPlaceholder>();
        var ai = enemy.AddComponent<EnemyAI>();
        enemy.name = "EnemyPrefab";
        enemy.SetActive(false);
        return enemy;
    }
}
