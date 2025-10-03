// Decompiled with JetBrains decompiler
// Type: InternationalPlayerTeamCohesion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class InternationalPlayerTeamCohesion : PlayerTeamCohesion
{
  public override int Total
  {
    get
    {
      double num = (double) this.RGYBAmount + (double) this.MatchAmount + (double) this.TrainingAmount + (double) this.BoostAmount;
      UnlockedManagerTraitData trait;
      if (ManagerTraitsController.Instance.TryGetTrait(TraitId.DressingRoomHarmony, out trait))
        num = (double) Helpers.ApplyPercentageModifier((float) num, trait.CurrentLevelData.AffectAmount);
      return Math.Min((int) num, 100);
    }
  }

  public void Set(PlayerData playerData)
  {
    this.RGYBAmount = (float) PlayerTeamCohesion.PercentageDistribution.RGYB;
    this.TrainingAmount = 0.0f;
    PlayerStatusInfo playerStatusInfo;
    if (Game.instance.CurrentManagedClub.PlayerStatus.TryGetValue(playerData.Id, out playerStatusInfo))
    {
      this.MatchAmount = playerStatusInfo.Cohesion.MatchAmount;
    }
    else
    {
      float num;
      switch (playerData.SquadStatus)
      {
        case ePlayerSquadStatus.KeyPlayer:
        case ePlayerSquadStatus.FirstTeam:
          num = (float) PlayerTeamCohesion.PercentageDistribution.Match;
          break;
        case ePlayerSquadStatus.Rotation:
          num = (float) PlayerTeamCohesion.PercentageDistribution.Match * 0.5f;
          break;
        case ePlayerSquadStatus.Backup:
          num = (float) PlayerTeamCohesion.PercentageDistribution.Match * 0.25f;
          break;
        default:
          num = 0.0f;
          break;
      }
      this.MatchAmount = num;
    }
  }
}
