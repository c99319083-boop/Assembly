// Decompiled with JetBrains decompiler
// Type: DontDestroySingleton`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class DontDestroySingleton<T> : MonoBehaviour where T : DontDestroySingleton<T>
{
  private static T instance;

  public static T Instance => DontDestroySingleton<T>.instance;

  public virtual void Awake()
  {
    if ((Object) DontDestroySingleton<T>.instance == (Object) null)
    {
      DontDestroySingleton<T>.instance = (T) this;
      Object.DontDestroyOnLoad((Object) this);
    }
    else
    {
      if (!((Object) DontDestroySingleton<T>.instance != (Object) this))
        return;
      Object.Destroy((Object) this.gameObject);
    }
  }
}
