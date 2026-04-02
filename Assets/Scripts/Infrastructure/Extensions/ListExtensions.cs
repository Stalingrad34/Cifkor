using System.Collections.Generic;

namespace Infrastructure.Extensions
{
  public static class ListExtensions
  {
    public static T Random<T>(this List<T> source)
    {
      var rnd = UnityEngine.Random.Range(0, source.Count);
      return source[rnd];
    }
    
    public static bool SequenceEqualFast(this List<bool> self, List<bool> value)
    {
      if (self.Count != value.Count) return false;
      for (var i = 0; i < self.Count; ++i)
      {
        if (self[i] != value[i]) return false;
      }

      return true;
    }
    
    public static int CountFast(this List<bool> self)
    {
      var count = 0;
      for (var i = 0; i < self.Count; ++i)
      {
        if (self[i]) count++;
      }

      return count;
    }
  }
}