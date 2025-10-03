// Decompiled with JetBrains decompiler
// Type: ManagerHiringScheduler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ManagerHiringScheduler
{
  public List<ClubHiring> ClubsLookingForManager = new List<ClubHiring>();

  public void Run()
  {
    for (int index = 0; index < this.ClubsLookingForManager.Count; ++index)
      this.ClubsLookingForManager[index].ProcessSearch();
  }

  public void AddClubLookingForManager(short clubId)
  {
    bool flag = false;
    for (int index = this.ClubsLookingForManager.Count - 1; index >= 0; --index)
    {
      if ((int) this.ClubsLookingForManager[index].ClubId == (int) clubId)
      {
        flag = true;
        break;
      }
    }
    if (flag)
      return;
    this.ClubsLookingForManager.Add(new ClubHiring(clubId));
  }

  public void RemoveClubLookingForManager(short clubId)
  {
    for (int index = this.ClubsLookingForManager.Count - 1; index >= 0; --index)
    {
      if ((int) this.ClubsLookingForManager[index].ClubId == (int) clubId)
      {
        this.ClubsLookingForManager.RemoveAt(index);
        break;
      }
    }
  }

  public ClubHiring GetClubHiring(short clubId)
  {
    return this.ClubsLookingForManager.Where<ClubHiring>((Func<ClubHiring, bool>) (x => (int) x.ClubId == (int) clubId)).FirstOrDefault<ClubHiring>();
  }
}
