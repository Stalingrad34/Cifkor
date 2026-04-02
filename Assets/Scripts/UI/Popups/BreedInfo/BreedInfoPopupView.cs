using Game.Scripts.UI;
using Infrastructure.Custom;
using TMPro;
using UnityEngine;

namespace UI.Popups.BreedInfo
{
  public class BreedInfoPopupView : PopupViewBase
  {
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;
    [SerializeField] private CustomButton actionBtn;

    public TextMeshProUGUI Title => title;
    public TextMeshProUGUI Description => description;
    public CustomButton ActionBtn => actionBtn;
  }
}