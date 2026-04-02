using System;

namespace UI.ToggleGroup
{
  public interface IToggleReceiver<in T> where T : Enum
  {
    void ReceiveToggle(T value);
  }

}