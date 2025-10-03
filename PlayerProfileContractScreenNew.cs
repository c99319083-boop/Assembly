// Decompiled with JetBrains decompiler
// Type: PlayerProfileContractScreenNew
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class PlayerProfileContractScreenNew : MonoBehaviour
{
  private PlayerData playerData;

  public void DrawContractTab(PlayerData data)
  {
    this.playerData = data;
    this.transform.Find("OverviewContract").GetComponent<PlayerProfileContractOverviewTab>().DrawContractOverviewTab(this.playerData);
  }

  public string GetSquadStatusText()
  {
    string squadStatusText = (string) null;
    switch (this.playerData.SquadStatus)
    {
      case ePlayerSquadStatus.None:
      case ePlayerSquadStatus.NotNeeded:
        squadStatusText = Translation.GetText("tranreport-fringe-player");
        break;
      case ePlayerSquadStatus.KeyPlayer:
        squadStatusText = Translation.GetText("tranreport-star-player");
        break;
      case ePlayerSquadStatus.FirstTeam:
        squadStatusText = Translation.GetText("tranreport-firstteam-player");
        break;
      case ePlayerSquadStatus.Rotation:
      case ePlayerSquadStatus.Backup:
        squadStatusText = !this.playerData.IsGoalKeeper ? Translation.GetText("tranreport-squad-player") : Translation.GetText("tranreport-backup-keeper");
        break;
      case ePlayerSquadStatus.HotProspect:
        squadStatusText = Translation.GetText("tranreport-prospect-player");
        break;
      case ePlayerSquadStatus.Youngster:
        squadStatusText = Translation.GetText("tranreport-youngster-player");
        break;
    }
    return squadStatusText;
  }
}
