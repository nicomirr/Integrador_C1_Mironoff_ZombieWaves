using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class SpriteAnimationGenerator : AssetPostprocessor
{
    private const string SPRITES_FOLDER = "Assets/Art/Sprites/Characters/";
    private const string ANIMATIONS_FOLDER = "Assets/Art/Animations/";

    private const int FRAMES_PER_DIRECTION = 15;
    private const int DIRECTIONS_COUNT = 8;
    private const int FPS = 12;

    private static readonly string[] DIRECTIONS =
    {
        "E", "SE", "S", "SW", "W", "NW", "N", "NE"
    };

    private static void OnPostprocessAllAssets(
        string[] importedAssets,
        string[] deletedAssets,
        string[] movedAssets,
        string[] movedFromAssetPaths)
    {
        foreach (string path in importedAssets)
        {
            if (!path.StartsWith(SPRITES_FOLDER))
                continue;

            if (!path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                continue;

            GenerateAnimations(path);
        }
    }

    private static void GenerateAnimations(string spriteSheetPath)
    {
        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(spriteSheetPath)
            .OfType<Sprite>()
            .OrderByDescending(s => s.rect.y)
            .ThenBy(s => s.rect.x)
            .ToArray();

        int expectedSprites = FRAMES_PER_DIRECTION * DIRECTIONS_COUNT;

        if (sprites.Length != expectedSprites)
        {
            Debug.LogWarning(
                $"Cantidad de sprites inválida en {spriteSheetPath}. " +
                $"Se esperaban {expectedSprites} sprites y se encontraron {sprites.Length}."
            );

            return;
        }

        string fileName = Path.GetFileNameWithoutExtension(spriteSheetPath);

        string relativePath = spriteSheetPath.Substring(SPRITES_FOLDER.Length);

        string relativeFolder = Path.GetDirectoryName(relativePath)
            ?.Replace('\\', '/');

        if (string.IsNullOrEmpty(relativeFolder))
        {
            Debug.LogWarning(
                $"El spritesheet debe estar dentro de una carpeta de personaje: {spriteSheetPath}"
            );

            return;
        }

        // La primera subcarpeta determina el personaje.
        string characterName = relativeFolder.Split('/')[0];

        // Carpeta donde se guardará el Animator Controller.
        string characterAnimationFolder =
            $"{ANIMATIONS_FOLDER}{characterName}";

        // Replicamos toda la estructura de carpetas para las animaciones.
        string animationFolder =
            $"{ANIMATIONS_FOLDER}{relativeFolder}/{fileName}";

        CreateFolders(animationFolder);

        // Creamos o recuperamos el Animator Controller del personaje.
        string controllerPath =
            $"{characterAnimationFolder}/{characterName}.controller";

        AnimatorController controller =
            GetOrCreateController(controllerPath);

        for (int i = 0; i < DIRECTIONS.Length; i++)
        {
            Sprite[] frames = sprites
                .Skip(i * FRAMES_PER_DIRECTION)
                .Take(FRAMES_PER_DIRECTION)
                .ToArray();

            string animationName =
                $"{fileName}_{DIRECTIONS[i]}";

            string animationPath =
                $"{animationFolder}/{animationName}.anim";

            AnimationClip clip = CreateOrUpdateAnimation(
                frames,
                animationName,
                animationPath
            );

            AddOrUpdateState(controller, clip);
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssetIfDirty(controller);
    }

    private static void CreateFolders(string fullPath)
    {
        string normalizedPath = fullPath.Replace('\\', '/');

        string[] folders = normalizedPath.Split('/');

        string currentPath = folders[0];

        for (int i = 1; i < folders.Length; i++)
        {
            string nextPath = $"{currentPath}/{folders[i]}";

            if (!AssetDatabase.IsValidFolder(nextPath))
            {
                AssetDatabase.CreateFolder(currentPath, folders[i]);
            }

            currentPath = nextPath;
        }
    }

    private static AnimationClip CreateOrUpdateAnimation(
        Sprite[] frames,
        string animationName,
        string animationPath)
    {
        AnimationClip clip =
            AssetDatabase.LoadAssetAtPath<AnimationClip>(animationPath);

        bool isNew = clip == null;

        if (isNew)
            clip = new AnimationClip();

        clip.name = animationName;
        clip.frameRate = FPS;

        ObjectReferenceKeyframe[] keys =
            new ObjectReferenceKeyframe[frames.Length];

        for (int i = 0; i < frames.Length; i++)
        {
            keys[i] = new ObjectReferenceKeyframe
            {
                time = (float)i / FPS,
                value = frames[i]
            };
        }

        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve(
            "",
            typeof(SpriteRenderer),
            "m_Sprite"
        );

        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        if (isNew)
        {
            AssetDatabase.CreateAsset(clip, animationPath);
        }
        else
        {
            EditorUtility.SetDirty(clip);
            AssetDatabase.SaveAssetIfDirty(clip);
        }

        return clip;
    }

    private static AnimatorController GetOrCreateController(
        string controllerPath)
    {
        AnimatorController controller =
            AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);

        if (controller == null)
        {
            controller =
                AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        }

        return controller;
    }

    private static void AddOrUpdateState(
        AnimatorController controller,
        AnimationClip clip)
    {
        AnimatorStateMachine stateMachine =
            controller.layers[0].stateMachine;

        AnimatorState state = stateMachine.states
            .FirstOrDefault(s => s.state.name == clip.name)
            .state;

        if (state == null)
        {
            state = stateMachine.AddState(clip.name);
        }

        state.motion = clip;

        EditorUtility.SetDirty(state);
        EditorUtility.SetDirty(stateMachine);
    }
}