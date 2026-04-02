using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Infrastructure.Services
{
  public class LocalizationService : IService
  {
    public readonly ReactiveCommand LanguageChanged = new();

    public LocalizationService()
    {
      LocalizationSettings.SelectedLocaleChanged += LocaleChanged;
    }

    private void LocaleChanged(Locale locale)
    {
      LanguageChanged.Execute();
    }

    public async UniTask<string> GetLocalizedText(string key)
    {
      return await LocalizationSettings.StringDatabase.GetLocalizedStringAsync("Table1", key);
    }
  }
}