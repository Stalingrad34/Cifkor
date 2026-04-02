using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.UI;
using Infrastructure.UI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Infrastructure
{
    public class ResourcesAssetProvider : IAssetProvider
    {
        private const string GUI_PATH = "GUI";
        private const string POPUPS_PATH = "Popups";
        private const string SOUNDS_PATH = "Sounds";
        private static readonly Dictionary<Type, MonoBehaviour> Assets = new();
        
        public T GetGUI<T>() where T : GUIViewBase
        {
            if (Assets.ContainsKey(typeof(T)))
                return Assets[typeof(T)] as T;

            var path = $"{GUI_PATH}/{typeof(T).Name}";
            T res = Resources.Load<T>(path);
            if (res == null)
                throw new Exception($"Can't find GUI with type {typeof(T).Name} by path {path}");

            Assets.Add(typeof(T), res);

            return res;
        }
        
        public T GetPopup<T>() where T : PopupViewBase
        {
            if (Assets.ContainsKey(typeof(T)))
                return Assets[typeof(T)] as T;

            var path = $"{POPUPS_PATH}/{typeof(T).Name}";
            T res = Resources.Load<T>(path);
            if (res == null)
                throw new Exception($"Can't find popup with type {typeof(T).Name} by path {path}");

            Assets.Add(typeof(T), res);

            return res;
        }
        
        public static List<AudioClip> GetAllSounds()
        {
            return Resources.LoadAll<AudioClip>($"{SOUNDS_PATH}").ToList();
        }
        
        private static T GetResource<T>(string path) where T : Object
        {
            var resource = Resources.Load<T>(path);
            if (resource == null)
            {
                Debug.LogError($"Resource by path {path} not found");
                return null;
            }
            
            var data = Object.Instantiate(resource);
            data.name = data.name.Replace("_", " ");
            data.name = data.name.Replace("(Clone)", "");

            return data;
        }
    }
}