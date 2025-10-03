// Decompiled with JetBrains decompiler
// Type: ManagerXPUpdate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
internal class ManagerXPUpdate
{
  internal int XPBeforeReward { get; private set; }

  internal int LevelBeforeReward { get; private set; }

  internal int XPAfterReward { get; private set; }

  internal int LevelAfterReward { get; private set; }

  internal bool HasLevelledUp { get; private set; }

  public void SetNewLevel(int level)
  {
    this.LevelBeforeReward = level - 1;
    this.LevelAfterReward = level;
  }

  public void ProcessReward(int matchXPReward)
  {
    this.Init();
    CustomerDataController.Instance.UpdateXP(matchXPReward);
    this.XPAfterReward = this.XPBeforeReward + matchXPReward;
    CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ManagerXP = this.XPAfterReward;
    if (this.XPAfterReward < UserManagerProfileController.GetLevel(CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel).NextLevelXPRequired)
      return;
    this.LevelAfterReward = this.LevelBeforeReward + 1;
    this.HasLevelledUp = true;
  }

  private void Init()
  {
    this.XPBeforeReward = UserManagerProfileController.GetUserManagerProfileCurrent().ManagerXP;
    this.LevelBeforeReward = CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel;
    this.XPAfterReward = this.XPBeforeReward;
    this.LevelAfterReward = this.LevelBeforeReward;
    this.HasLevelledUp = false;
  }
}
