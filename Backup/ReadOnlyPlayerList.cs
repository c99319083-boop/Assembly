// Decompiled with JetBrains decompiler
// Type: ReadOnlyPlayerList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ReadOnlyPlayerList(List<PlayerData> list) : ReadOnlyList<PlayerData>(list)
{
  public new bool Contains(PlayerData playerData)
  {
    foreach (PersonData personData in this.list)
    {
      if (personData.Id == playerData.Id)
        return true;
    }
    return false;
  }

  public void AddPlayerIdsTo(List<int> idList)
  {
    foreach (PlayerData playerData in this.list)
      idList.Add(playerData.Id);
  }

  public bool TryGetById(int id, out PlayerData result)
  {
    for (int index = 0; index < this.list.Count; ++index)
    {
      if (this.list[index].Id == id)
      {
        result = this.list[index];
        return true;
      }
    }
    result = (PlayerData) null;
    return false;
  }
}
