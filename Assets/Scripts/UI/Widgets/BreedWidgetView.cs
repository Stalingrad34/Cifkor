using Infrastructure.Custom;
using Infrastructure.Extensions;
using TMPro;
using UniRx;
using UnityEngine;

namespace UI.Widgets
{
  public class BreedWidgetView : MonoBehaviour
  {
    [SerializeField] private TextMeshProUGUI number;
    [SerializeField] private TextMeshProUGUI breedName;
    [SerializeField] private GameObject loading;
    [SerializeField] private CustomButton actionBtn;
    
    public void Init(BreedWidgetModel model)
    {
      model.Number.SubscribeToTMP(number).AddTo(gameObject);
      model.Name.SubscribeToTMP(breedName).AddTo(gameObject);
      model.IsLoading.Subscribe(loading.SetActive).AddTo(gameObject);
      
      actionBtn.OnClick(model.OnClicked).AddTo(gameObject);
    }
  }
}