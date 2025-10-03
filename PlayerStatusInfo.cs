// Decompiled with JetBrains decompiler
// Type: PlayerStatusInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PlayerStatusInfo
{
  public byte shirtNum { get; set; }

  public byte Fitness { get; set; } = 100;

  public byte moraleBoost { get; set; }

  public DateTime moraleBoostDate { get; set; } = DateTime.MinValue;

  public bool AbsentFromSquad { get; set; }

  public bool firstTeam { get; set; }

  public bool RetirementWarned { get; set; }

  public DateTime lastBidDate { get; set; } = DateTime.MinValue;

  public bool IsInstantPurchase { get; set; }

  public virtual PlayerTeamCohesion Cohesion { get; set; } = new PlayerTeamCohesion();

  public PlayerConcernsManagedClub Concerns { get; set; } = new PlayerConcernsManagedClub();

  public ePlayerSquadStatus ExpectedSquadStatus { get; set; }

  public DateTime LastEventDate { get; set; } = DateTime.MinValue;

  public byte PreTrainingFitness { get; set; }

  public int PreTrainingCohesion { get; set; }

  public double PreTrainingRating { get; set; }

  public static void Init(
    Dictionary<int, PlayerStatusInfo> playerStatus,
    PlayerData playerData,
    byte shirtnum,
    bool isTransfer)
  {
    if (shirtnum == (byte) 0)
    {
      shirtnum = (byte) 1;
      foreach (int key in playerStatus.Keys)
      {
        if ((int) playerStatus[key].shirtNum > (int) shirtnum)
          shirtnum = playerStatus[key].shirtNum;
      }
    }
    int id = playerData.Id;
    if (!playerStatus.ContainsKey(id))
      playerStatus.Add(playerData.Id, new PlayerStatusInfo());
    playerStatus[id].InitPlayer(playerData, shirtnum, isTransfer);
  }

  private void InitPlayer(PlayerData playerData, byte ShirtNum, bool isTransfer)
  {
    this.shirtNum = ShirtNum;
    this.Fitness = playerData.CalcFitness();
    if (Game.instance.CurrentDate == Game.instance.StartDate)
      this.Fitness -= (byte) 10;
    if (isTransfer)
    {
      this.Cohesion.SetTransferCohesion(playerData);
    }
    else
    {
      if (UI.GetInstance().instantMatchMode)
        return;
      this.Cohesion.SetStartingCohesion(playerData);
    }
  }
}
