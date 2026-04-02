using Game.Scripts.UI;
using Infrastructure.UI;

namespace Infrastructure
{
  public interface IAssetProvider
  {
    TView GetGUI<TView>() where TView : GUIViewBase;
    TView GetPopup<TView>() where TView : PopupViewBase;
  }
}