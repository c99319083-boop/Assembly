// Decompiled with JetBrains decompiler
// Type: ListPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ListPool<T>
{
  public System.Action OnListCreated;
  private Queue<List<T>> pool;
  private int listCapacity;

  public int PoolSize => this.pool.Count;

  public ListPool(int initialPoolSize, int listCapacity)
  {
    this.listCapacity = listCapacity;
    this.pool = new Queue<List<T>>();
    for (int index = 0; index < initialPoolSize; ++index)
    {
      this.pool.Enqueue(new List<T>()
      {
        Capacity = listCapacity
      });
      System.Action onListCreated = this.OnListCreated;
      if (onListCreated != null)
        onListCreated();
    }
  }

  public List<T> Get()
  {
    if (this.pool.Count > 0)
      return this.pool.Dequeue();
    List<T> objList = new List<T>();
    objList.Capacity = this.listCapacity;
    System.Action onListCreated = this.OnListCreated;
    if (onListCreated == null)
      return objList;
    onListCreated();
    return objList;
  }

  public void Return(List<T> list)
  {
    list.Clear();
    this.pool.Enqueue(list);
  }
}
