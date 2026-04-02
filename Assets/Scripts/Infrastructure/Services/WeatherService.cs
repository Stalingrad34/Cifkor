using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Infrastructure.Installers;
using Infrastructure.Web.DTO;
using UnityEngine;
using UnityEngine.Networking;

namespace Infrastructure.Services
{
  public class WeatherService : IService
  {
    private readonly WeatherConfig _weatherConfig;

    public WeatherService(WeatherConfig weatherConfig)
    {
      _weatherConfig = weatherConfig;
    }
    
    public async UniTask<WeatherPeriod> GetCurrentWeatherAsync(CancellationToken token)
    {
      using var request = UnityWebRequest.Get(_weatherConfig.Uri);
      await request.SendWebRequest().WithCancellation(token);

      if (request.result != UnityWebRequest.Result.Success)
        throw new Exception(request.error);

      var response = JsonUtility.FromJson<WeatherResponse>(request.downloadHandler.text);

      if (response?.properties?.periods == null || response.properties.periods.Length == 0)
        throw new Exception("Weather data is empty");

      return response.properties.periods[0];
    }
  }
}