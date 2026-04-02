using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Infrastructure.Extensions;
using Infrastructure.Services;
using Infrastructure.UI;
using Infrastructure.Web;
using UI.Popups.BreedInfo;
using UI.Widgets;
using UniRx;

namespace UI.GUI.Main.Pages
{
  public class FactsPagePresenter : GUIPresenter<FactsPageModel, FactsPageView>
  {
    private const string BreedsListRequestId = "facts_breeds_list";
    private const string BreedDetailsRequestId = "facts_breed_details";

    private readonly IRequestQueue _requestQueue;
    private readonly DogsService _dogsService;
    private readonly BreedInfoPopupFactory _breedInfoPopupFactory;
    
    private bool _isTabActive;
    private bool _isLoading;
    private BreedWidgetModel _selectedBreed;
    
    public FactsPagePresenter(DogsService dogsService, IRequestQueue requestQueue, BreedInfoPopupFactory breedInfoPopupFactory)
    {
      _dogsService = dogsService;
      _requestQueue = requestQueue;
      _breedInfoPopupFactory = breedInfoPopupFactory;
    }

    protected override void Bind()
    {
      View.BreedClicked += OnBreedClicked;

      Model.IsBreedsLoading.Subscribe(View.SetBreedsLoading).AddTo(Disposables);
      Model.Breeds.SubscribeAdd(View.AddBread).AddTo(Disposables);
      Model.ShowError.Subscribe(View.ShowError).AddTo(Disposables);
    }

    public void EnterTab()
    {
      if (_isTabActive)
        return;

      _isTabActive = true;

      if (_isLoading)
        return;

      EnqueueBreedsRequest();
    }

    public void ExitTab()
    {
      if (!_isTabActive)
        return;

      _isTabActive = false;

      CancelBreedsListRequest();
      CancelBreedDetailsRequest();

      Model.IsBreedsLoading.Value = false;

      if (_selectedBreed != null)
        _selectedBreed.IsLoading.Value = false;
    }

    private void EnqueueBreedsRequest()
    {
      Model.IsBreedsLoading.Value = true;

      _requestQueue.Enqueue(BreedsListRequestId, LoadBreedsAsync);
    }

    private async UniTask LoadBreedsAsync(CancellationToken token)
    {
      try
      {
        var breeds = await _dogsService.GetBreedsAsync(token);

        if (!_isTabActive || token.IsCancellationRequested)
          return;

        _isLoading = true;
        Model.Breeds.AddRange(breeds);
      }
      catch (OperationCanceledException)
      {
      }
      catch (Exception exception)
      {
        if (_isTabActive)
          Model.ShowError.Execute($"Не удалось загрузить породы: {exception.Message}");
      }
      finally
      {
        if (_isTabActive)
          Model.IsBreedsLoading.Value = false;
      }
    }

    private void OnBreedClicked(BreedWidgetModel breed)
    {
      if (!_isTabActive)
        return;

      if (_selectedBreed != null)
      {
        if(string.IsNullOrEmpty(_selectedBreed.Id))
          return;
        
        _selectedBreed.IsLoading.Value = false;
      }
      
      _selectedBreed = breed;

      CancelBreedDetailsRequest();

      breed.IsLoading.Value = true;

      _requestQueue.Enqueue(BreedDetailsRequestId, LoadBreedDetailsAsync);
    }

    private async UniTask LoadBreedDetailsAsync(CancellationToken token)
    {
      try
      {
        if (string.IsNullOrEmpty(_selectedBreed.Id))
          return;

        var breed = await _dogsService.GetBreedDetailsAsync(_selectedBreed.Id, token);

        if (!_isTabActive || token.IsCancellationRequested)
          return;

        _breedInfoPopupFactory.Create(breed);
      }
      catch (OperationCanceledException)
      {
      }
      catch (Exception exception)
      {
        if (_isTabActive)
          Model.ShowError.Execute($"Не удалось загрузить данные породы: {exception.Message}");
      }
      finally
      {
        if (_isTabActive)
          _selectedBreed.IsLoading.Value = false;
      }
    }

    private void CancelBreedsListRequest()
    {
      _requestQueue.Cancel(BreedsListRequestId);
      _requestQueue.RemovePending(BreedsListRequestId);
    }

    private void CancelBreedDetailsRequest()
    {
      _requestQueue.Cancel(BreedDetailsRequestId);
      _requestQueue.RemovePending(BreedDetailsRequestId);
    }

    public void Dispose()
    {
      base.Dispose();
      ExitTab();
      View.BreedClicked -= OnBreedClicked;
    }
  }
}