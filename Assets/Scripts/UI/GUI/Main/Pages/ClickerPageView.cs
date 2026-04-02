using System;
using System.Threading;
using Coffee.UIExtensions2;
using Cysharp.Threading.Tasks;
using Infrastructure.Custom;
using Infrastructure.UI;
using UnityEngine;

namespace UI.GUI.Main.Pages
{
  public class ClickerPageView : GUIViewBase
  {
    [SerializeField] private CustomButton actionBtn;
    [SerializeField] private RectTransform clickVfxRoot;
    [SerializeField] private UIParticleExt clickVfx;
    [SerializeField] private float vfxDuration;

    public CustomButton ActionBtn => actionBtn;
    
    public void PlayClickVfx()
    {
      PlayClickVfxAsync().Forget();
    }

    private async UniTaskVoid PlayClickVfxAsync()
    {
      var token = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
      var vfx = Instantiate(clickVfx, clickVfxRoot);
      await UniTask.Delay(TimeSpan.FromSeconds(vfxDuration), cancellationToken: token.Token).SuppressCancellationThrow();
      if (token.IsCancellationRequested)
        return;
      
      Destroy(vfx.gameObject);
    }
  }
}
