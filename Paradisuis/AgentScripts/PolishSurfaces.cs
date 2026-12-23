using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class PolishSurfaces
{
    private const string BrickBasePath = "Assets/_Project/Art/Textures/AncientBrick_BaseColor.png";
    private const string BrickNormalPath = "Assets/_Project/Art/Textures/AncientBrick_Normal.png";
    private const string StoneBasePath = "Assets/_Project/Art/Textures/WornStone_BaseColor.png";
    private const string StoneNormalPath = "Assets/_Project/Art/Textures/WornStone_Normal.png";
    private const string CheckpointPrefabPath = "Assets/_Project/Prefabs/Environment/Checkpoint.prefab";
    private const string ExtendedMeshRootPath = "Assets/_Project/Art/Models/ExtendedTowerBricks";

    private sealed class TextureData
    {
        public Color32[] Pixels;
        public float[] Heights;
    }

    public static string Apply()
    {
        TextureData brickData = BuildBrickTexture(512);
        TextureData stoneData = BuildStoneTexture(512);
        Texture2D brickBase = SaveTexture(BrickBasePath, brickData.Pixels, 512, false);
        Texture2D brickNormal = SaveTexture(
            BrickNormalPath,
            BuildNormalMap(brickData.Heights, 512, 6f),
            512,
            true);
        Texture2D stoneBase = SaveTexture(StoneBasePath, stoneData.Pixels, 512, false);
        Texture2D stoneNormal = SaveTexture(
            StoneNormalPath,
            BuildNormalMap(stoneData.Heights, 512, 5f),
            512,
            true);

        ApplyMaterial(
            "Assets/_Project/Art/Materials/TowerBrickDark.mat",
            brickBase,
            brickNormal,
            new Color(0.72f, 0.73f, 0.74f),
            0.3f,
            0.38f,
            Vector2.one);
        ApplyMaterial(
            "Assets/_Project/Art/Materials/TowerBrickMid.mat",
            brickBase,
            brickNormal,
            new Color(0.86f, 0.84f, 0.81f),
            0.3f,
            0.38f,
            Vector2.one);
        ApplyMaterial(
            "Assets/_Project/Art/Materials/TowerBrickLight.mat",
            brickBase,
            brickNormal,
            new Color(0.98f, 0.93f, 0.87f),
            0.3f,
            0.38f,
            Vector2.one);
        ApplyMaterial(
            "Assets/_Project/Art/Materials/ParadisiusGround.mat",
            stoneBase,
            stoneNormal,
            new Color(0.96f, 0.94f, 0.89f),
            0.16f,
            0.28f,
            new Vector2(3f, 2f));
        ApplyMaterial(
            "Assets/_Project/Art/Materials/ParadisiusSteps.mat",
            stoneBase,
            stoneNormal,
            new Color(0.93f, 0.91f, 0.86f),
            0.16f,
            0.28f,
            new Vector2(3f, 2f));
        ApplyMortarMaterial();
        HideCheckpointBeacon();
        ExtendTowerWall();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return "Applied weathered stone surfaces and hid checkpoint beacon visuals.";
    }

    public static string Verify()
    {
        int checkpointCount = 0;
        foreach (Paradisius.Core.Checkpoint checkpoint in
                 UnityEngine.Object.FindObjectsByType<Paradisius.Core.Checkpoint>(
                     FindObjectsSortMode.None))
        {
            checkpointCount++;
            BoxCollider trigger = checkpoint.GetComponent<BoxCollider>();
            Transform beacon = checkpoint.transform.Find("Checkpoint Beacon");
            Renderer[] renderers = beacon == null
                ? Array.Empty<Renderer>()
                : beacon.GetComponentsInChildren<Renderer>(true);
            if (!checkpoint.enabled || trigger == null || !trigger.enabled || !trigger.isTrigger ||
                renderers.Length == 0 || Array.Exists(renderers, renderer => renderer.enabled))
            {
                throw new InvalidOperationException(
                    "Checkpoint visual or trigger verification failed: " + checkpoint.name);
            }
        }

        if (checkpointCount == 0)
        {
            throw new InvalidOperationException("No checkpoints were found in the open scene.");
        }

        VerifyMaterial("Assets/_Project/Art/Materials/TowerBrickMid.mat");
        VerifyMaterial("Assets/_Project/Art/Materials/ParadisiusGround.mat");
        VerifyMaterial("Assets/_Project/Art/Materials/ParadisiusSteps.mat");
        VerifyExtendedWall();
        return "Verified " + checkpointCount +
               " invisible checkpoints with enabled triggers, textured surfaces, and extended brickwork.";
    }

    private static TextureData BuildBrickTexture(int size)
    {
        TextureData data = new TextureData
        {
            Pixels = new Color32[size * size],
            Heights = new float[size * size]
        };

        for (int y = 0; y < size; y++)
        {
            float v = (y + 0.5f) / size;
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size;
                int index = y * size + x;
                float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
                float bevel = SmoothStepRange(0.012f, 0.055f, edge);
                float broad = Mathf.PerlinNoise(u * 7f + 2.3f, v * 9f + 6.1f);
                float grain = Mathf.PerlinNoise(u * 47f + 11.7f, v * 53f + 4.4f);
                float pores = Mathf.PerlinNoise(u * 137f + 18.2f, v * 131f + 9.6f);
                float variation = 0.84f + (broad - 0.5f) * 0.2f +
                                  (grain - 0.5f) * 0.14f + (pores - 0.5f) * 0.08f;
                float edgeShade = Mathf.Lerp(0.66f, 1f, bevel);
                float pitting = pores > 0.82f ? 0.78f : 1f;
                data.Pixels[index] = new Color32(
                    ToByte(126f * variation * edgeShade * pitting),
                    ToByte(111f * variation * edgeShade * pitting),
                    ToByte(94f * variation * edgeShade * pitting),
                    255);
                data.Heights[index] = 0.18f + bevel * 0.58f +
                                      (broad - 0.5f) * 0.1f +
                                      (grain - 0.5f) * 0.08f -
                                      Mathf.Max(0f, pores - 0.82f) * 0.35f;
            }
        }

        return data;
    }

    private static TextureData BuildStoneTexture(int size)
    {
        TextureData data = new TextureData
        {
            Pixels = new Color32[size * size],
            Heights = new float[size * size]
        };
        int cellWidth = size / 4;
        int cellHeight = size / 4;

        for (int y = 0; y < size; y++)
        {
            int row = y / cellHeight;
            float v = (y % cellHeight + 0.5f) / cellHeight;
            for (int x = 0; x < size; x++)
            {
                int shiftedX = (x + (row % 2) * (cellWidth / 2)) % size;
                int column = shiftedX / cellWidth;
                float u = (shiftedX % cellWidth + 0.5f) / cellWidth;
                int index = y * size + x;
                float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
                float bevel = SmoothStepRange(0.035f, 0.14f, edge);
                float broad = Mathf.PerlinNoise(u * 8f + column * 13.1f, v * 8f + row * 7.7f);
                float grain = Mathf.PerlinNoise(u * 71f + column * 5.3f, v * 67f + row * 9.1f);
                float cellTone = CellVariation(column, row);
                float variation = 0.87f + cellTone * 0.13f +
                                  (broad - 0.5f) * 0.16f +
                                  (grain - 0.5f) * 0.1f;
                float jointShade = Mathf.Lerp(0.46f, 1f, bevel);
                data.Pixels[index] = new Color32(
                    ToByte(151f * variation * jointShade),
                    ToByte(145f * variation * jointShade),
                    ToByte(132f * variation * jointShade),
                    255);
                data.Heights[index] = 0.14f + bevel * 0.52f +
                                      (broad - 0.5f) * 0.08f +
                                      (grain - 0.5f) * 0.045f;
            }
        }

        return data;
    }

    private static float CellVariation(int x, int y)
    {
        float value = Mathf.Sin((x + 1) * 127.1f + (y + 1) * 311.7f) * 43758.5453f;
        return Mathf.Repeat(value, 1f);
    }

    private static float SmoothStepRange(float edge0, float edge1, float value)
    {
        float t = Mathf.Clamp01((value - edge0) / (edge1 - edge0));
        return t * t * (3f - 2f * t);
    }

    private static Color32[] BuildNormalMap(float[] heights, int size, float strength)
    {
        Color32[] pixels = new Color32[heights.Length];
        for (int y = 0; y < size; y++)
        {
            int previousY = (y - 1 + size) % size;
            int nextY = (y + 1) % size;
            for (int x = 0; x < size; x++)
            {
                int previousX = (x - 1 + size) % size;
                int nextX = (x + 1) % size;
                int index = y * size + x;
                float dx = (heights[y * size + nextX] - heights[y * size + previousX]) * strength;
                float dy = (heights[nextY * size + x] - heights[previousY * size + x]) * strength;
                Vector3 normal = new Vector3(-dx, -dy, 1f).normalized;
                pixels[index] = new Color32(
                    ToByte((normal.x + 1f) * 127.5f),
                    ToByte((normal.y + 1f) * 127.5f),
                    ToByte((normal.z + 1f) * 127.5f),
                    255);
            }
        }

        return pixels;
    }

    private static Texture2D SaveTexture(
        string assetPath,
        Color32[] pixels,
        int size,
        bool normalMap)
    {
        Texture2D generated = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
        generated.SetPixels32(pixels);
        generated.Apply(false, false);
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string absolutePath = Path.Combine(projectRoot, assetPath);
        File.WriteAllBytes(absolutePath, generated.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(generated);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            throw new InvalidOperationException("Could not configure generated texture: " + assetPath);
        }

        importer.textureType = normalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.sRGBTexture = !normalMap;
        importer.mipmapEnabled = true;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.filterMode = FilterMode.Trilinear;
        importer.maxTextureSize = 1024;
        importer.textureCompression = TextureImporterCompression.Compressed;
        importer.SaveAndReimport();

        Texture2D imported = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        if (imported == null)
        {
            throw new InvalidOperationException("Generated texture failed to import: " + assetPath);
        }

        return imported;
    }

    private static void ApplyMaterial(
        string path,
        Texture2D baseTexture,
        Texture2D normalTexture,
        Color tint,
        float smoothness,
        float bumpScale,
        Vector2 tiling)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            throw new InvalidOperationException("Surface material is missing: " + path);
        }

        if (material.HasProperty("_MainTex"))
        {
            material.SetTexture("_MainTex", baseTexture);
            material.SetTextureScale("_MainTex", tiling);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", tint);
        }

        if (material.HasProperty("_BumpMap"))
        {
            material.SetTexture("_BumpMap", normalTexture);
            material.SetTextureScale("_BumpMap", tiling);
            material.SetFloat("_BumpScale", bumpScale);
            material.EnableKeyword("_NORMALMAP");
        }

        if (material.HasProperty("_Glossiness"))
        {
            material.SetFloat("_Glossiness", smoothness);
        }

        if (material.HasProperty("_Metallic"))
        {
            material.SetFloat("_Metallic", 0f);
        }

        EditorUtility.SetDirty(material);
    }

    private static void ApplyMortarMaterial()
    {
        const string path = "Assets/_Project/Art/Materials/TowerMortar.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            throw new InvalidOperationException("Mortar material is missing: " + path);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", new Color(0.12f, 0.115f, 0.105f));
        }

        if (material.HasProperty("_Glossiness"))
        {
            material.SetFloat("_Glossiness", 0.08f);
        }

        EditorUtility.SetDirty(material);
    }

    private static void HideCheckpointBeacon()
    {
        GameObject checkpoint = PrefabUtility.LoadPrefabContents(CheckpointPrefabPath);
        try
        {
            Transform beacon = checkpoint.transform.Find("Checkpoint Beacon");
            MeshRenderer renderer = beacon == null ? null : beacon.GetComponent<MeshRenderer>();
            if (renderer == null)
            {
                throw new InvalidOperationException("Checkpoint prefab has no Beacon MeshRenderer.");
            }

            renderer.enabled = false;
            if (PrefabUtility.SaveAsPrefabAsset(checkpoint, CheckpointPrefabPath) == null)
            {
                throw new InvalidOperationException("Could not save the invisible checkpoint prefab.");
            }
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(checkpoint);
        }

        Paradisius.Core.Checkpoint[] sceneCheckpoints =
            UnityEngine.Object.FindObjectsByType<Paradisius.Core.Checkpoint>(FindObjectsSortMode.None);
        foreach (Paradisius.Core.Checkpoint sceneCheckpoint in sceneCheckpoints)
        {
            Transform beacon = sceneCheckpoint.transform.Find("Checkpoint Beacon");
            Renderer[] renderers = beacon == null
                ? Array.Empty<Renderer>()
                : beacon.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
            {
                throw new InvalidOperationException(
                    "Checkpoint in the open scene has no beacon renderer: " + sceneCheckpoint.name);
            }

            foreach (Renderer renderer in renderers)
            {
                renderer.enabled = false;
                EditorUtility.SetDirty(renderer);
            }

            EditorSceneManager.MarkSceneDirty(sceneCheckpoint.gameObject.scene);
        }

        Scene activeScene = SceneManager.GetActiveScene();
        if (sceneCheckpoints.Length == 0 || !EditorSceneManager.SaveScene(activeScene))
        {
            throw new InvalidOperationException("Could not save invisible checkpoint visuals to the open scene.");
        }
    }

    private static void ExtendTowerWall()
    {
        GameObject wall = GameObject.Find("Tower Brick Walls");
        Transform backing = wall == null ? null : wall.transform.Find("Dark Mortar Backing");
        if (wall == null || backing == null)
        {
            throw new InvalidOperationException("The generated tower wall or its backing is missing.");
        }

        backing.localPosition = new Vector3(210f, 8f, 4.42f);
        backing.localScale = new Vector3(590f, 44f, 0.5f);
        MeshRenderer backingRenderer = backing.GetComponent<MeshRenderer>();
        Material mortar = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/_Project/Art/Materials/TowerMortar.mat");
        if (backingRenderer == null || mortar == null)
        {
            throw new InvalidOperationException("The wall backing renderer or mortar material is missing.");
        }

        backingRenderer.sharedMaterial = mortar;

        GameObject sample = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Mesh brickMesh = sample.GetComponent<MeshFilter>().sharedMesh;
        UnityEngine.Object.DestroyImmediate(sample);
        List<CombineInstance>[] groups =
        {
            new List<CombineInstance>(),
            new List<CombineInstance>(),
            new List<CombineInstance>()
        };

        const float leftEdge = -80f;
        const float rightEdge = 500f;
        const float brickWidth = 2.46f;
        const float brickHeight = 0.68f;
        const float horizontalGap = 0.16f;
        const float verticalStep = 0.78f;
        const float firstRowY = -13.2f;
        const float brickDepth = 0.22f;
        const float brickFrontZ = 4.08f;
        int row = 0;
        for (float brickBottom = firstRowY; brickBottom < 29f; brickBottom += verticalStep, row++)
        {
            float rowOffset = row % 2 == 0 ? 0f : (brickWidth + horizontalGap) * 0.5f;
            int column = 0;
            float brickX = leftEdge - rowOffset;
            while (brickX < rightEdge)
            {
                int materialIndex = (row + column * 2) % groups.Length;
                float width = brickWidth + ((row * 3 + column * 7) % 5 - 2) * 0.055f;
                float height = brickHeight + ((row + column) % 3 - 1) * 0.025f;
                groups[materialIndex].Add(new CombineInstance
                {
                    mesh = brickMesh,
                    transform = Matrix4x4.TRS(
                        new Vector3(brickX + width * 0.5f, brickBottom + height * 0.5f, brickFrontZ),
                        Quaternion.identity,
                        new Vector3(width, height, brickDepth))
                });
                brickX += width + horizontalGap;
                column++;
            }
        }

        for (int index = 0; index < groups.Length; index++)
        {
            string meshPath = ExtendedMeshRootPath + index + ".asset";
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            bool createAsset = mesh == null;
            if (createAsset)
            {
                mesh = new Mesh();
                mesh.name = "Extended Tower Brick Mesh " + index;
            }
            else
            {
                mesh.Clear();
            }

            mesh.indexFormat = IndexFormat.UInt32;
            mesh.CombineMeshes(groups[index].ToArray(), true, true);
            if (createAsset)
            {
                AssetDatabase.CreateAsset(mesh, meshPath);
            }
            else
            {
                EditorUtility.SetDirty(mesh);
            }

            Transform layer = wall.transform.Find("Brick Tone " + (index + 1));
            if (layer == null)
            {
                throw new InvalidOperationException("Tower wall is missing brick tone layer " + (index + 1) + ".");
            }

            MeshFilter filter = layer.GetComponent<MeshFilter>();
            MeshRenderer renderer = layer.GetComponent<MeshRenderer>();
            Material brickMaterial = AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/_Project/Art/Materials/TowerBrick" +
                (index == 0 ? "Dark" : index == 1 ? "Mid" : "Light") + ".mat");
            if (filter == null || renderer == null || brickMaterial == null)
            {
                throw new InvalidOperationException("A tower wall brick layer is incomplete.");
            }

            filter.sharedMesh = mesh;
            renderer.sharedMaterial = brickMaterial;
            EditorUtility.SetDirty(filter);
            EditorUtility.SetDirty(renderer);
        }

        Camera camera = Camera.main;
        if (camera == null)
        {
            throw new InvalidOperationException("The main camera is missing.");
        }

        camera.backgroundColor = new Color(0.045f, 0.042f, 0.04f);
        EditorUtility.SetDirty(camera);
        EditorSceneManager.MarkSceneDirty(wall.scene);
        if (!EditorSceneManager.SaveScene(wall.scene))
        {
            throw new InvalidOperationException("Could not save the extended tower wall.");
        }
    }

    private static void VerifyExtendedWall()
    {
        GameObject wall = GameObject.Find("Tower Brick Walls");
        Transform backing = wall == null ? null : wall.transform.Find("Dark Mortar Backing");
        MeshRenderer backingRenderer = backing == null ? null : backing.GetComponent<MeshRenderer>();
        if (backingRenderer == null || backingRenderer.bounds.min.x > -84f ||
            backingRenderer.bounds.max.x < 504f || backingRenderer.bounds.min.y > -13.9f ||
            backingRenderer.bounds.max.y < 29.9f)
        {
            throw new InvalidOperationException("Tower wall backing does not cover the extended level bounds.");
        }

        for (int index = 1; index <= 3; index++)
        {
            Transform layer = wall.transform.Find("Brick Tone " + index);
            MeshFilter filter = layer == null ? null : layer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null ||
                filter.sharedMesh.bounds.min.y > -13f || filter.sharedMesh.bounds.max.y < 29f)
            {
                throw new InvalidOperationException("Extended brick layer failed verification: " + index);
            }
        }

        Camera camera = Camera.main;
        if (camera == null || camera.backgroundColor == Color.black)
        {
            throw new InvalidOperationException("The camera still clears to black outside the wall.");
        }
    }

    private static void VerifyMaterial(string path)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null || material.GetTexture("_MainTex") == null ||
            material.GetTexture("_BumpMap") == null)
        {
            throw new InvalidOperationException("Surface maps are missing from material: " + path);
        }
    }

    private static byte ToByte(float value)
    {
        return (byte)Mathf.Clamp(Mathf.RoundToInt(value), 0, 255);
    }
}
