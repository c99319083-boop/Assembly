// Decompiled with JetBrains decompiler
// Type: ManagerXPController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
internal class ManagerXPController
{
  internal ManagerXPUpdate ManagerXPUpdate { get; private set; } = new ManagerXPUpdate();

  internal MatchXPReward MatchXPReward { get; private set; }

  internal bool ShouldShowXPModal { get; private set; }

  internal void UpdateManagerXP(Fixture fixture)
  {
    if (App.instance.DEBUG_TOOLS_PROCESSING || CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel >= 500)
      return;
    this.MatchXPReward = new MatchXPReward(fixture);
    this.MatchXPReward.CalculateXP();
    this.ManagerXPUpdate.ProcessReward(this.MatchXPReward.Total);
    this.ShouldShowXPModal = this.ManagerXPUpdate.LevelAfterReward <= 500;
  }

  internal void ShowXPModal()
  {
    ModalController.Instance().ShowXPModal();
    this.ShouldShowXPModal = false;
  }
}
