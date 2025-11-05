using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Reflection;
using UnityEditor;
#if UNITY_EDITOR
using UnityEditor.IMGUI.Controls;
#endif

namespace SHS.HyperCore.Session
{
    [CreateAssetMenu(
        fileName = "DependencyVerifierConfig",
        menuName = "HyperCore/Session/Dependency Verifier Config",
        order = 0)]
    public class DependencyVerifierConfig : ScriptableObject
    {
        [SerializeField]
        private List<SerializableTypeReference> _requiredDependencies = new();

        /// <summary>
        /// Enumerates all resolved dependency types. Invalid entries are skipped with a warning.
        /// </summary>
        public IEnumerable<Type> EnumerateDependencies()
        {
            if (_requiredDependencies == null)
            {
                yield break;
            }

            foreach (var entry in _requiredDependencies)
            {
                if (entry == null)
                {
                    continue;
                }

                var type = entry.Type;
                if (type == null)
                {
                    continue;
                }

                yield return type;
            }
        }

        /// <summary>
        /// Populates <paramref name="destination"/> with the resolved dependency types.
        /// </summary>
        public void FillDependencyList(List<Type> destination)
        {
            if (destination == null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            destination.Clear();

            if (_requiredDependencies == null || _requiredDependencies.Count == 0)
            {
                return;
            }

            var uniqueTypes = new HashSet<Type>();

            foreach (var entry in _requiredDependencies)
            {
                if (entry == null)
                {
                    continue;
                }

                var type = entry.Type;
                if (type == null)
                {
                    if (!string.IsNullOrEmpty(entry.AssemblyQualifiedName))
                    {
                        Debug.LogWarning(
                            $"DependencyVerifierConfig '{name}' contains an unresolved type '{entry.AssemblyQualifiedName}'.");
                    }
                    continue;
                }

                if (uniqueTypes.Add(type))
                {
                    destination.Add(type);
                }
            }
        }
    }

    [Serializable]
    public sealed class SerializableTypeReference
    {
        [SerializeField]
        private string _assemblyQualifiedName;

        public string AssemblyQualifiedName => _assemblyQualifiedName;

        public Type Type
        {
            get
            {
                if (string.IsNullOrEmpty(_assemblyQualifiedName))
                {
                    return null;
                }

                return Type.GetType(_assemblyQualifiedName);
            }
        }

        public void SetType(Type type)
        {
            _assemblyQualifiedName = type?.AssemblyQualifiedName ?? string.Empty;
        }

        public override string ToString()
        {
            return Type?.FullName ?? "(None)";
        }
    }
}

#if UNITY_EDITOR


namespace SHS.HyperCore.Session.Editor
{
    [CustomPropertyDrawer(typeof(SerializableTypeReference))]
    internal sealed class SerializableTypeReferenceDrawer : PropertyDrawer
    {
        private const float ClearButtonWidth = 22f;
        private static readonly AdvancedDropdownState DropdownState = new();

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var assemblyNameProperty = property.FindPropertyRelative("_assemblyQualifiedName");
            var controlRect = EditorGUI.PrefixLabel(position, label);

            var dropdownRect = controlRect;
            dropdownRect.width -= ClearButtonWidth + 2f;

            var clearRect = new Rect(
                dropdownRect.xMax + 2f,
                controlRect.y,
                ClearButtonWidth,
                controlRect.height);

            var currentType = Type.GetType(assemblyNameProperty.stringValue);
            var displayName = currentType != null ? currentType.FullName : "(None)";

            if (EditorGUI.DropdownButton(dropdownRect, new GUIContent(displayName), FocusType.Keyboard))
            {
                ShowDropdown(property, dropdownRect);
            }

            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(assemblyNameProperty.stringValue)))
            {
                if (GUI.Button(clearRect, "X", EditorStyles.miniButton))
                {
                    assemblyNameProperty.stringValue = string.Empty;
                    property.serializedObject.ApplyModifiedProperties();
                }
            }

