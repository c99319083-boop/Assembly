// Decompiled with JetBrains decompiler
// Type: PlayerTeamCohesion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PlayerTeamCohesion
{
  public const float DailyBoostReduction = -0.14f;
  public static readonly (int RGYB, int Match, int Training) PercentageDistribution = (60, 20, 20);
  public static readonly Dictionary<RGYBCompatibility, int> RGYBCompatibilityBaseValue = new Dictionary<RGYBCompatibility, int>()
  {
    {
      RGYBCompatibility.High,
      60
    },
    {
      RGYBCompatibility.Medium,
      50
    },
    {
      RGYBCompatibility.Low,
      40
    }
  };
  public static readonly Dictionary<ePlayerSquadStatus, int> InitBaseValue = new Dictionary<ePlayerSquadStatus, int>()
  {
    {
      ePlayerSquadStatus.KeyPlayer,
      100
    },
    {
      ePlayerSquadStatus.FirstTeam,
      80 /*0x50*/
    },
    {
      ePlayerSquadStatus.Rotation,
      70
    },
    {
      ePlayerSquadStatus.HotProspect,
      60
    },
    {
      ePlayerSquadStatus.Youngster,
      60
    },
    {
      ePlayerSquadStatus.Backup,
      60
    },
    {
      ePlayerSquadStatus.NotNeeded,
      50
    },
    {
      ePlayerSquadStatus.None,
      50
    }
  };
  public static readonly Dictionary<RGYBCompatibility, int> InitBaseValueRGYBCompatibilityPenalty = new Dictionary<RGYBCompatibility, int>()
  {
    {
      RGYBCompatibility.High,
      0
    },
    {
      RGYBCompatibility.Medium,
      -10
    },
    {
      RGYBCompatibility.Low,
      -20
    }
  };
  private const float MatchWeeklyIncreaseFullMatch = 4f;
  private const float MatchWeeklyDecreaseNoMatch = -1f;

  public virtual int Total
  {
    get
    {
      double num = (double) this.RGYBAmount + (double) this.MatchAmount + (double) this.TrainingAmount;
      UnlockedManagerTraitData trait;
      if (ManagerTraitsController.Instance.TryGetTrait(TraitId.DressingRoomHarmony, out trait))
        num = (double) Helpers.ApplyPercentageModifier((float) num, trait.CurrentLevelData.AffectAmount);
      return Math.Min((int) num, 100);
    }
  }

  public int ProjectedTotal(float projectedCohesionIncrease)
  {
    double num = (double) this.RGYBAmount + (double) this.MatchAmount + (double) projectedCohesionIncrease;
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(TraitId.DressingRoomHarmony, out trait))
      num = (double) Helpers.ApplyPercentageModifier((float) num, trait.CurrentLevelData.AffectAmount);
    return Math.Min((int) num, 100);
  }

  public float RGYBAmount { get; set; }

  public float MatchAmount { get; set; }

  public float TrainingAmount { get; set; }

  public float BoostAmount { get; set; }

  public float ManagerAmount
  {
    get
    {
      UnlockedManagerTraitData trait;
      return ManagerTraitsController.Instance.TryGetTrait(TraitId.DressingRoomHarmony, out trait) ? trait.CurrentLevelData.AffectAmount * 100f : 0.0f;
    }
  }

  public void AlterBoostAmount(float amount)
  {
    this.BoostAmount = MathSM.Clamp<float>(this.BoostAmount + amount, 0.0f, 100f);
  }

  public void AlterTrainingCohesion(float amount)
  {
    this.TrainingAmount = MathSM.Clamp<float>(this.TrainingAmount + amount, 0.0f, (float) PlayerTeamCohesion.PercentageDistribution.Training);
  }

  public void AlterTacticsCohesion(float amount)
  {
    this.MatchAmount = MathSM.Clamp<float>(this.MatchAmount + amount, 0.0f, (float) PlayerTeamCohesion.PercentageDistribution.Match);
  }

  public void AlterMatchCohesionWeekly(PlayerData playerData)
  {
    DateTime sinceDate = Game.instance.CurrentDate.AddDays(-7.0);
    int num = Game.instance.CurrentManagedClub.PerformanceManager.RecentMinutesPlayed(playerData.Id, sinceDate, false);
    if (num >= 45)
    {
      this.MatchAmount = MathSM.Clamp<float>(this.MatchAmount + 4f, 0.0f, (float) PlayerTeamCohesion.PercentageDistribution.Match);
    }
    else
    {
      if (num != 0)
        return;
      this.MatchAmount = MathSM.Clamp<float>(this.MatchAmount - 1f, 0.0f, (float) PlayerTeamCohesion.PercentageDistribution.Match);
    }
  }

  public void SetStartingCohesion(PlayerData playerData)
  {
    ePlayerSquadStatus squadStatus = playerData.SquadStatus;
    RGYBCompatibility compatibilityWithCurrentClub = RGYBCodeHelpers.GetPlayerCompatibilityWithCurrentClub(playerData);
    this.RGYBAmount = (float) PlayerTeamCohesion.RGYBCompatibilityBaseValue[compatibilityWithCurrentClub];
    float num = (float) (PlayerTeamCohesion.InitBaseValue[squadStatus] - PlayerTeamCohesion.InitBaseValueRGYBCompatibilityPenalty[compatibilityWithCurrentClub]) - this.RGYBAmount;
    if ((double) num <= 0.0)
      return;
    this.MatchAmount = (float) Math.Min((int) ((double) num / 2.0), PlayerTeamCohesion.PercentageDistribution.Match);
    float val1 = num - this.MatchAmount;
    if ((double) val1 <= 0.0)
      return;
    this.TrainingAmount = Math.Min(val1, (float) PlayerTeamCohesion.PercentageDistribution.Training);
  }

  public void SetTransferCohesion(PlayerData playerData)
  {
    RGYBCompatibility compatibilityWithCurrentClub = RGYBCodeHelpers.GetPlayerCompatibilityWithCurrentClub(playerData);
    this.RGYBAmount = (float) PlayerTeamCohesion.RGYBCompatibilityBaseValue[compatibilityWithCurrentClub];
    this.MatchAmount = 0.0f;
    this.TrainingAmount = 0.0f;
  }
}
