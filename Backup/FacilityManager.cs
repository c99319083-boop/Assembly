// Decompiled with JetBrains decompiler
// Type: FacilityManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class FacilityManager
{
  public bool FacilityUnlockInProgress { get; set; }

  public List<FacilityUnlock> FacilityUnlocksInProgress { get; set; }

  public Dictionary<int, Facility> FacilityBlobs { get; set; }

  public FacilityUnlock RewardAdUnlock { get; set; } = new FacilityUnlock();

  public FacilityManager()
  {
    this.FacilityUnlockInProgress = false;
    this.FacilityUnlocksInProgress = new List<FacilityUnlock>();
    this.FacilityBlobs = new Dictionary<int, Facility>();
    if (this.RewardAdUnlock != null)
      return;
    this.RewardAdUnlock = new FacilityUnlock();
  }

  public FacilityUnlock GetUnlock(Facility facilityID)
  {
    for (int index = 0; index < this.FacilityUnlocksInProgress.Count; ++index)
    {
      if (this.FacilityUnlocksInProgress[index].FacilityID == facilityID)
        return this.FacilityUnlocksInProgress[index];
    }
    return (FacilityUnlock) null;
  }

  public void UpdateUnlockTimeFromRewardAd()
  {
    if (this.RewardAdUnlock == null || (this.RewardAdUnlock.UnlockDate - Game.instance.CurrentDate).Days > 0)
      return;
    CrashReportLogging.LogToConsole("Unlocking facility with reward ad. Facility ID: " + this.RewardAdUnlock.FacilityID.ToString());
    Facilities.UpgradeFacility(this.RewardAdUnlock.FacilityID);
  }

  public void Update(FacilityLevel facilityLevel, Facility facilityId)
  {
    FacilityUnlock facilityUnlock = new FacilityUnlock((int) facilityLevel.Level, facilityId, Game.instance.CurrentDate.AddDays((double) facilityLevel.GetDaysToComplete()));
    this.FacilityUnlockInProgress = true;
    this.FacilityUnlocksInProgress.Add(facilityUnlock);
    this.RewardAdUnlock = facilityUnlock;
  }
}
