using Infrastructure.UI;
using TMPro;
using UnityEngine;

namespace UI.GUI.Main.Economy
{
  public class EconomyView : GUIViewBase
  {
    [SerializeField] private TextMeshProUGUI currencyCount;
    [SerializeField] private TextMeshProUGUI energyCount;

    public TextMeshProUGUI EnergyCount => energyCount;
    public TextMeshProUGUI CurrencyCount => currencyCount;
  }
}