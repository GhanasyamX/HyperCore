using SHS.HyperCore.Session.Game.Utils;
using TMPro;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SHS.HyperCore.Session.Game.Editor
{
    [CustomEditor(typeof(GameButton))]
    [CanEditMultipleObjects]
    internal sealed class GameButtonEditor : ButtonEditor
    {
        private SerializedProperty _buttonType;

        protected override void OnEnable()
        {
            base.OnEnable();
            _buttonType = serializedObject.FindProperty(nameof(GameButton.buttonType));
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            serializedObject.Update();

            if (_buttonType != null)
            {
                EditorGUILayout.Space();
                EditorGUILayout.PropertyField(_buttonType);
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("Copy Name To Text"))
            {
                Undo.IncrementCurrentGroup();
                Undo.SetCurrentGroupName("Copy Name To Text");
                int undoGroup = Undo.GetCurrentGroup();

                foreach (var target in targets)
                {
                    if (target is GameButton gameButton)
                    {
                        UpdateButtonLabel(gameButton);
                    }
                }

                Undo.CollapseUndoOperations(undoGroup);
            }

            serializedObject.ApplyModifiedProperties();
        }

        private static void UpdateButtonLabel(GameButton button)
        {
            var tmpText = button.GetComponentInChildren<TextMeshProUGUI>(true);
            if (tmpText != null)
            {
                SetLabel(button.gameObject, tmpText);
                return;
            }

            var legacyText = button.GetComponentInChildren<Text>(true);
            if (legacyText != null)
            {
                SetLabel(button.gameObject, legacyText);
            }
        }

        private static void SetLabel(GameObject owner, TextMeshProUGUI textComponent)
        {
            var label = BuildLabel(owner.name);
            Undo.RecordObject(textComponent, "Copy Name To Text");
            textComponent.text = label;
            EditorUtility.SetDirty(textComponent);
        }

        private static void SetLabel(GameObject owner, Text textComponent)
        {
            var label = BuildLabel(owner.name);
            Undo.RecordObject(textComponent, "Copy Name To Text");
            textComponent.text = label;
            EditorUtility.SetDirty(textComponent);
        }

        private static string BuildLabel(string objectName)
        {
            var cleaned = objectName.Replace("Button", string.Empty).Trim();
            return string.IsNullOrEmpty(cleaned) ? objectName : cleaned;
        }
    }
}
