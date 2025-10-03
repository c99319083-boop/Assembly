// Decompiled with JetBrains decompiler
// Type: Singleton`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
  private static T _instance;
  private static object _lock = new object();
  private static bool applicationIsQuitting = false;

  public static T Instance
  {
    get
    {
      if (Singleton<T>.applicationIsQuitting)
        return default (T);
      lock (Singleton<T>._lock)
      {
        if ((Object) Singleton<T>._instance == (Object) null)
        {
          Singleton<T>._instance = (T) Object.FindObjectOfType(typeof (T));
          if (Object.FindObjectsOfType(typeof (T)).Length > 1)
          {
            Debug.LogError((object) "[Singleton] Something went really wrong  - there should never be more than 1 singleton! Reopening the scene might fix it.");
            return Singleton<T>._instance;
          }
          if ((Object) Singleton<T>._instance == (Object) null)
          {
            GameObject target = new GameObject();
            Singleton<T>._instance = target.AddComponent<T>();
            target.name = "(singleton) " + typeof (T).ToString();
            Object.DontDestroyOnLoad((Object) target);
          }
          Object.DontDestroyOnLoad((Object) Singleton<T>._instance);
        }
        return Singleton<T>._instance;
      }
    }
  }

  public void OnDestroy() => Singleton<T>.applicationIsQuitting = true;
}
