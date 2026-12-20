using System;
using Paradisius.Doubt;
using Paradisius.Level;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class PolishTorches
{
    private const string MainScenePath = "Assets/_Project/Scenes/Paradisius.unity";
    private const string TorchPrefabPath = "Assets/_Project/Prefabs/Environment/Torch.prefab";
    private const string FlameTexturePath = "Assets/_Project/Art/Textures/KenneyFlame_01.png";
    private const string FlameCoreTexturePath = "Assets/_Project/Art/Textures/KenneyFlame_05.png";
    private const string GlowTexturePath = "Assets/_Project/Art/Textures/KenneyLight_01.png";
    private const string FlameMaterialPath = "Assets/_Project/Art/Materials/TorchFlameParticles.mat";
    private const string FlameCoreMaterialPath = "Assets/_Project/Art/Materials/TorchFlameCore.mat";
    private const string GlowMaterialPath = "Assets/_Project/Art/Materials/TorchGlow.mat";

    public static string Apply()
    {
        ConfigureSpriteTexture(FlameTexturePath);
        ConfigureSpriteTexture(FlameCoreTexturePath);
        ConfigureSpriteTexture(GlowTexturePath);

        Sprite flameSprite = AssetDatabase.LoadAssetAtPath<Sprite>(FlameTexturePath);
        Texture2D flameTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(FlameTexturePath);
        Sprite flameCoreSprite = AssetDatabase.LoadAssetAtPath<Sprite>(FlameCoreTexturePath);
        Texture2D flameCoreTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(FlameCoreTexturePath);
        Sprite glowSprite = AssetDatabase.LoadAssetAtPath<Sprite>(GlowTexturePath);
        Texture2D glowTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(GlowTexturePath);
        if (flameSprite == null || flameTexture == null ||
            flameCoreSprite == null || flameCoreTexture == null ||
            glowSprite == null || glowTexture == null)
        {
            throw new InvalidOperationException("A Kenney flame or glow texture did not import as a sprite.");
        }

        Material flameMaterial = GetSpriteMaterial(
            flameTexture,
            FlameMaterialPath,
            "Torch Flame Particles");
        Material flameCoreMaterial = GetSpriteMaterial(
            flameCoreTexture,
            FlameCoreMaterialPath,
            "Torch Flame Core");
        Material glowMaterial = GetSpriteMaterial(
            glowTexture,
            GlowMaterialPath,
            "Torch Glow");
        UpdateTorchPrefab(
            flameCoreSprite,
            flameCoreMaterial,
            flameMaterial,
            glowSprite,
            glowMaterial);
        UpdateMainSceneLighting();
        UpdateTorchMaterials();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        return "Updated the torch prefab and Paradisius scene lighting.";
    }

    private static void ConfigureSpriteTexture(string path)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            throw new InvalidOperationException("Texture has no TextureImporter: " + path);
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 512f;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
    }

    private static Material GetSpriteMaterial(Texture2D texture, string path, string name)
    {
        Shader shader = Shader.Find("Legacy Shaders/Particles/Additive");
        if (shader == null)
        {
            throw new InvalidOperationException("The built-in additive particle shader is unavailable.");
        }

        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            material.name = name;
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            material.shader = shader;
        }

        material.SetTexture("_MainTex", texture);
        material.SetColor("_TintColor", Color.white);
        material.renderQueue = 3000;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void UpdateTorchPrefab(
        Sprite flameCoreSprite,
        Material flameCoreMaterial,
        Material particleMaterial,
        Sprite glowSprite,
        Material glowMaterial)
    {
        GameObject torch = PrefabUtility.LoadPrefabContents(TorchPrefabPath);
        try
        {
            Transform flameTransform = torch.transform.Find("Flame");
            Transform lightTransform = torch.transform.Find("Warm Light");
            if (flameTransform == null || lightTransform == null)
            {
                throw new InvalidOperationException("The torch prefab is missing its Flame or Warm Light child.");
            }

            MeshFilter meshFilter = flameTransform.GetComponent<MeshFilter>();
            if (meshFilter != null)
            {
                UnityEngine.Object.DestroyImmediate(meshFilter, true);
            }

            MeshRenderer meshRenderer = flameTransform.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                UnityEngine.Object.DestroyImmediate(meshRenderer, true);
            }

            SpriteRenderer spriteRenderer = flameTransform.GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = flameTransform.gameObject.AddComponent<SpriteRenderer>();
            }

            flameTransform.localPosition = new Vector3(0f, 1.5f, -0.04f);
            flameTransform.localScale = new Vector3(1.1f, 1.5f, 1f);
            spriteRenderer.sharedMaterial = flameCoreMaterial;
            spriteRenderer.color = new Color(1f, 0.78f, 0.5f, 1f);
            spriteRenderer.sprite = flameCoreSprite;
            spriteRenderer.sortingOrder = 2;
            ConfigureGlowSprite(torch.transform, glowSprite, glowMaterial);

            Light torchLight = lightTransform.GetComponent<Light>();
            if (torchLight == null)
            {
                throw new InvalidOperationException("The torch prefab Warm Light child has no Light component.");
            }

            torchLight.color = new Color(1f, 0.48f, 0.2f);
            torchLight.intensity = 2.6f;
            torchLight.range = 8.5f;
            torchLight.shadows = LightShadows.None;

            TorchFlicker flicker = torch.GetComponent<TorchFlicker>();
            if (flicker == null)
            {
                flicker = torch.AddComponent<TorchFlicker>();
            }

            flicker.targetLight = torchLight;
            flicker.flame = flameTransform;
            flicker.baseIntensity = 2.6f;
            flicker.flickerStrength = 0.16f;
            flicker.flickerSpeed = 7f;

            ConfigureFlameParticles(torch.transform, particleMaterial);
            PrefabUtility.SaveAsPrefabAsset(torch, TorchPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(torch);
        }
    }

    private static void ConfigureGlowSprite(Transform torch, Sprite glowSprite, Material glowMaterial)
    {
        Transform glowTransform = torch.Find("Flame Glow");
        GameObject glowObject;
        if (glowTransform == null)
        {
            glowObject = new GameObject("Flame Glow");
            glowObject.transform.SetParent(torch, false);
        }
        else
        {
            glowObject = glowTransform.gameObject;
        }

        glowObject.transform.localPosition = new Vector3(0f, 1.48f, 0.02f);
        glowObject.transform.localScale = new Vector3(1.7f, 1.7f, 1f);
        SpriteRenderer renderer = glowObject.GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            renderer = glowObject.AddComponent<SpriteRenderer>();
        }

        renderer.sprite = glowSprite;
        renderer.sharedMaterial = glowMaterial;
        renderer.color = new Color(1f, 0.42f, 0.12f, 0.12f);
        renderer.sortingOrder = 1;
    }

    private static void ConfigureFlameParticles(Transform torch, Material flameMaterial)
    {
        Transform particlesTransform = torch.Find("Flame Particles");
        GameObject particlesObject;
        if (particlesTransform == null)
        {
            particlesObject = new GameObject("Flame Particles", typeof(ParticleSystem));
            particlesObject.transform.SetParent(torch, false);
        }
        else
        {
            particlesObject = particlesTransform.gameObject;
            if (particlesObject.GetComponent<ParticleSystem>() == null)
            {
                particlesObject.AddComponent<ParticleSystem>();
            }
        }

        particlesObject.transform.localPosition = new Vector3(0f, 1.43f, -0.02f);
        ParticleSystem particles = particlesObject.GetComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.loop = true;
        main.duration = 1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.32f, 0.58f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.24f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.32f);
        main.startColor = Color.white;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 24;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.enabled = true;
        emission.rateOverTime = 14f;

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 7f;
        shape.radius = 0.035f;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(1f, 0.88f, 0.38f), 0f),
                new GradientColorKey(new Color(1f, 0.42f, 0.12f), 0.55f),
                new GradientColorKey(new Color(0.72f, 0.12f, 0.025f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0.95f, 0f),
                new GradientAlphaKey(0.7f, 0.55f),
                new GradientAlphaKey(0f, 1f)
            });
        ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = particles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(
            1f,
            new AnimationCurve(
                new Keyframe(0f, 0.65f),
                new Keyframe(0.55f, 1f),
                new Keyframe(1f, 0.15f)));

        ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.alignment = ParticleSystemRenderSpace.View;
        renderer.sharedMaterial = flameMaterial;
        renderer.sortingOrder = 3;
    }

    private static void UpdateMainSceneLighting()
    {
        Scene scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
        ConnectFirstTorchInstance(scene);

        GameObject directionalLightObject = GameObject.Find("Directional Light");
        Light directionalLight = directionalLightObject != null
            ? directionalLightObject.GetComponent<Light>()
            : null;
        if (directionalLight == null)
        {
            throw new InvalidOperationException("The Paradisius scene has no Directional Light.");
        }

        directionalLight.color = new Color(0.72f, 0.78f, 0.96f);
        directionalLight.intensity = 0.42f;
        directionalLight.shadows = LightShadows.Soft;
        directionalLight.shadowStrength = 0.68f;

        LightingController lightingController =
            directionalLightObject.GetComponent<LightingController>();
        if (lightingController != null)
        {
            SerializedObject serializedController = new SerializedObject(lightingController);
            SerializedProperty maximumIntensity =
                serializedController.FindProperty("maximumIntensity");
            if (maximumIntensity != null)
            {
                maximumIntensity.floatValue = 0.42f;
                serializedController.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.035f, 0.052f, 0.09f);
        RenderSettings.ambientEquatorColor = new Color(0.085f, 0.064f, 0.05f);
        RenderSettings.ambientGroundColor = new Color(0.018f, 0.018f, 0.025f);
        RenderSettings.ambientIntensity = 0.55f;
        RenderSettings.reflectionIntensity = 0.35f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.012f, 0.02f, 0.04f);
        RenderSettings.fogStartDistance = 45f;
        RenderSettings.fogEndDistance = 180f;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, MainScenePath);
    }

    private static void ConnectFirstTorchInstance(Scene scene)
    {
        GameObject torchGroup = GameObject.Find("Torches");
        Transform existingTorch = torchGroup != null
            ? torchGroup.transform.Find("Torch_01")
            : null;
        if (existingTorch == null || PrefabUtility.IsPartOfPrefabInstance(existingTorch.gameObject))
        {
            return;
        }

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(TorchPrefabPath);
        GameObject replacement = PrefabUtility.InstantiatePrefab(prefab, scene) as GameObject;
        if (replacement == null)
        {
            throw new InvalidOperationException("Could not instantiate the updated torch prefab.");
        }

        replacement.name = existingTorch.name;
        replacement.transform.SetParent(torchGroup.transform, false);
        replacement.transform.localPosition = existingTorch.localPosition;
        replacement.transform.localRotation = existingTorch.localRotation;
        replacement.transform.localScale = existingTorch.localScale;
        UnityEngine.Object.DestroyImmediate(existingTorch.gameObject);
    }

    private static void UpdateTorchMaterials()
    {
        SetMaterial(
            "Assets/_Project/Art/Materials/TorchBowl.mat",
            "_Metallic",
            0.62f);
        SetMaterial(
            "Assets/_Project/Art/Materials/TorchBowl.mat",
            "_Glossiness",
            0.38f);
        SetMaterial(
            "Assets/_Project/Art/Materials/TorchPost.mat",
            "_Glossiness",
            0.18f);
    }

    private static void SetMaterial(string path, string property, float value)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            throw new InvalidOperationException("Torch material is missing: " + path);
        }

        if (material.HasProperty(property))
        {
            material.SetFloat(property, value);
            EditorUtility.SetDirty(material);
        }
    }
}
