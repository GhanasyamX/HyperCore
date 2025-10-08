using SHS.HyperCore.Session.Game.Utils;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SHS.HyperCore.Session.Game.Editor
{
    internal static class GameButtonMenu
    {
        private const string MenuPath = "GameObject/UI/Game Button";
        private const int MenuPriority = 2031;

        private const string StandardSpritePath = "UI/Skin/UISprite.psd";
        private const string BackgroundSpritePath = "UI/Skin/Background.psd";
        private const string InputFieldBackgroundPath = "UI/Skin/InputFieldBackground.psd";
        private const string KnobSpritePath = "UI/Skin/Knob.psd";
        private const string CheckmarkSpritePath = "UI/Skin/Checkmark.psd";
        private const string DropdownArrowSpritePath = "UI/Skin/DropdownArrow.psd";
        private const string MaskSpritePath = "UI/Skin/UIMask.psd";

        private static DefaultControls.Resources s_StandardResources;

        [MenuItem(MenuPath, false, MenuPriority)]
        private static void CreateGameButton(MenuCommand menuCommand)
        {
            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName("Create GameButton");
            int undoGroup = Undo.GetCurrentGroup();

            var buttonRoot = DefaultControls.CreateButton(GetStandardResources());
            buttonRoot.name = "GameButton";

            StageUtility.PlaceGameObjectInCurrentStage(buttonRoot);
            Undo.RegisterCreatedObjectUndo(buttonRoot, $"Create {buttonRoot.name}");

            ReplaceBuiltInButton(buttonRoot);
            ReplaceTextWithTmp(buttonRoot);

            var parent = ResolveParent(menuCommand.context as GameObject);
            GameObjectUtility.SetParentAndAlign(buttonRoot, parent);
            GameObjectUtility.EnsureUniqueNameForSibling(buttonRoot);

            if (parent != null)
            {
                SetLayerRecursively(buttonRoot, parent.layer);
            }

            CenterInParent(buttonRoot);

            Selection.activeGameObject = buttonRoot;

            Undo.CollapseUndoOperations(undoGroup);
        }

        private static GameObject ResolveParent(GameObject context)
        {
            if (context == null)
            {
                return GetOrCreateCanvasGameObject(null);
            }

            if (context.TryGetComponent<RectTransform>(out _))
            {
                return context;
            }

            var canvas = context.GetComponentInParent<Canvas>();
            if (IsValidCanvas(canvas))
            {
                return canvas.gameObject;
            }

            var createdCanvas = CreateCanvasRoot();
            Undo.SetTransformParent(createdCanvas.transform, context.transform, "");
            return createdCanvas;
        }

        private static DefaultControls.Resources GetStandardResources()
        {
            if (s_StandardResources.standard == null)
            {
                s_StandardResources.standard = AssetDatabase.GetBuiltinExtraResource<Sprite>(StandardSpritePath);
                s_StandardResources.background = AssetDatabase.GetBuiltinExtraResource<Sprite>(BackgroundSpritePath);
                s_StandardResources.inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>(InputFieldBackgroundPath);
                s_StandardResources.knob = AssetDatabase.GetBuiltinExtraResource<Sprite>(KnobSpritePath);
                s_StandardResources.checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>(CheckmarkSpritePath);
                s_StandardResources.dropdown = AssetDatabase.GetBuiltinExtraResource<Sprite>(DropdownArrowSpritePath);
                s_StandardResources.mask = AssetDatabase.GetBuiltinExtraResource<Sprite>(MaskSpritePath);
            }

            return s_StandardResources;
        }

        private static void ReplaceBuiltInButton(GameObject buttonRoot)
        {
            var builtInButton = buttonRoot.GetComponent<Button>();
            if (builtInButton == null)
            {
                Undo.AddComponent<GameButton>(buttonRoot);
                return;
            }

            var targetGraphic = builtInButton.targetGraphic;
            var image = builtInButton.image;
            var transition = builtInButton.transition;
            var colors = builtInButton.colors;
            var spriteState = builtInButton.spriteState;
            var animationTriggers = builtInButton.animationTriggers;
            var interactable = builtInButton.interactable;
            var navigation = builtInButton.navigation;
            var onClick = builtInButton.onClick;

            Undo.DestroyObjectImmediate(builtInButton);

            var gameButton = Undo.AddComponent<GameButton>(buttonRoot);
            gameButton.targetGraphic = targetGraphic;
            gameButton.image = image;
            gameButton.transition = transition;
            gameButton.colors = colors;
            gameButton.spriteState = spriteState;
            gameButton.animationTriggers = animationTriggers;
            gameButton.interactable = interactable;
            gameButton.navigation = navigation;
            gameButton.onClick = onClick;
        }

        private static void ReplaceTextWithTmp(GameObject buttonRoot)
        {
            var legacyText = buttonRoot.GetComponentInChildren<Text>(true);
            if (legacyText == null)
            {
                return;
            }

            var textObject = legacyText.gameObject;
            textObject.name = "Text (TMP)";

            var label = string.IsNullOrWhiteSpace(legacyText.text) ? "Game Button" : legacyText.text;

            Undo.DestroyObjectImmediate(legacyText);

            var tmpText = Undo.AddComponent<TextMeshProUGUI>(textObject);
            tmpText.text = label;
            tmpText.alignment = TextAlignmentOptions.Center;
            tmpText.enableWordWrapping = false;

            if (TMP_Settings.defaultFontAsset != null)
            {
                tmpText.font = TMP_Settings.defaultFontAsset;
            }

            tmpText.color = new Color32(50, 50, 50, 255);

            var rectTransform = tmpText.rectTransform;
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }

        private static void CenterInParent(GameObject element)
        {
            if (!(element.transform is RectTransform rectTransform))
            {
                return;
            }

            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.localRotation = Quaternion.identity;
            rectTransform.localScale = Vector3.one;
        }

        private static GameObject GetOrCreateCanvasGameObject(GameObject context)
        {
            var candidate = context != null ? context : Selection.activeGameObject;
            var canvas = candidate != null ? candidate.GetComponentInParent<Canvas>() : null;
            if (IsValidCanvas(canvas))
            {
                return canvas.gameObject;
            }

            foreach (var existingCanvas in StageUtility.GetCurrentStageHandle().FindComponentsOfType<Canvas>())
            {
                if (IsValidCanvas(existingCanvas))
                {
                    return existingCanvas.gameObject;
                }
            }

            return CreateCanvasRoot();
        }

        private static GameObject CreateCanvasRoot()
        {
            var canvasRoot = ObjectFactory.CreateGameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasRoot.layer = LayerMask.NameToLayer("UI");

            var canvas = canvasRoot.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            StageUtility.PlaceGameObjectInCurrentStage(canvasRoot);
            Undo.RegisterCreatedObjectUndo(canvasRoot, "Create Canvas");

            EnsureEventSystem();

            return canvasRoot;
        }

        private static void EnsureEventSystem()
        {
            var stage = StageUtility.GetCurrentStageHandle();
            if (stage.FindComponentOfType<EventSystem>() != null)
            {
                return;
            }

            var eventSystem = ObjectFactory.CreateGameObject("EventSystem");
            StageUtility.PlaceGameObjectInCurrentStage(eventSystem);
            ObjectFactory.AddComponent<EventSystem>(eventSystem);
            ObjectFactory.AddComponent<StandaloneInputModule>(eventSystem);

            Undo.RegisterCreatedObjectUndo(eventSystem, "Create EventSystem");
        }

        private static bool IsValidCanvas(Canvas canvas)
        {
            if (canvas == null || !canvas.gameObject.activeInHierarchy)
            {
                return false;
            }

            if (EditorUtility.IsPersistent(canvas) || (canvas.hideFlags & HideFlags.HideInHierarchy) != 0)
            {
                return false;
            }

            return StageUtility.GetStageHandle(canvas.gameObject) == StageUtility.GetCurrentStageHandle();
        }

        private static void SetLayerRecursively(GameObject go, int layer)
        {
            go.layer = layer;
            var transform = go.transform;
            for (var i = 0; i < transform.childCount; i++)
            {
                SetLayerRecursively(transform.GetChild(i).gameObject, layer);
            }
        }
    }
}
