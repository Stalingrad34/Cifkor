using Infrastructure.UI;
using UniRx;

namespace UI.GUI.Main.Pages
{
  public class WeatherPageModel : GUIModel
  {
    public readonly ReactiveProperty<string> WeatherIcon = new ();
    public readonly ReactiveProperty<string> WeatherInfo = new ();
    public readonly ReactiveProperty<bool> IsLoadingActive = new ();
    public readonly ReactiveCommand<string> ShowError = new ();
    
    public void SetWeather(string icon, string info)
    {
      WeatherIcon.Value = icon;
      WeatherInfo.Value = info;
    }
  }
}
