using System;
using Infrastructure.Services;
using UniRx;

namespace UI.Widgets
{
  public class BreedWidgetModel
  {
    public readonly ReactiveProperty<int> Number = new();
    public readonly ReactiveProperty<string> Name = new();
    public readonly ReactiveProperty<bool> IsLoading = new();
    public readonly string Id;
    private readonly Action<BreedWidgetModel> _onClick;

    public BreedWidgetModel(int number, BreedListItem breed, Action<BreedWidgetModel> onClick)
    {
      Number.Value = number;
      Id = breed.Id;
      Name.Value = breed.Name;
      _onClick = onClick;
    }
    
    public void OnClicked()
    {
      _onClick?.Invoke(this);
    }
  }
}