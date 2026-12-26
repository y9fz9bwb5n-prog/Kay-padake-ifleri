#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using KayipAdaKasifleri;

public static class IslandSceneBuilder
{
    [MenuItem("Kayip Ada/Build Gizemli Sahil Scene")]
    public static void BuildScene()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "GizemliSahil";

        // Lighting and sky
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.72f, 0.78f, 0.82f);
        var sun = Object.FindObjectOfType<Light>();
        if (sun != null)
        {
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            sun.intensity = 1.25f;
            sun.color = new Color(1f, 0.91f, 0.75f);
        }

        // Island base and beach
        CreatePrimitive("Island Sand", PrimitiveType.Cylinder, new Vector3(0, -0.65f, 0), new Vector3(22, 0.65f, 22), new Color(0.86f, 0.72f, 0.46f));
        CreatePrimitive("Ocean", PrimitiveType.Cube, new Vector3(0, -1.35f, 0), new Vector3(200, 0.35f, 200), new Color(0.08f, 0.48f, 0.68f));
        CreatePrimitive("Jungle Path", PrimitiveType.Cube, new Vector3(0, -0.28f, 2.5f), new Vector3(3.2f, 0.12f, 10f), new Color(0.48f, 0.34f, 0.19f));

        // Simple stylized jungle trees
        for (int i = 0; i < 9; i++)
        {
            float z = -1f + i * 1.25f;
            CreatePalm(new Vector3(-4.8f, 0f, z));
            CreatePalm(new Vector3(4.8f, 0f, z + 0.45f));
        }

        // Player
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0, 1.15f, -7f);
        player.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.95f, 0.42f, 0.16f));
        var oldCapsuleCollider = player.GetComponent<CapsuleCollider>();
        if (oldCapsuleCollider != null) Object.DestroyImmediate(oldCapsuleCollider);
        var controller = player.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.42f;
        controller.center = new Vector3(0, 0, 0);
        var movement = player.AddComponent<PlayerMovement>();

        // Camera
        var cameraObject = Camera.main != null ? Camera.main.gameObject : new GameObject("Main Camera");
        cameraObject.name = "Main Camera";
        var camera = cameraObject.GetComponent<Camera>();
        if (camera == null) camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = player.transform.position + new Vector3(0, 4.5f, -6f);
        var cameraFollow = cameraObject.GetComponent<ThirdPersonCamera>();
        if (cameraFollow == null) cameraFollow = cameraObject.AddComponent<ThirdPersonCamera>();
        SetObjectReference(cameraFollow, "target", player.transform);
        SetObjectReference(movement, "cameraTransform", camera.transform);

        // Treasure chest: base and lid
        var chest = CreatePrimitive("Treasure Chest", PrimitiveType.Cube, new Vector3(0, 0.25f, 7f), new Vector3(1.35f, 0.65f, 0.85f), new Color(0.38f, 0.19f, 0.08f));
        var goldBand = CreatePrimitive("Chest Gold Band", PrimitiveType.Cube, new Vector3(0, 0.27f, 7f), new Vector3(1.4f, 0.12f, 0.9f), new Color(1f, 0.68f, 0.12f));
        Object.DestroyImmediate(goldBand.GetComponent<Collider>());
        var chestTrigger = chest.GetComponent<BoxCollider>();
        chestTrigger.isTrigger = true;
        chestTrigger.size = new Vector3(1.5f, 1.8f, 1.5f);
        chest.AddComponent<QuestTrigger>();
        SetEnum(chest.GetComponent<QuestTrigger>(), "kind", 1);

        // Clue marker
        var clue = CreatePrimitive("First Clue", PrimitiveType.Sphere, new Vector3(0, 0.65f, 1f), new Vector3(0.55f, 0.55f, 0.55f), new Color(1f, 0.85f, 0.18f));
        var clueCollider = clue.GetComponent<SphereCollider>();
        clueCollider.isTrigger = true;
        clue.AddComponent<QuestTrigger>();
        SetEnum(clue.GetComponent<QuestTrigger>(), "kind", 0);

        // UI
        var canvasObject = new GameObject("Game UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);

        var safeAreaObject = CreateUIElement("Safe Area", canvasObject.transform);
        var safeAreaRect = safeAreaObject.GetComponent<RectTransform>();
        safeAreaRect.anchorMin = Vector2.zero;
        safeAreaRect.anchorMax = Vector2.one;
        safeAreaRect.offsetMin = Vector2.zero;
        safeAreaRect.offsetMax = Vector2.zero;
        safeAreaObject.AddComponent<SafeAreaFitter>();

        var quest = CreateText(safeAreaObject.transform, "Quest Text", "Görev: Sahili keşfet ve ilk ipucunu bul.", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -90), new Vector2(900, 110), 34, TextAnchor.MiddleCenter);
        var questManagerObject = new GameObject("Quest Manager");
        questManagerObject.AddComponent<MobileGameSettings>();
        var questManager = questManagerObject.AddComponent<QuestManager>();
        SetObjectReference(questManager, "questText", quest);
        SetObjectReference(clue.GetComponent<QuestTrigger>(), "questManager", questManager);
        SetObjectReference(chest.GetComponent<QuestTrigger>(), "questManager", questManager);

        var joystickBg = CreateUIElement("Joystick Background", safeAreaObject.transform);
        var bgRect = joystickBg.GetComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0, 0);
        bgRect.anchorMax = new Vector2(0, 0);
        bgRect.pivot = new Vector2(0, 0);
        bgRect.anchoredPosition = new Vector2(70, 70);
        bgRect.sizeDelta = new Vector2(250, 250);
        var bgImage = joystickBg.AddComponent<Image>();
        bgImage.color = new Color(1, 1, 1, 0.28f);

        var handle = CreateUIElement("Joystick Handle", joystickBg.transform);
        var handleRect = handle.GetComponent<RectTransform>();
        handleRect.anchorMin = new Vector2(0.5f, 0.5f);
        handleRect.anchorMax = new Vector2(0.5f, 0.5f);
        handleRect.pivot = new Vector2(0.5f, 0.5f);
        handleRect.sizeDelta = new Vector2(100, 100);
        var handleImage = handle.AddComponent<Image>();
        handleImage.color = new Color(1, 1, 1, 0.8f);
        handleImage.raycastTarget = false;

        var joystick = joystickBg.AddComponent<VirtualJoystick>();
        SetObjectReference(joystick, "background", bgRect);
        SetObjectReference(joystick, "handle", handleRect);
        SetObjectReference(movement, "joystick", joystick);

        if (Object.FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/GizemliSahil.unity");
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = player;
        Debug.Log("Gizemli Sahil sahnesi oluşturuldu: Assets/Scenes/GizemliSahil.unity");
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color);
        return go;
    }

    private static void CreatePalm(Vector3 position)
    {
        CreatePrimitive("Palm Trunk", PrimitiveType.Cylinder, position + new Vector3(0, 1.5f, 0), new Vector3(0.22f, 1.5f, 0.22f), new Color(0.36f, 0.22f, 0.1f));
        for (int i = 0; i < 5; i++)
        {
            var leaf = CreatePrimitive("Palm Leaf", PrimitiveType.Capsule, position + new Vector3(Mathf.Cos(i * 1.256f) * 0.9f, 3f, Mathf.Sin(i * 1.256f) * 0.9f), new Vector3(0.18f, 1.1f, 0.38f), new Color(0.12f, 0.42f, 0.2f));
            leaf.transform.rotation = Quaternion.Euler(0, i * 72f, 55f);
        }
    }

    private static Material MakeMaterial(Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = color;
        return material;
    }

    private static GameObject CreateUIElement(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static Text CreateText(Transform parent, string name, string value, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
    {
        var go = CreateUIElement(name, parent);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        var text = go.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private static void SetObjectReference(Object target, string propertyName, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(propertyName).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetEnum(Object target, string propertyName, int value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(propertyName).enumValueIndex = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
