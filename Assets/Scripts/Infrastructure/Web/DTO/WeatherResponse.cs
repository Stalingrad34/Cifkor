using System;

namespace Infrastructure.Web.DTO
{
  [Serializable]
  public class WeatherResponse
  {
    public PeriodProperties properties;
  }

  [Serializable]
  public class PeriodProperties
  {
    public WeatherPeriod[] periods;
  }

  [Serializable]
  public class WeatherPeriod
  {
    public string name;
    public int temperature;
    public string temperatureUnit;
    public string shortForecast;
    public string icon;
  }
}