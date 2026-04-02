using UniRx;
using UnityEngine;

namespace Infrastructure.Services
{
  public class SettingsProvider : IService
  {
    private string SOUND_OFF_KEY = "sound_off";
    private string MUSIC_OFF_KEY = "music_off";
    
    public readonly ReactiveProperty<bool> SoundOff = new();
    public readonly ReactiveProperty<bool> MusicOff = new();

    public SettingsProvider()
    {
      SoundOff.Value = PlayerPrefs.GetInt(SOUND_OFF_KEY, 0) == 1;
      MusicOff.Value = PlayerPrefs.GetInt(MUSIC_OFF_KEY, 0) == 1;
    }

    public void Save()
    {
      PlayerPrefs.SetInt(SOUND_OFF_KEY, SoundOff.Value ? 1 : 0);
      PlayerPrefs.SetInt(MUSIC_OFF_KEY, MusicOff.Value ? 1 : 0);
    }
  }
}