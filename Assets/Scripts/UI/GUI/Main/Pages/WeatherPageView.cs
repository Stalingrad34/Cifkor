using Infrastructure.UI;
using TMPro;
using UI.Widgets;
using UnityEngine;

namespace UI.GUI.Main.Pages
{
  public class WeatherPageView : GUIViewBase
  {
    [SerializeField] private GameObject loading;
    [SerializeField] private GameObject weatherRoot;
    [SerializeField] private ImageUrlWidget weatherIconWidget;
    [SerializeField] private TextMeshProUGUI weatherInfo;
    [SerializeField] private TextMeshProUGUI errorText;

    public ImageUrlWidget WeatherIconWidget => weatherIconWidget;
    public TextMeshProUGUI WeatherInfo => weatherInfo;

    public void SetWeather(string icon, string text)
    {
      Debug.Log($"Setting weather to {icon}, {text}");
    }

    public void SetLoading(bool isActive)
    {
      loading.SetActive(isActive);
      weatherRoot.SetActive(!isActive);
      
      errorText.gameObject.SetActive(false);
    }

    public void ShowError(string error)
    {
      errorText.gameObject.SetActive(true);
      errorText.text = error;
    }
  }
}