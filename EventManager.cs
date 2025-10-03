// Decompiled with JetBrains decompiler
// Type: EventManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class EventManager
{
  private static EventManager instance;

  public static EventManager Instance
  {
    get
    {
      if (EventManager.instance == null)
        EventManager.instance = new EventManager();
      return EventManager.instance;
    }
  }

  public Dictionary<System.Type, Delegate> EventDictionary { get; } = new Dictionary<System.Type, Delegate>();

  public void Subscribe<T>(Action<T> listener) where T : EventBase
  {
    System.Type key = typeof (T);
    if (!this.EventDictionary.ContainsKey(key))
      this.EventDictionary[key] = (Delegate) null;
    this.EventDictionary[key] = Delegate.Combine(this.EventDictionary[key], (Delegate) listener);
  }

  public void Unsubscribe<T>(Action<T> listener) where T : EventBase
  {
    System.Type key = typeof (T);
    if (!this.EventDictionary.ContainsKey(key))
      return;
    this.EventDictionary[key] = Delegate.Remove(this.EventDictionary[key], (Delegate) listener);
  }

  public void Trigger<T>(T eventArgs) where T : EventBase
  {
    try
    {
      System.Type key = typeof (T);
      if (!this.EventDictionary.ContainsKey(key) || !(this.EventDictionary[key] is Action<T> action))
        return;
      action(eventArgs);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.Message);
    }
  }
}
