using System;
using Infrastructure.Services;
using Infrastructure.UI;
using TMPro;
using UI.Widgets;
using UnityEngine;

namespace UI.GUI.Main.Pages
{
  public class FactsPageView : GUIViewBase
  {
    public event Action<BreedWidgetModel> BreedClicked;
    
    [SerializeField] private GameObject loading;
    [SerializeField] private BreedWidgetView breedView;
    [SerializeField] private RectTransform breedsRoot;
    [SerializeField] private TextMeshProUGUI errorText;
    
    public void AddBread(BreedListItem breed, int index)
    {
      var view = Instantiate(breedView, breedsRoot);
      var model = new BreedWidgetModel(index + 1, breed, BreedClicked);
      view.Init(model);
      view.gameObject.SetActive(true);
    }
    
    public void SetBreedsLoading(bool isActive)
    {
      loading.SetActive(isActive);
      breedsRoot.gameObject.SetActive(!isActive);
      errorText.gameObject.SetActive(false);
    }
    
    public void ShowError(string error)
    {
      errorText.gameObject.SetActive(true);
      errorText.text = error;
    }
  }
}