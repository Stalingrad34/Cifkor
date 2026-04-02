using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Editor
{
  public class Tools
  {
    [MenuItem("Game/Play", false, 1)]
    static void Play()
    {
      EditorSceneManager.OpenScene("Assets/Scenes/Bootstrap.unity");
      EditorApplication.isPlaying = true;
    }
    
    [MenuItem("Game/Clear and Play", false, 2)]
    static void ClearAndPlay()
    {
      PlayerPrefs.DeleteAll();
      Play();
    }
  }
}