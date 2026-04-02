using System;
using Infrastructure.Extensions;
using Infrastructure.Installers;
using Infrastructure.Services;
using Infrastructure.UI;
using Infrastructure.Web;
using UniRx;

namespace UI.GUI.Main.Pages
{
    public class WeatherPagePresenter : GUIPresenter<WeatherPageModel, WeatherPageView>
    {
        private const string WeatherRequestId = "weather_forecast";

        private readonly WeatherService _weatherService;
        private readonly IRequestQueue _requestQueue;
        private readonly WeatherConfig _weatherConfig;
        
        private bool _isActive;
        private bool _isLoaded;
        private IDisposable _timerDisposable;
        
        public WeatherPagePresenter(WeatherService weatherService, IRequestQueue requestQueue, WeatherConfig weatherConfig)
        {
            _weatherService = weatherService;
            _requestQueue = requestQueue;
            _weatherConfig = weatherConfig;
        }
        
        protected override void Bind()
        {
            Model.WeatherIcon.SubscribeToImageUrl(View.WeatherIconWidget).AddTo(Disposables);
            Model.WeatherInfo.SubscribeToTMP(View.WeatherInfo).AddTo(Disposables);
            Model.IsLoadingActive.Subscribe(View.SetLoading).AddTo(Disposables);
            Model.ShowError.Subscribe(View.ShowError).AddTo(Disposables);
        }

        public void EnterTab()
        {
            if (_isActive)
                return;

            _isActive = true;

            ScheduleWeatherRequest();

            _timerDisposable = Observable.Interval(TimeSpan.FromSeconds(_weatherConfig.RequestIntervalSeconds))
                .Subscribe(_ => ScheduleWeatherRequest())
                .AddTo(Disposables);
        }

        public void ExitTab()
        {
            _isActive = false;
            _timerDisposable?.Dispose();
            _timerDisposable = null;

            _requestQueue.Cancel(WeatherRequestId);
            _requestQueue.RemovePending(WeatherRequestId);
        }

        private void ScheduleWeatherRequest()
        {
            _requestQueue.Enqueue(WeatherRequestId, async token =>
            {
                if (!_isLoaded)
                    Model.IsLoadingActive.Value = true;
                
                try
                {
                    var weather = await _weatherService.GetCurrentWeatherAsync(token);

                    if (!_isActive || token.IsCancellationRequested)
                        return;

                    _isLoaded = true;
                    Model.SetWeather(weather.icon, $"Today - {weather.temperature}{weather.temperatureUnit}");
                    Model.IsLoadingActive.Value = false;
                }
                catch (OperationCanceledException)
                {
                }
                catch (Exception e)
                {
                    if (!_isActive)
                        return;

                    Model.ShowError.Execute(e.Message);
                    Model.IsLoadingActive.Value = false;
                }
            });
        }

        public void Dispose()
        {
            base.Dispose();
            ExitTab();
        }
    }
}
