using System;
using System.Collections.Generic;
using Paradisius.Core;
using Paradisius.Doubt;
using Paradisius.Hazards;
using Paradisius.Level;
using Paradisius.Player;
using Paradisius.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class BuildParadisius
{
    private const string MainScenePath = "Assets/_Project/Scenes/Paradisius.unity";
    private const string FloorOneScenePath = "Assets/_Project/Scenes/Floors/Floor1.unity";
    private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";
    private const string KillZonePrefabPath = "Assets/_Project/Prefabs/Hazards/KillZone.prefab";
    private const string CheckpointPrefabPath = "Assets/_Project/Prefabs/Environment/Checkpoint.prefab";
    private const string TorchPrefabPath = "Assets/_Project/Prefabs/Environment/Torch.prefab";
    private const string SpikePrefabPath = "Assets/_Project/Prefabs/Hazards/Spike.prefab";
    private const string ExitGatePrefabPath = "Assets/_Project/Prefabs/Environment/ExitGate.prefab";
    private const string DoubtCanvasPrefabPath = "Assets/_Project/Prefabs/UI/DoubtCanvas.prefab";
    private const string DeathCanvasPrefabPath = "Assets/_Project/Prefabs/UI/DeathScreenCanvas.prefab";
    private const string FloorSettingsPath = "Assets/_Project/Settings/ParadisiusFloorSettings.asset";
    private const string PoolRoot = "Assets/_Project/Data/Dialogue/Pools/";
    private const string TowerBrickMeshRoot = "Assets/_Project/Art/Models/TowerBricks";

    private static Material groundMaterial;
    private static Material stepMaterial;
    private static Material playerMaterial;
    private static Material hazardMaterial;
    private static Material checkpointMaterial;
    private static Material archMaterial;
    private static Material torchPostMaterial;
    private static Material torchBowlMaterial;
    private static Material torchFlameMaterial;
    private static Material towerMortarMaterial;
    private static Material[] towerBrickMaterials;
    private static TMP_FontAsset fontAsset;

    public static string All()
    {
        ConfigureOutputResolution();
        EnsureFolder("Assets/_Project/Art/Materials");
        EnsureFolder("Assets/_Project/Art/Models");
        EnsureFolder("Assets/_Project/Prefabs/Environment");
        EnsureFolder("Assets/_Project/Prefabs/Hazards");
        EnsureFolder("Assets/_Project/Prefabs/Player");
        EnsureFolder("Assets/_Project/Prefabs/UI");
        EnsureFolder("Assets/_Project/Scenes/Floors");

        LoadRequiredPools();
        LoadFont();
        CreateSettingsAndMaterials();
        CreateMainScene();
        CreateFloorOneScene();
        AddScenesToBuildSettings();
        EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        return "Built Paradisius and the Floor1 stub. Main scene: " + MainScenePath;
    }

    private static void ConfigureOutputResolution()
    {
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.defaultIsNativeResolution = false;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = false;
    }

    private static void LoadRequiredPools()
    {
        string[] names =
        {
            "Protective",
            "Assertive",
            "AngryManipulation",
            "Begging",
            "ExtremeMashing",
            "Success",
            "Praise",
            "DeathScreen",
            "Intro",
            "ExitQuestion",
            "ExitStay",
            "ExitClimb"
        };

        for (int index = 0; index < names.Length; index++)
        {
            DialoguePool pool = AssetDatabase.LoadAssetAtPath<DialoguePool>(
                PoolRoot + names[index] + ".asset");
            if (pool == null || !pool.HasLines)
            {
                throw new InvalidOperationException(
                    "Required dialogue pool is missing or empty: " + names[index]);
            }
        }
    }

    private static DialoguePool Pool(string name)
    {
        DialoguePool pool = AssetDatabase.LoadAssetAtPath<DialoguePool>(PoolRoot + name + ".asset");
        if (pool == null || !pool.HasLines)
        {
            throw new InvalidOperationException("Dialogue pool is missing or empty: " + name);
        }

        return pool;
    }

    private static void LoadFont()
    {
        fontAsset = TMP_Settings.defaultFontAsset;
        if (fontAsset == null)
        {
            fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        }

        if (fontAsset == null)
        {
            throw new InvalidOperationException("TMP Essential Resources did not provide a default font.");
        }
    }

    private static void CreateSettingsAndMaterials()
    {
        FloorSettings settings = AssetDatabase.LoadAssetAtPath<FloorSettings>(FloorSettingsPath);
        if (settings == null)
        {
            settings = ScriptableObject.CreateInstance<FloorSettings>();
            AssetDatabase.CreateAsset(settings, FloorSettingsPath);
        }

        SerializedObject settingsObject = new SerializedObject(settings);
        SetInt(settingsObject, "floorIndex", 0);
        SetInt(settingsObject, "totalFloors", 1);
        SetFloat(settingsObject, "darkness", 0f);
        SetCurve(
            settingsObject,
            "dialogueBoxScale",
            new AnimationCurve(new Keyframe(0f, 1.3f), new Keyframe(1f, 0.7f)));
        settingsObject.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(settings);

        groundMaterial = CreateMaterial(
            "Assets/_Project/Art/Materials/ParadisiusGround.mat",
            "Paradisius Ground",
            new Color(0.90f, 0.75f, 0.57f));
        stepMaterial = CreateMaterial(
            "Assets/_Project/Art/Materials/ParadisiusSteps.mat",
            "Paradisius Steps",
            new Color(0.97f, 0.84f, 0.67f));
        playerMaterial = CreateMaterial(
            "Assets/_Project/Art/Materials/Player.mat",
            "Player",
            new Color(0.47f, 0.52f, 0.78f));
        hazardMaterial = CreateMaterial(
            "Assets/_Project/Art/Materials/SpikeCoral.mat",
            "Spike Coral",
            new Color(0.77f, 0.25f, 0.27f));
        checkpointMaterial = CreateMaterial(
            "Assets/_Project/Art/Materials/CheckpointGold.mat",
            "Checkpoint Gold",
            new Color(1f, 0.78f, 0.32f));
        archMaterial = CreateMaterial(
            "Assets/_Project/Art/Materials/ExitArch.mat",
            "Exit Arch",
            new Color(1f, 0.88f, 0.55f));
        towerMortarMaterial = CreateMaterial(
            "Assets/_Project/Art/Materials/TowerMortar.mat",
            "Tower Mortar",
            new Color(0.012f, 0.012f, 0.015f));
        towerBrickMaterials = new[]
        {
            CreateMaterial(
                "Assets/_Project/Art/Materials/TowerBrickDark.mat",
                "Tower Brick Dark",
                new Color(0.023f, 0.023f, 0.025f)),
            CreateMaterial(
                "Assets/_Project/Art/Materials/TowerBrickMid.mat",
                "Tower Brick Mid",
                new Color(0.032f, 0.03f, 0.032f)),
            CreateMaterial(
                "Assets/_Project/Art/Materials/TowerBrickLight.mat",
                "Tower Brick Light",
                new Color(0.045f, 0.042f, 0.045f))
        };
        SetRoughness(towerMortarMaterial, 0.08f);
        for (int index = 0; index < towerBrickMaterials.Length; index++)
        {
            SetRoughness(towerBrickMaterials[index], 0.08f);
        }
        torchPostMaterial = CreateMaterial(
            "Assets/_Project/Art/Materials/TorchPost.mat",
            "Torch Post",
            new Color(0.16f, 0.075f, 0.035f));
        torchBowlMaterial = CreateMaterial(
            "Assets/_Project/Art/Materials/TorchBowl.mat",
            "Torch Bowl",
            new Color(0.74f, 0.36f, 0.1f));
        torchFlameMaterial = CreateMaterial(
            "Assets/_Project/Art/Materials/TorchFlame.mat",
            "Torch Flame",
            new Color(1f, 0.25f, 0.035f));
        SetEmission(torchFlameMaterial, new Color(1f, 0.24f, 0.025f), 2.5f);
    }

    private static void CreateMainScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject geometry = new GameObject("Level Geometry");
        GameObject triggers = new GameObject("Triggers");
        GameObject checkpoints = new GameObject("Checkpoints");
        GameObject sections = new GameObject("Obstacle Sections");
        GameObject torches = new GameObject("Torches");

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Capsule";
        player.transform.position = new Vector3(0.5f, 1f, 0f);
        player.GetComponent<MeshRenderer>().sharedMaterial = playerMaterial;
        Rigidbody body = player.AddComponent<Rigidbody>();
        body.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        player.AddComponent<KeyboardPlayerInput>();
        PlayerController25D playerController = player.AddComponent<PlayerController25D>();
        SerializedObject playerProperties = new SerializedObject(playerController);
        SetInt(playerProperties, "groundLayers", -1);
        playerProperties.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(player, PlayerPrefabPath);

        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.fieldOfView = 42f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 250f;
        CameraFollow cameraFollow = cameraObject.AddComponent<CameraFollow>();
        SetObject(cameraFollow, "target", player.transform);
        SetVector3(cameraFollow, "offset", new Vector3(4f, 3f, -18f));
        SetFloat(cameraFollow, "smoothTime", 0.18f);
        cameraObject.transform.position = new Vector3(4.5f, 4f, -18f);

        GameObject lightObject = new GameObject("Directional Light");
        lightObject.transform.rotation = Quaternion.Euler(38f, -32f, 0f);
        Light directionalLight = lightObject.AddComponent<Light>();
        directionalLight.type = LightType.Directional;
        directionalLight.color = new Color(1f, 0.91f, 0.78f);
        directionalLight.intensity = 0.65f;
        LightingController lightingController = lightObject.AddComponent<LightingController>();
        SetObject(lightingController, "targetLight", directionalLight);
        SetFloat(lightingController, "maximumIntensity", 0.65f);

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.055f, 0.055f, 0.065f);
        RenderSettings.ambientEquatorColor = new Color(0.09f, 0.075f, 0.06f);
        RenderSettings.ambientGroundColor = new Color(0.025f, 0.025f, 0.025f);
        RenderSettings.ambientIntensity = 0.65f;
        RenderSettings.fog = false;

        CreateFloor(geometry.transform, "p01_ground_start", 0f, 15f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p01_jump_landing_1", 17f, 30f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p01_jump_landing_2", 32f, 45f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p02_start_platform", 45f, 66f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p02_landing_platform", 68f, 82f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p02_finish_platform", 84f, 90f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p03_approach", 90f, 97f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p03_step_1", 97f, 103f, 1f, stepMaterial);
        CreateFloor(geometry.transform, "p03_step_2", 103f, 109f, 2f, stepMaterial);
        CreateFloor(geometry.transform, "p03_step_3", 109f, 117f, 3f, stepMaterial);
        CreateFloor(geometry.transform, "p03_step_down_2", 117f, 121f, 2f, stepMaterial);
        CreateFloor(geometry.transform, "p03_step_down_1", 121f, 125f, 1f, stepMaterial);
        CreateFloor(geometry.transform, "p03_finish_run", 125f, 127f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p03_checkpoint_platform", 129f, 135f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p04_start_platform", 135f, 148f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p04_middle_platform", 151f, 164f, 0f, stepMaterial);
        CreateFloor(geometry.transform, "p04_finish_platform", 167f, 173f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p04_checkpoint_platform", 175f, 180f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p05_start_platform", 180f, 190f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p05_dash_runway", 192f, 198f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p05_landing_platform", 206f, 225f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p06_spike_run", 225f, 264f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p06_checkpoint_platform", 266f, 270f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p07_start_platform", 270f, 279f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p07_landing_platform", 281f, 291f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p07_graduation_step", 291f, 295f, 0.55f, stepMaterial);
        CreateFloor(geometry.transform, "p07_finish_run", 295f, 309f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p07_checkpoint_platform", 311f, 315f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p08_start_platform", 315f, 339f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p08_middle_platform", 341f, 350f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p08_checkpoint_platform", 352f, 360f, 0f, groundMaterial);
        CreateFloor(geometry.transform, "p08_exit_platform", 360f, 410f, 0f, groundMaterial);
        CreateTowerWalls();
        CreateTorches(torches.transform);

        CheckpointManager checkpointManager = new GameObject("Checkpoint Manager")
            .AddComponent<CheckpointManager>();
        SetObject(checkpointManager, "player", playerController);
        SetObject(checkpointManager, "initialCheckpoint", player.transform);

        DoubtEngine doubtEngine = new GameObject("Doubt Engine").AddComponent<DoubtEngine>();
        SetObject(doubtEngine, "protectivePool", Pool("Protective"));
        SetObject(doubtEngine, "assertivePool", Pool("Assertive"));
        SetObject(doubtEngine, "angryManipulationPool", Pool("AngryManipulation"));
        SetObject(doubtEngine, "beggingPool", Pool("Begging"));
        SetObject(doubtEngine, "extremeMashingPool", Pool("ExtremeMashing"));
        SetObject(doubtEngine, "successPool", Pool("Success"));
        SetObject(doubtEngine, "deathScreenPool", Pool("DeathScreen"));

        GameFlowController gameFlow = new GameObject("Game Flow")
            .AddComponent<GameFlowController>();
        SetObject(gameFlow, "player", playerController);
        SetObject(gameFlow, "doubtEngine", doubtEngine);
        SetObject(gameFlow, "checkpointManager", checkpointManager);

        GameObject doubtCanvas = BuildDoubtCanvas();
        DoubtUIScaler dialogueScaler = doubtCanvas.GetComponentInChildren<DoubtUIScaler>();
        GameObject hudCanvas = BuildHudCanvas();
        DashPromptUI dashPrompt = hudCanvas.GetComponentInChildren<DashPromptUI>();
        ChoicePromptUI choicePrompt = hudCanvas.GetComponentInChildren<ChoicePromptUI>();
        GameObject introCanvas = BuildIntroCanvas();
        IntroSequenceUI introSequence = introCanvas.GetComponentInChildren<IntroSequenceUI>();
        BuildDeathCanvas(gameFlow);
        BuildEventSystem();

        ParadisiusLevelController levelController = new GameObject("Paradisius Level")
            .AddComponent<ParadisiusLevelController>();
        SetObject(levelController, "doubtEngine", doubtEngine);
        SetObject(levelController, "player", playerController);
        SetObject(levelController, "gameFlow", gameFlow);
        SetObject(levelController, "introSequence", introSequence);
        SetObject(
            levelController,
            "floorSettings",
            AssetDatabase.LoadAssetAtPath<FloorSettings>(FloorSettingsPath));
        SetObject(levelController, "introPool", Pool("Intro"));
        SetObject(levelController, "praisePool", Pool("Praise"));
        SetObject(levelController, "dialogueScaler", dialogueScaler);
        SetObject(levelController, "lightingController", lightingController);
        new GameObject("Doubt Debug Overlay").AddComponent<DoubtDebugOverlay>();

        ObstacleSection p01 = CreateSection(
            sections.transform, "p01_walk", 0f, 45f, false, doubtEngine, gameFlow);
        ObstacleSection p02 = CreateSection(
            sections.transform, "p02_small_gap", 45f, 90f, false, doubtEngine, gameFlow);
        ObstacleSection p03 = CreateSection(
            sections.transform, "p03_steps", 90f, 135f, false, doubtEngine, gameFlow);
        ObstacleSection p04 = CreateSection(
            sections.transform, "p04_double_gap", 135f, 180f, false, doubtEngine, gameFlow);
        ObstacleSection p05 = CreateSection(
            sections.transform, "p05_dash_gap", 180f, 225f, true, doubtEngine, gameFlow);
        ObstacleSection p06 = CreateSection(
            sections.transform, "p06_spikes", 225f, 270f, false, doubtEngine, gameFlow);
        ObstacleSection p07 = CreateSection(
            sections.transform, "p07_finale", 270f, 315f, false, doubtEngine, gameFlow);
        ObstacleSection p08 = CreateSection(
            sections.transform, "p08_exit_gate", 315f, 360f, false, doubtEngine, gameFlow);

        GameObject killZoneTemplate = CreateKillZone(
            "KillZone_p02",
            triggers.transform,
            new Vector3(67f, -2.2f, 0f),
            new Vector3(2.8f, 1f, 6f));
        PrefabUtility.SaveAsPrefabAsset(killZoneTemplate, KillZonePrefabPath);
        CreateKillZoneInstance(
            "KillZone_p01_first",
            triggers.transform,
            new Vector3(16f, -2.2f, 0f),
            new Vector3(2.8f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p01_second",
            triggers.transform,
            new Vector3(31f, -2.2f, 0f),
            new Vector3(2.8f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p02_second",
            triggers.transform,
            new Vector3(83f, -2.2f, 0f),
            new Vector3(2.8f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p03_finish",
            triggers.transform,
            new Vector3(128f, -2.2f, 0f),
            new Vector3(2.8f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p04_first",
            triggers.transform,
            new Vector3(149.5f, -2.2f, 0f),
            new Vector3(3.8f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p04_second",
            triggers.transform,
            new Vector3(165.5f, -2.2f, 0f),
            new Vector3(3.8f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p04_third",
            triggers.transform,
            new Vector3(174f, -2.2f, 0f),
            new Vector3(2.8f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p05_approach",
            triggers.transform,
            new Vector3(191f, -2.2f, 0f),
            new Vector3(2.8f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p05",
            triggers.transform,
            new Vector3(202f, -2.2f, 0f),
            new Vector3(9f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p06_finish",
            triggers.transform,
            new Vector3(265f, -2.2f, 0f),
            new Vector3(2.8f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p07",
            triggers.transform,
            new Vector3(280f, -2.2f, 0f),
            new Vector3(2.5f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p07_finish",
            triggers.transform,
            new Vector3(310f, -2.2f, 0f),
            new Vector3(2.8f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p08_first",
            triggers.transform,
            new Vector3(340f, -2.2f, 0f),
            new Vector3(2.8f, 1f, 6f));
        CreateKillZoneInstance(
            "KillZone_p08_second",
            triggers.transform,
            new Vector3(351f, -2.2f, 0f),
            new Vector3(2.8f, 1f, 6f));

        GameObject spikeTemplate = CreateSpike("Spike_p06_A", geometry.transform, 237f);
        PrefabUtility.SaveAsPrefabAsset(spikeTemplate, SpikePrefabPath);
        CreateSpikeInstance("Spike_p06_B", geometry.transform, 249f);
        CreateSpikeInstance("Spike_p06_C", geometry.transform, 257f);
        CreateSpikeInstance("Spike_p07_A", geometry.transform, 299f);
        CreateSpikeInstance("Spike_p07_B", geometry.transform, 303f);

        GameObject checkpointTemplate = CreateCheckpoint(
            "Checkpoint_p01",
            checkpoints.transform,
            new Vector3(45.2f, 1f, 0f),
            checkpointManager);
        PrefabUtility.SaveAsPrefabAsset(checkpointTemplate, CheckpointPrefabPath);
        SetObject(checkpointTemplate.GetComponent<Checkpoint>(), "checkpointManager", checkpointManager);
        CreateCheckpointInstance(
            "Checkpoint_p02", checkpoints.transform, new Vector3(90.2f, 1f, 0f), checkpointManager);
        CreateCheckpointInstance(
            "Checkpoint_p03", checkpoints.transform, new Vector3(135.2f, 1f, 0f), checkpointManager);
        CreateCheckpointInstance(
            "Checkpoint_p04", checkpoints.transform, new Vector3(180.2f, 1f, 0f), checkpointManager);
        CreateCheckpointInstance(
            "Checkpoint_p05", checkpoints.transform, new Vector3(225.2f, 1f, 0f), checkpointManager);
        CreateCheckpointInstance(
            "Checkpoint_p06", checkpoints.transform, new Vector3(270.2f, 1f, 0f), checkpointManager);
        CreateCheckpointInstance(
            "Checkpoint_p07", checkpoints.transform, new Vector3(315.2f, 1f, 0f), checkpointManager);
        CreateCheckpointInstance(
            "Checkpoint_p08", checkpoints.transform, new Vector3(360.2f, 1f, 0f), checkpointManager);

        GameObject dashHint = new GameObject("Dash Hint Trigger");
        dashHint.transform.SetParent(triggers.transform, false);
        dashHint.transform.position = new Vector3(194f, 1.5f, 0f);
        BoxCollider dashHintCollider = dashHint.AddComponent<BoxCollider>();
        dashHintCollider.isTrigger = true;
        dashHintCollider.size = new Vector3(1.2f, 8f, 6f);
        DashHintTrigger dashHintTrigger = dashHint.AddComponent<DashHintTrigger>();
        SetObject(dashHintTrigger, "player", playerController);
        SetObject(dashHintTrigger, "dashPrompt", dashPrompt);

        GameObject exitGate = CreateExitGate(new Vector3(405f, 0f, 0f));
        PrefabUtility.SaveAsPrefabAsset(exitGate, ExitGatePrefabPath);
        SetObject(exitGate.GetComponent<ExitGate>(), "doubtEngine", doubtEngine);
        SetObject(exitGate.GetComponent<ExitGate>(), "gameFlow", gameFlow);
        SetObject(exitGate.GetComponent<ExitGate>(), "sequenceUI", introSequence);
        SetObject(exitGate.GetComponent<ExitGate>(), "choicePrompt", choicePrompt);
        SetObject(exitGate.GetComponent<ExitGate>(), "exitQuestionPool", Pool("ExitQuestion"));
        SetObject(exitGate.GetComponent<ExitGate>(), "exitStayPool", Pool("ExitStay"));
        SetObject(exitGate.GetComponent<ExitGate>(), "exitClimbPool", Pool("ExitClimb"));
        SetString(exitGate.GetComponent<ExitGate>(), "paradisiusSceneName", "Paradisius");
        SetString(exitGate.GetComponent<ExitGate>(), "floorOneSceneName", "Floor1");

        EditorSceneManager.SaveScene(scene, MainScenePath);
    }

    private static GameObject BuildDoubtCanvas()
    {
        GameObject canvasObject = CreateCanvas("DoubtCanvas", 0);
        GameObject panel = CreatePanel(
            "Doubt Dialogue Box",
            canvasObject.transform,
            new Vector2(0f, -28f),
            new Vector2(900f, 180f),
            new Color(0.14f, 0.18f, 0.29f, 0.28f),
            true);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        TMP_Text text = CreateText(
            "Dialogue Text",
            panel.transform,
            " ",
            32f,
            new Color(1f, 0.95f, 0.86f, 1f),
            TextAlignmentOptions.Center);
        Stretch(text.rectTransform, 30f, 22f, 30f, 22f);
        DoubtDialogueUI dialogueUI = panel.AddComponent<DoubtDialogueUI>();
        SetObject(dialogueUI, "dialogueText", text);
        SetObject(dialogueUI, "dialogueGroup", panel.GetComponent<CanvasGroup>());
        SetFloat(dialogueUI, "wordsPerMinute", 168f);
        SetFloat(dialogueUI, "visibleSeconds", 6f);
        SetFloat(dialogueUI, "fadeSeconds", 0.9f);
        DoubtUIScaler scaler = panel.AddComponent<DoubtUIScaler>();
        SetObject(scaler, "dialogueBox", panelRect);
        PrefabUtility.SaveAsPrefabAsset(canvasObject, DoubtCanvasPrefabPath);
        return canvasObject;
    }

    private static GameObject BuildHudCanvas()
    {
        GameObject canvasObject = CreateCanvas("HUDCanvas", 1);
        GameObject prompt = CreatePanel(
            "Dash Prompt",
            canvasObject.transform,
            new Vector2(0f, 80f),
            new Vector2(360f, 64f),
            new Color(0.14f, 0.18f, 0.29f, 0.78f),
            false);
        RectTransform promptRect = prompt.GetComponent<RectTransform>();
        promptRect.anchorMin = new Vector2(0.5f, 0f);
        promptRect.anchorMax = new Vector2(0.5f, 0f);
        promptRect.pivot = new Vector2(0.5f, 0f);
        TMP_Text promptText = CreateText(
            "Prompt Text",
            prompt.transform,
            "Shift to dash",
            28f,
            Color.white,
            TextAlignmentOptions.Center);
        Stretch(promptText.rectTransform, 12f, 8f, 12f, 8f);
        DashPromptUI dashPrompt = prompt.AddComponent<DashPromptUI>();
        SetObject(dashPrompt, "promptRoot", prompt);
        SetObject(dashPrompt, "promptText", promptText);

        GameObject choicePanel = CreatePanel(
            "Exit Choice",
            canvasObject.transform,
            Vector2.zero,
            new Vector2(700f, 290f),
            new Color(0.14f, 0.18f, 0.29f, 0.94f),
            true);
        TMP_Text title = CreateText(
            "Choice Title",
            choicePanel.transform,
            " ",
            28f,
            new Color(1f, 0.95f, 0.86f, 1f),
            TextAlignmentOptions.Center);
        title.rectTransform.anchorMin = new Vector2(0.08f, 0.62f);
        title.rectTransform.anchorMax = new Vector2(0.92f, 0.92f);
        title.rectTransform.offsetMin = Vector2.zero;
        title.rectTransform.offsetMax = Vector2.zero;

        Button stayButton;
        TMP_Text stayLabel;
        CreateButton(
            choicePanel.transform,
            "Stay Button",
            new Vector2(-150f, -50f),
            "Stay",
            out stayButton,
            out stayLabel);
        Button climbButton;
        TMP_Text climbLabel;
        CreateButton(
            choicePanel.transform,
            "Climb Button",
            new Vector2(150f, -50f),
            "Climb",
            out climbButton,
            out climbLabel);
        ChoicePromptUI choiceUI = choicePanel.AddComponent<ChoicePromptUI>();
        SetObject(choiceUI, "choiceGroup", choicePanel.GetComponent<CanvasGroup>());
        SetObject(choiceUI, "stayButton", stayButton);
        SetObject(choiceUI, "climbButton", climbButton);
        SetObject(choiceUI, "stayLabel", stayLabel);
        SetObject(choiceUI, "climbLabel", climbLabel);
        return canvasObject;
    }

    private static GameObject BuildIntroCanvas()
    {
        GameObject canvasObject = CreateCanvas("IntroCanvas", 30);
        GameObject panel = CreatePanel(
            "Intro Sequence",
            canvasObject.transform,
            Vector2.zero,
            Vector2.zero,
            Color.black,
            true);
        Stretch(panel.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        Image dimmer = panel.GetComponent<Image>();
        dimmer.color = new Color(0.04f, 0.05f, 0.09f, 0.65f);
        TMP_Text text = CreateText(
            "Sequence Text",
            panel.transform,
            " ",
            34f,
            new Color(1f, 0.96f, 0.88f, 1f),
            TextAlignmentOptions.Center);
        Stretch(text.rectTransform, 180f, 120f, 180f, 120f);
        IntroSequenceUI sequenceUI = panel.AddComponent<IntroSequenceUI>();
        SetObject(sequenceUI, "sequenceGroup", panel.GetComponent<CanvasGroup>());
        SetObject(sequenceUI, "sequenceText", text);
        SetObject(sequenceUI, "dimmer", dimmer);
        SetFloat(sequenceUI, "dimmerAlpha", 0.65f);
        SetFloat(sequenceUI, "minimumLineDisplaySeconds", 1.7f);
        SetFloat(sequenceUI, "lineGapSeconds", 0.8f);
        return canvasObject;
    }

    private static GameObject BuildDeathCanvas(GameFlowController gameFlow)
    {
        GameObject canvasObject = CreateCanvas("DeathScreenCanvas", 20);
        GameObject panel = CreatePanel(
            "Death Screen",
            canvasObject.transform,
            Vector2.zero,
            Vector2.zero,
            new Color(0.12f, 0.16f, 0.24f, 0.82f),
            true);
        Stretch(panel.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        TMP_Text message = CreateText(
            "Kind Message",
            panel.transform,
            " ",
            38f,
            new Color(1f, 0.96f, 0.88f, 1f),
            TextAlignmentOptions.Center);
        message.rectTransform.anchorMin = new Vector2(0.12f, 0.46f);
        message.rectTransform.anchorMax = new Vector2(0.88f, 0.7f);
        message.rectTransform.offsetMin = Vector2.zero;
        message.rectTransform.offsetMax = Vector2.zero;
        TMP_Text retry = CreateText(
            "Retry Prompt",
            panel.transform,
            "Press R",
            28f,
            new Color(0.91f, 0.9f, 0.86f, 1f),
            TextAlignmentOptions.Center);
        retry.rectTransform.anchorMin = new Vector2(0.2f, 0.26f);
        retry.rectTransform.anchorMax = new Vector2(0.8f, 0.4f);
        retry.rectTransform.offsetMin = Vector2.zero;
        retry.rectTransform.offsetMax = Vector2.zero;
        DeathScreenUI deathUI = panel.AddComponent<DeathScreenUI>();
        SetObject(deathUI, "screenGroup", panel.GetComponent<CanvasGroup>());
        SetObject(deathUI, "messageText", message);
        SetObject(deathUI, "retryText", retry);
        PrefabUtility.SaveAsPrefabAsset(canvasObject, DeathCanvasPrefabPath);
        SetObject(deathUI, "gameFlow", gameFlow);
        return canvasObject;
    }

    private static void BuildEventSystem()
    {
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private static GameObject CreateCanvas(string name, int sortingOrder)
    {
        GameObject canvasObject = new GameObject(name, typeof(RectTransform), typeof(Canvas));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();
        return canvasObject;
    }

    private static GameObject CreatePanel(
        string name,
        Transform parent,
        Vector2 anchoredPosition,
        Vector2 size,
        Color color,
        bool addCanvasGroup)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        Image image = panel.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = addCanvasGroup;
        if (addCanvasGroup)
        {
            CanvasGroup group = panel.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }

        return panel;
    }

    private static TMP_Text CreateText(
        string name,
        Transform parent,
        string value,
        float size,
        Color color,
        TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = fontAsset;
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.raycastTarget = false;
        return text;
    }

    private static void CreateButton(
        Transform parent,
        string name,
        Vector2 anchoredPosition,
        string label,
        out Button button,
        out TMP_Text text)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(230f, 78f);
        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.64f, 0.48f, 0.32f, 1f);
        button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        text = CreateText(
            "Label",
            buttonObject.transform,
            label,
            30f,
            Color.white,
            TextAlignmentOptions.Center);
        Stretch(text.rectTransform, 8f, 8f, 8f, 8f);
    }

    private static void Stretch(RectTransform rect, float left, float bottom, float right, float top)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    private static ObstacleSection CreateSection(
        Transform parent,
        string obstacleId,
        float startX,
        float endX,
        bool unlockDash,
        DoubtEngine doubtEngine,
        GameFlowController gameFlow)
    {
        GameObject sectionRoot = new GameObject(obstacleId);
        sectionRoot.transform.SetParent(parent, false);
        ObstacleSection section = sectionRoot.AddComponent<ObstacleSection>();

        BoxCollider startCollider;
        ObstacleSectionTrigger startTrigger = CreateSectionTrigger(
            sectionRoot.transform,
            obstacleId + "_Start",
            new Vector3(startX + 0.8f, 1.5f, 0f),
            false,
            section,
            out startCollider);
        BoxCollider endCollider;
        ObstacleSectionTrigger endTrigger = CreateSectionTrigger(
            sectionRoot.transform,
            obstacleId + "_End",
            new Vector3(endX - 0.3f, 1.5f, 0f),
            true,
            section,
            out endCollider);
        startCollider.size = new Vector3(0.2f, 8f, 6f);
        endCollider.size = new Vector3(0.2f, 8f, 6f);

        SetString(section, "obstacleId", obstacleId);
        SetObject(section, "startTrigger", startCollider);
        SetObject(section, "endTrigger", endCollider);
        SetObject(section, "doubtEngine", doubtEngine);
        SetObject(section, "gameFlow", gameFlow);
        SetBool(section, "unlockDashOnEnter", unlockDash);
        return section;
    }

    private static ObstacleSectionTrigger CreateSectionTrigger(
        Transform parent,
        string name,
        Vector3 position,
        bool isExit,
        ObstacleSection section,
        out BoxCollider collider)
    {
        GameObject triggerObject = new GameObject(name);
        triggerObject.transform.SetParent(parent, true);
        triggerObject.transform.position = position;
        collider = triggerObject.AddComponent<BoxCollider>();
        collider.isTrigger = true;
        ObstacleSectionTrigger trigger = triggerObject.AddComponent<ObstacleSectionTrigger>();
        SetObject(trigger, "section", section);
        SetBool(trigger, "isExit", isExit);
        return trigger;
    }

    private static GameObject CreateKillZone(
        string name,
        Transform parent,
        Vector3 position,
        Vector3 size)
    {
        GameObject killZone = new GameObject(name);
        killZone.transform.SetParent(parent, false);
        killZone.transform.position = position;
        BoxCollider collider = killZone.AddComponent<BoxCollider>();
        collider.isTrigger = true;
        collider.size = size;
        killZone.AddComponent<KillZone>();
        return killZone;
    }

    private static void CreateKillZoneInstance(
        string name,
        Transform parent,
        Vector3 position,
        Vector3 size)
    {
        GameObject instance = InstantiatePrefab(KillZonePrefabPath, name, parent, position);
        BoxCollider collider = instance.GetComponent<BoxCollider>();
        collider.isTrigger = true;
        collider.size = size;
    }

    private static GameObject CreateSpike(string name, Transform parent, float x)
    {
        GameObject spike = new GameObject(name);
        spike.transform.SetParent(parent, false);
        spike.transform.position = new Vector3(x, 0.34f, 0f);
        BoxCollider trigger = spike.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(0.92f, 0.72f, 2.4f);
        spike.AddComponent<SpikeHazard>();

        for (int index = -1; index <= 1; index++)
        {
            GameObject tooth = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tooth.name = "Spike Tooth " + (index + 2);
            tooth.transform.SetParent(spike.transform, false);
            tooth.transform.localPosition = new Vector3(index * 0.28f, 0f, 0f);
            tooth.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            tooth.transform.localScale = new Vector3(0.38f, 0.72f, 0.55f);
            tooth.GetComponent<MeshRenderer>().sharedMaterial = hazardMaterial;
            UnityEngine.Object.DestroyImmediate(tooth.GetComponent<Collider>());
        }

        return spike;
    }

    private static void CreateSpikeInstance(string name, Transform parent, float x)
    {
        InstantiatePrefab(
            SpikePrefabPath,
            name,
            parent,
            new Vector3(x, 0.34f, 0f));
    }

    private static GameObject CreateCheckpoint(
        string name,
        Transform parent,
        Vector3 position,
        CheckpointManager manager)
    {
        GameObject checkpoint = new GameObject(name);
        checkpoint.transform.SetParent(parent, false);
        checkpoint.transform.position = position;
        BoxCollider trigger = checkpoint.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(0.8f, 2.4f, 3f);
        Checkpoint checkpointComponent = checkpoint.AddComponent<Checkpoint>();
        SetObject(checkpointComponent, "checkpointManager", manager);

        GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beacon.name = "Checkpoint Beacon";
        beacon.transform.SetParent(checkpoint.transform, false);
        beacon.transform.localPosition = new Vector3(0f, 0.75f, 0f);
        beacon.transform.localScale = new Vector3(0.24f, 0.75f, 0.24f);
        beacon.GetComponent<MeshRenderer>().sharedMaterial = checkpointMaterial;
        UnityEngine.Object.DestroyImmediate(beacon.GetComponent<Collider>());
        return checkpoint;
    }

    private static void CreateCheckpointInstance(
        string name,
        Transform parent,
        Vector3 position,
        CheckpointManager manager)
    {
        GameObject instance = InstantiatePrefab(CheckpointPrefabPath, name, parent, position);
        SetObject(instance.GetComponent<Checkpoint>(), "checkpointManager", manager);
    }

    private static GameObject CreateExitGate(Vector3 position)
    {
        GameObject gate = new GameObject("ExitGate");
        gate.transform.position = position;
        BoxCollider trigger = gate.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = new Vector3(0f, 1.75f, 0f);
        trigger.size = new Vector3(1.6f, 3.5f, 5f);
        gate.AddComponent<ExitGate>();
        CreateGateBeam(gate.transform, "Left Pillar", new Vector3(-0.9f, 1.5f, 0f), new Vector3(0.35f, 3f, 0.5f));
        CreateGateBeam(gate.transform, "Right Pillar", new Vector3(0.9f, 1.5f, 0f), new Vector3(0.35f, 3f, 0.5f));
        CreateGateBeam(gate.transform, "Open Header", new Vector3(0f, 3.1f, 0f), new Vector3(2.1f, 0.35f, 0.5f));
        return gate;
    }

    private static void CreateGateBeam(
        Transform parent,
        string name,
        Vector3 localPosition,
        Vector3 localScale)
    {
        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
        beam.name = name;
        beam.transform.SetParent(parent, false);
        beam.transform.localPosition = localPosition;
        beam.transform.localScale = localScale;
        beam.GetComponent<MeshRenderer>().sharedMaterial = archMaterial;
        UnityEngine.Object.DestroyImmediate(beam.GetComponent<Collider>());
    }

    private static void CreateFloor(
        Transform parent,
        string name,
        float startX,
        float endX,
        float topY,
        Material material)
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = name;
        floor.transform.SetParent(parent, false);
        floor.transform.position = new Vector3((startX + endX) * 0.5f, topY - 0.5f, 0f);
        floor.transform.localScale = new Vector3(endX - startX, 1f, 6f);
        floor.GetComponent<MeshRenderer>().sharedMaterial = material;
        CreatePlatformBrickwork(parent, name, startX, endX, topY);
    }

    private static void CreatePlatformBrickwork(
        Transform parent,
        string platformName,
        float startX,
        float endX,
        float topY)
    {
        GameObject mortarBacking = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mortarBacking.name = platformName + " Brick Backing";
        mortarBacking.transform.SetParent(parent, false);
        mortarBacking.transform.position = new Vector3(
            (startX + endX) * 0.5f,
            topY - 0.5f,
            -3.03f);
        mortarBacking.transform.localScale = new Vector3(endX - startX, 0.9f, 0.08f);
        mortarBacking.GetComponent<MeshRenderer>().sharedMaterial = towerMortarMaterial;
        UnityEngine.Object.DestroyImmediate(mortarBacking.GetComponent<Collider>());

        const float brickWidth = 2.46f;
        const float brickHeight = 0.68f;
        const float brickDepth = 0.18f;
        const float horizontalStep = 2.62f;
        int brickIndex = 0;

        for (float brickX = startX; brickX < endX - 0.3f; brickX += horizontalStep)
        {
            float width = Mathf.Min(brickWidth, endX - brickX - 0.1f);
            if (width < 0.3f)
            {
                continue;
            }

            GameObject brick = GameObject.CreatePrimitive(PrimitiveType.Cube);
            brick.name = platformName + " Face Brick " + (brickIndex + 1);
            brick.transform.SetParent(parent, false);
            brick.transform.position = new Vector3(
                brickX + width * 0.5f,
                topY - 0.5f,
                -3.15f);
            brick.transform.localScale = new Vector3(width, brickHeight, brickDepth);
            brick.GetComponent<MeshRenderer>().sharedMaterial =
                towerBrickMaterials[brickIndex % towerBrickMaterials.Length];
            UnityEngine.Object.DestroyImmediate(brick.GetComponent<Collider>());
            brickIndex++;
        }
    }

    private static void CreateTorches(Transform parent)
    {
        Vector3[] positions =
        {
            new Vector3(5f, 0f, 2.2f),
            new Vector3(30f, 0f, -2.2f),
            new Vector3(48f, 0f, 2.2f),
            new Vector3(72f, 0f, -2.2f),
            new Vector3(84f, 0f, 2.2f),
            new Vector3(106f, 2f, -2.2f),
            new Vector3(114f, 3f, 2.2f),
            new Vector3(123f, 1f, -2.2f),
            new Vector3(142f, 0f, 2.2f),
            new Vector3(156f, 0f, -2.2f),
            new Vector3(184f, 0f, 2.2f),
            new Vector3(211f, 0f, -2.2f),
            new Vector3(235f, 0f, 2.2f),
            new Vector3(242f, 0f, -2.2f),
            new Vector3(276f, 0f, 2.2f),
            new Vector3(284f, 0f, -2.2f),
            new Vector3(315f, 0f, 2.2f),
            new Vector3(340f, 0f, -2.2f),
            new Vector3(398f, 0f, 2.2f)
        };

        GameObject firstTorch = CreateTorch("Torch_01", parent, positions[0]);
        PrefabUtility.SaveAsPrefabAsset(firstTorch, TorchPrefabPath);

        for (int index = 1; index < positions.Length; index++)
        {
            InstantiatePrefab(
                TorchPrefabPath,
                "Torch_" + (index + 1).ToString("00"),
                parent,
                positions[index]);
        }
    }

    private static void CreateTowerWalls()
    {
        GameObject wall = new GameObject("Tower Brick Walls");
        GameObject backing = GameObject.CreatePrimitive(PrimitiveType.Cube);
        backing.name = "Dark Mortar Backing";
        backing.transform.SetParent(wall.transform, false);
        backing.transform.position = new Vector3(192f, 8f, 4.42f);
        backing.transform.localScale = new Vector3(460f, 21f, 0.5f);
        backing.GetComponent<MeshRenderer>().sharedMaterial = towerMortarMaterial;
        UnityEngine.Object.DestroyImmediate(backing.GetComponent<Collider>());

        GameObject brickSample = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Mesh brickMesh = brickSample.GetComponent<MeshFilter>().sharedMesh;
        UnityEngine.Object.DestroyImmediate(brickSample);

        List<CombineInstance>[] brickGroups =
        {
            new List<CombineInstance>(),
            new List<CombineInstance>(),
            new List<CombineInstance>()
        };

        const float leftEdge = -35f;
        const float rightEdge = 420f;
        const float brickWidth = 2.46f;
        const float brickHeight = 0.68f;
        const float horizontalGap = 0.16f;
        const float verticalStep = 0.78f;
        const float firstRowY = -2.5f;
        const float brickDepth = 0.22f;
        const float brickFrontZ = 4.08f;
        int row = 0;

        for (float brickBottom = firstRowY; brickBottom < 18.5f; brickBottom += verticalStep, row++)
        {
            float rowOffset = row % 2 == 0 ? 0f : (brickWidth + horizontalGap) * 0.5f;
            int column = 0;
            float brickX = leftEdge - rowOffset;
            while (brickX < rightEdge)
            {
                int materialIndex = (row + column * 2) % brickGroups.Length;
                float width = brickWidth + ((row * 3 + column * 7) % 5 - 2) * 0.055f;
                float height = brickHeight + ((row + column) % 3 - 1) * 0.025f;
                CombineInstance combine = new CombineInstance();
                combine.mesh = brickMesh;
                combine.transform = Matrix4x4.TRS(
                    new Vector3(brickX + width * 0.5f, brickBottom + height * 0.5f, brickFrontZ),
                    Quaternion.identity,
                    new Vector3(width, height, brickDepth));
                brickGroups[materialIndex].Add(combine);
                brickX += width + horizontalGap;
                column++;
            }
        }

        for (int index = 0; index < brickGroups.Length; index++)
        {
            string path = TowerBrickMeshRoot + index + ".asset";
            Mesh previousMesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (previousMesh != null)
            {
                AssetDatabase.DeleteAsset(path);
            }

            Mesh mesh = new Mesh();
            mesh.name = "Tower Brick Mesh " + index;
            mesh.CombineMeshes(brickGroups[index].ToArray(), true, true);
            AssetDatabase.CreateAsset(mesh, path);

            GameObject brickLayer = new GameObject("Brick Tone " + (index + 1));
            brickLayer.transform.SetParent(wall.transform, false);
            brickLayer.AddComponent<MeshFilter>().sharedMesh = mesh;
            brickLayer.AddComponent<MeshRenderer>().sharedMaterial = towerBrickMaterials[index];
        }
    }

    private static GameObject CreateTorch(string name, Transform parent, Vector3 position)
    {
        GameObject torch = new GameObject(name);
        torch.transform.SetParent(parent, false);
        torch.transform.position = position;

        GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post.name = "Wooden Post";
        post.transform.SetParent(torch.transform, false);
        post.transform.localPosition = new Vector3(0f, 0.58f, 0f);
        post.transform.localScale = new Vector3(0.12f, 0.58f, 0.12f);
        post.GetComponent<MeshRenderer>().sharedMaterial = torchPostMaterial;
        UnityEngine.Object.DestroyImmediate(post.GetComponent<Collider>());

        GameObject bowl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bowl.name = "Brazier";
        bowl.transform.SetParent(torch.transform, false);
        bowl.transform.localPosition = new Vector3(0f, 1.22f, 0f);
        bowl.transform.localScale = new Vector3(0.24f, 0.09f, 0.24f);
        bowl.GetComponent<MeshRenderer>().sharedMaterial = torchBowlMaterial;
        UnityEngine.Object.DestroyImmediate(bowl.GetComponent<Collider>());

        GameObject flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flame.name = "Flame";
        flame.transform.SetParent(torch.transform, false);
        flame.transform.localPosition = new Vector3(0f, 1.48f, 0f);
        flame.transform.localScale = new Vector3(0.18f, 0.32f, 0.18f);
        flame.GetComponent<MeshRenderer>().sharedMaterial = torchFlameMaterial;
        UnityEngine.Object.DestroyImmediate(flame.GetComponent<Collider>());

        GameObject lightObject = new GameObject("Warm Light", typeof(Light));
        lightObject.transform.SetParent(torch.transform, false);
        lightObject.transform.localPosition = new Vector3(0f, 1.48f, 0f);
        Light torchLight = lightObject.GetComponent<Light>();
        torchLight.type = LightType.Point;
        torchLight.color = new Color(1f, 0.43f, 0.16f);
        torchLight.intensity = 2f;
        torchLight.range = 7f;
        torchLight.shadows = LightShadows.None;
        return torch;
    }

    private static void SetEmission(Material material, Color color, float intensity)
    {
        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * intensity);
            EditorUtility.SetDirty(material);
        }
    }

    private static void SetRoughness(Material material, float smoothness)
    {
        string propertyName = material.HasProperty("_Smoothness") ? "_Smoothness" : "_Glossiness";
        if (material.HasProperty(propertyName))
        {
            material.SetFloat(propertyName, smoothness);
            EditorUtility.SetDirty(material);
        }
    }

    private static GameObject InstantiatePrefab(
        string path,
        string name,
        Transform parent,
        Vector3 position)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
        {
            throw new InvalidOperationException("Prefab is missing: " + path);
        }

        GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        if (instance == null)
        {
            throw new InvalidOperationException("Could not instantiate prefab: " + path);
        }

        instance.name = name;
        instance.transform.SetParent(parent, true);
        instance.transform.position = position;
        return instance;
    }

    private static void CreateFloorOneScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor1 Stub Floor";
        floor.transform.position = new Vector3(0f, -0.5f, 0f);
        floor.transform.localScale = new Vector3(50f, 1f, 6f);
        floor.GetComponent<MeshRenderer>().sharedMaterial = stepMaterial;

        GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        GameObject player = PrefabUtility.InstantiatePrefab(playerPrefab) as GameObject;
        if (player == null)
        {
            throw new InvalidOperationException("Could not instantiate the Player prefab for Floor1.");
        }

        player.transform.position = new Vector3(0f, 1f, 0f);
        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.fieldOfView = 42f;
        CameraFollow cameraFollow = cameraObject.AddComponent<CameraFollow>();
        SetObject(cameraFollow, "target", player.transform);
        SetVector3(cameraFollow, "offset", new Vector3(4f, 3f, -18f));
        cameraObject.transform.position = new Vector3(4f, 4f, -18f);

        GameObject lightObject = new GameObject("Directional Light");
        lightObject.transform.rotation = Quaternion.Euler(38f, -32f, 0f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 0.75f;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.58f, 0.63f, 0.72f);
        RenderSettings.ambientEquatorColor = new Color(0.54f, 0.52f, 0.5f);
        RenderSettings.ambientGroundColor = new Color(0.29f, 0.28f, 0.3f);
        RenderSettings.fog = false;
        EditorSceneManager.SaveScene(scene, FloorOneScenePath);
    }

    private static void AddScenesToBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes =
            new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        AddBuildScene(scenes, MainScenePath);
        AddBuildScene(scenes, FloorOneScenePath);
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static void AddBuildScene(List<EditorBuildSettingsScene> scenes, string path)
    {
        for (int index = 0; index < scenes.Count; index++)
        {
            if (scenes[index].path == path)
            {
                scenes[index] = new EditorBuildSettingsScene(path, true);
                return;
            }
        }

        scenes.Add(new EditorBuildSettingsScene(path, true));
    }

    private static Material CreateMaterial(string path, string name, Color color)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            if (shader == null)
            {
                throw new InvalidOperationException("Could not find a supported material shader.");
            }

            material = new Material(shader);
            material.name = name;
            AssetDatabase.CreateAsset(material, path);
        }

        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", color);
        }

        EditorUtility.SetDirty(material);
        return material;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
        {
            return;
        }

        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        string name = System.IO.Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent))
        {
            EnsureFolder(parent);
        }

        AssetDatabase.CreateFolder(parent, name);
    }

    private static void SetObject(UnityEngine.Object target, string propertyName, UnityEngine.Object value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new InvalidOperationException(
                target.GetType().Name + " has no serialized field named " + propertyName);
        }

        property.objectReferenceValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetString(UnityEngine.Object target, string propertyName, string value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SetString(serializedObject, propertyName, value);
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetString(SerializedObject serializedObject, string propertyName, string value)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new InvalidOperationException("No serialized field named " + propertyName);
        }

        property.stringValue = value;
    }

    private static void SetBool(UnityEngine.Object target, string propertyName, bool value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new InvalidOperationException("No serialized field named " + propertyName);
        }

        property.boolValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetInt(SerializedObject serializedObject, string propertyName, int value)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new InvalidOperationException("No serialized field named " + propertyName);
        }

        property.intValue = value;
    }

    private static void SetFloat(UnityEngine.Object target, string propertyName, float value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new InvalidOperationException("No serialized field named " + propertyName);
        }

        property.floatValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetFloat(SerializedObject serializedObject, string propertyName, float value)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new InvalidOperationException("No serialized field named " + propertyName);
        }

        property.floatValue = value;
    }

    private static void SetVector3(UnityEngine.Object target, string propertyName, Vector3 value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new InvalidOperationException("No serialized field named " + propertyName);
        }

        property.vector3Value = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetCurve(
        SerializedObject serializedObject,
        string propertyName,
        AnimationCurve curve)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new InvalidOperationException("No serialized field named " + propertyName);
        }

        property.animationCurveValue = curve;
    }
}
