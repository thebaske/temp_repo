using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BasicTools.InjectorMaster
{
    /// <summary>
    /// Use CreateDependency to ad dependency to injector
    /// Use GetDependency to get dependency directly if available or register to list if it is not
    /// Dependencies created after requests will be injected upon creation. 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public static class InjectorMaster
    {
        private static Dictionary<Type, object> dependencies = new Dictionary<Type, object>();

        private static Dictionary<Type, List<Action<object>>> dependencyUsers =
            new Dictionary<Type, List<Action<object>>>();

        private static bool dependencyAccepted = false;

        static InjectorMaster()
        {
            SceneManager.sceneUnloaded += ClearReferencesByScene;
            Application.quitting += ClearReferences;
        }

        public static void CreateDependency<T>(T obj)
        {
            if (!dependencyAccepted)
            {
                dependencyAccepted = true;
            }

            Type type = typeof(T);
            if (!dependencies.ContainsKey(type))
            {
                dependencies.Add(type, obj);
            }
            else
            {
                dependencies[type] = obj;
            }

            QuerySenders(type);
        }

        public static void RemoveDependency<T>()
        {
            Type type = typeof(T);
            dependencies.Remove(type);
        }

        public static void GetDependency<T>(Action<T> callback)
        {
            Type type = typeof(T);
            if (dependencies.TryGetValue(type, out object result))
            {
                callback((T) result);
            }
            else
            {
                if (!dependencyUsers.ContainsKey(type))
                {
                    dependencyUsers[type] = new List<Action<object>>();
                }

                dependencyUsers[type].Add(x => callback((T) x));
            }
        }

        private static void QuerySenders(Type type)
        {
            if (dependencies.TryGetValue(type, out object result))
            {
                if (dependencyUsers.TryGetValue(type, out List<Action<object>> users))
                {
                    foreach (Action<object> callback in users)
                    {
                        callback(result);
                    }

                    users.Clear();
                }
            }
        }

        public static void ClearReferences()
        {
            dependencyAccepted = false;
           
            dependencies.Clear();
            
            dependencyUsers.Clear();
        }

        private static void ClearReferencesByScene(Scene scene)
        {
            List<Type> keysToRemove = new List<Type>();

            foreach (var pair in dependencies)
            {
                if (pair.Value == null)
                {
                    keysToRemove.Add(pair.Key);
                    continue;
                }

                GameObject go = null;

                // Check if the object is a GameObject
                if (pair.Value is GameObject gameObject)
                {
                    go = gameObject;
                }
                // Check if the object is a Component
                else if (pair.Value is Component component)
                {
                    try
                    {
                        // Try to access component.gameObject
                        go = component.gameObject;
                    }
                    catch (Exception e)
                    {
                        // component.gameObject is destroyed or not valid
                        keysToRemove.Add(pair.Key);
                        
                        continue;
                    }
                }

                if (go != null)
                {
                    if (go.scene.name == "DontDestroyOnLoad")
                    {
                        // This object is in the "DontDestroyOnLoad" scene.
                        // Do not remove it from the dictionary.
                        continue;
                    }
                }

                // Otherwise, mark it for removal.
                keysToRemove.Add(pair.Key);
            }

            // Remove the marked keys.
            foreach (var key in keysToRemove)
            {
                dependencies.Remove(key);
            }
        }

    }
}

