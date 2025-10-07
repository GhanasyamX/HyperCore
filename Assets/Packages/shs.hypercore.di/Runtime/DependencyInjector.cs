using System;
using System.Reflection;
using UnityEngine;

namespace SHS.HyperCore.DI
{
    public static class DependencyInjector
    {
        public static void InjectDependencies(MonoBehaviour target)
        {
            var type = target.GetType();
            while (type != null && type != typeof(MonoBehaviour) && type != typeof(object))
            {
                var fields = type.GetFields(
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly);

                foreach (var field in fields)
                {
                    if (field.GetCustomAttribute<InjectAttribute>() == null)
                        continue;

                    var fieldType = field.FieldType;

                    if (!fieldType.IsInterface)
                    {
                        Debug.LogError($"[Inject] field {field.Name} in {target.name} must be an interface.");
                        continue;
                    }

                    // Try registered service first
                    var instance = ServiceLocator.Get(fieldType);

                    // Fallback: Find in scene
                    if (instance == null)
                    {
                        var allObjects = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>(true);
                        foreach (var obj in allObjects)
                        {
                            if (fieldType.IsAssignableFrom(obj.GetType()))
                            {
                                instance = obj;
                                break;
                            }
                        }
                    }

                    if (instance != null)
                    {
                        field.SetValue(target, instance);
                    }
                    else
                    {
                        Debug.LogError($"[Inject] No implementation found for {fieldType.Name} in {target.name}");
                    }
                }

                type = type.BaseType;
            }
        }


        public static T Instantiate<T>(T prefab) where T : MonoBehaviour
        {
            T instance = UnityEngine.Object.Instantiate(prefab);
            InjectDependencies(instance);
            return instance;
        }

        // [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void InjectAll()
        {
            Debug.Log("DependencyInjector: Injecting all MonoBehaviour dependencies in the scene...");
            var allObjects = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>(true);
            foreach (var obj in allObjects)
            {
                Debug.Log($"Injecting dependencies for {obj.name} of type {obj.GetType().Name}");
                InjectDependencies(obj);
            }
        }
    }
}

