// Decompiled with JetBrains decompiler
// Type: FacilityUnlock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class FacilityUnlock
{
  private const int BaseUnlockCost = 25;
  public int Level;
  public Facility FacilityID;
  public DateTime UnlockDate;

  public FacilityUnlock()
  {
  }

  public FacilityUnlock(int Level, Facility FacilityID, DateTime UnlockDate)
  {
    this.Level = Level;
    this.FacilityID = FacilityID;
    this.UnlockDate = UnlockDate;
  }

  public int GetUnlockCost()
  {
    int num = 25 * ((this.UnlockDate - Game.instance.CurrentDate).Days / 7);
    return num != 0 ? num : 25;
  }
}
