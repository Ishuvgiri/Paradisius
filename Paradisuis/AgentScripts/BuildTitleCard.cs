using System;
using Paradisius.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class BuildTitleCard
{
    private const string StartupScenePath = "Assets/_Project/Scenes/Paradisius.unity";
    private const string MusicPath = "Assets/_Project/Audio/Music/ArtistTheme.wav";
    private const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
    private const string RootName = "Opening Title and Music";

    public static string AddToStartupScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.isLoaded || scene.path != StartupScenePath)
        {
            throw new InvalidOperationException(
                "Open the startup scene before adding the title card: " + StartupScenePath);
        }

        if (GameObject.Find(RootName) != null)
        {
            throw new InvalidOperationException("The opening title and music object already exists.");
        }

        AssetDatabase.ImportAsset(MusicPath, ImportAssetOptions.ForceSynchronousImport);
        AudioClip musicClip = AssetDatabase.LoadAssetAtPath<AudioClip>(MusicPath);
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        if (musicClip == null || font == null)
        {
            throw new InvalidOperationException("The title-card music clip or TextMesh Pro font could not be loaded.");
        }

        GameObject root = new GameObject(RootName);
        AudioSource audioSource = Undo.AddComponent<AudioSource>(root);
        audioSource.clip = musicClip;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = 1f;
        audioSource.spatialBlend = 0f;

        GameObject canvasObject = new GameObject(
            "Title Card Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster),
            typeof(CanvasGroup));
        canvasObject.transform.SetParent(root.transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        CanvasGroup titleGroup = canvasObject.GetComponent<CanvasGroup>();
        titleGroup.alpha = 0f;
        titleGroup.interactable = false;
        titleGroup.blocksRaycasts = false;

        GameObject panelObject = new GameObject("Title Card Panel", typeof(RectTransform), typeof(Image));
        panelObject.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 1f);
        panelRect.anchorMax = new Vector2(0f, 1f);
        panelRect.pivot = new Vector2(0f, 1f);
        panelRect.anchoredPosition = new Vector2(40f, -40f);
        panelRect.sizeDelta = new Vector2(720f, 132f);

        Image panel = panelObject.GetComponent<Image>();
        panel.color = new Color(0.035f, 0.035f, 0.05f, 0.78f);
        panel.raycastTarget = false;

        GameObject textObject = new GameObject("Title Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(panelObject.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(26f, 18f);
        textRect.offsetMax = new Vector2(-26f, -18f);

        TextMeshProUGUI titleText = textObject.GetComponent<TextMeshProUGUI>();
        titleText.font = font;
        titleText.text = "Starring : Yves Saint Ishuv\nThe Misery of an Artist";
        titleText.fontSize = 30f;
        titleText.color = new Color(0.96f, 0.92f, 0.83f, 1f);
        titleText.alignment = TextAlignmentOptions.TopLeft;
        titleText.raycastTarget = false;

        TitleCardMusic titleCard = Undo.AddComponent<TitleCardMusic>(root);
        SerializedObject serializedTitleCard = new SerializedObject(titleCard);
        SetReference(serializedTitleCard, "musicClip", musicClip);
        SetReference(serializedTitleCard, "titleGroup", titleGroup);
        SetReference(serializedTitleCard, "titleText", titleText);
        SetFloat(serializedTitleCard, "fadeInSeconds", 1f);
        SetFloat(serializedTitleCard, "displaySeconds", 4f);
        SetFloat(serializedTitleCard, "fadeOutSeconds", 1.25f);
        serializedTitleCard.ApplyModifiedPropertiesWithoutUndo();

        Undo.RegisterCreatedObjectUndo(root, "Add opening title and music");
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
        {
            throw new InvalidOperationException("Could not save the startup scene with its title card.");
        }

        AssetDatabase.SaveAssets();
        return "Added looping artist theme and a fading upper-left title card to " + StartupScenePath;
    }

    private static void SetReference(SerializedObject serializedObject, string propertyName, UnityEngine.Object value)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new InvalidOperationException("Serialized field was not found: " + propertyName);
        }

        property.objectReferenceValue = value;
    }

    private static void SetFloat(SerializedObject serializedObject, string propertyName, float value)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new InvalidOperationException("Serialized field was not found: " + propertyName);
        }

        property.floatValue = value;
    }
}