            EditorGUI.EndProperty();
        }

        private static void ShowDropdown(SerializedProperty property, Rect position)
        {
            void OnTypeSelected(Type selectedType)
            {
                var serializedObject = property.serializedObject;
                serializedObject.Update();

                var targetProperty = serializedObject.FindProperty(property.propertyPath);
                if (targetProperty != null)
                {
                    var nameProperty = targetProperty.FindPropertyRelative("_assemblyQualifiedName");
                    if (nameProperty != null)
                    {
                        nameProperty.stringValue = selectedType != null
                            ? selectedType.AssemblyQualifiedName
                            : string.Empty;
                    }
                }

                serializedObject.ApplyModifiedProperties();
            }

            var dropdown = new TypePickerDropdown(DropdownState, OnTypeSelected);
            dropdown.Show(position);
        }
    }

    internal sealed class TypePickerDropdown : AdvancedDropdown
    {
        private readonly Action<Type> _onSelected;

        private static IReadOnlyList<Type> CachedTypes => TypeCacheProvider.AllowedTypes;

        public TypePickerDropdown(AdvancedDropdownState state, Action<Type> onSelected)
            : base(state)
        {
            _onSelected = onSelected;

            minimumSize = new Vector2(340f, 400f);
        }

        protected override AdvancedDropdownItem BuildRoot()
        {
            var root = new AdvancedDropdownItem("Types");

            root.AddChild(new TypeDropdownItem(null));

            foreach (var group in CachedTypes
                         .GroupBy(t => t.Namespace ?? string.Empty)
                         .OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                var parent = root;

                if (!string.IsNullOrEmpty(group.Key))
                {
                    var namespaceParts = group.Key.Split('.');
                    foreach (var part in namespaceParts)
                    {
                        parent = GetOrCreateChild(parent, part);
                    }
                }

                foreach (var type in group.OrderBy(t => t.Name, StringComparer.Ordinal))
                {
                    parent.AddChild(new TypeDropdownItem(type));
                }
            }

            return root;
        }

        protected override void ItemSelected(AdvancedDropdownItem item)
        {
            if (item is TypeDropdownItem typeItem)
            {
                _onSelected?.Invoke(typeItem.Type);
            }
        }

        private static AdvancedDropdownItem GetOrCreateChild(AdvancedDropdownItem parent, string name)
        {
            foreach (var child in parent.children)
            {
                if (child.name == name)
                {
                    return child;
                }
            }

            var newChild = new AdvancedDropdownItem(name);
            parent.AddChild(newChild);
            return newChild;
        }

        private sealed class TypeDropdownItem : AdvancedDropdownItem
        {
            public Type Type { get; }

            public TypeDropdownItem(Type type)
                : base(type == null ? "(None)" : type.Name)
            {
                Type = type;
            }
        }
    }

    internal static class TypeCacheProvider
    {
        private static IReadOnlyList<Type> _allowedTypes;

        private static readonly string[] AllowedAssemblyPrefixes =
        {
            "shs.",
            "hypercore",
            "assembly-csharp"
        };

        public static IReadOnlyList<Type> AllowedTypes
        {
            get
            {
                if (_allowedTypes == null)
                {
                    _allowedTypes = BuildTypeCache();
                }

                return _allowedTypes;
            }
        }

        private static IReadOnlyList<Type> BuildTypeCache()
        {
            var list = new List<Type>();

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (!IsAssemblyAllowed(assembly))
                {
                    continue;
                }

                Type[] typesInAssembly;
                try
                {
                    typesInAssembly = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException exception)
                {
                    typesInAssembly = exception.Types.Where(t => t != null).ToArray();
                }

                foreach (var type in typesInAssembly)
                {
                    if (type == null)
                    {
                        continue;
                    }

                    if (!type.IsClass && !type.IsInterface)
                    {
                        continue;
                    }

                    if (type.IsGenericType || type.IsGenericTypeDefinition)
                    {
                        continue;
                    }

                    if (type.IsNestedPrivate)
                    {
                        continue;
                    }

                    list.Add(type);
                }
            }

            list.Sort((left, right) =>
                string.Compare(left.FullName, right.FullName, StringComparison.Ordinal));

            return list;
        }

        private static bool IsAssemblyAllowed(Assembly assembly)
        {
            var name = assembly.GetName().Name;
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            var lower = name.ToLowerInvariant();
            return AllowedAssemblyPrefixes.Any(prefix => lower.StartsWith(prefix, StringComparison.Ordinal));
        }
    }
}
#endif
