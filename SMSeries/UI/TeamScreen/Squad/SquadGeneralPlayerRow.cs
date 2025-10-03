// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Squad.SquadGeneralPlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Squad;

public class SquadGeneralPlayerRow : SquadPlayerRow
{
  [SerializeField]
  private RatingIcon rating;
  [SerializeField]
  private PlayerPotential potential;
  [SerializeField]
  private TMP_Text playerInfo;
  [SerializeField]
  private TMP_Text age;
  [SerializeField]
  private TMP_Text playerValue;
  [SerializeField]
  private TMP_Text fitness;
  [SerializeField]
  private MoraleIcon morale;
  [SerializeField]
  private ChemistryIcon chemistry;
  [SerializeField]
  private bool hidePotential;

  protected override void OnEnable()
  {
    base.OnEnable();
    AdMobController.OnGiveBoostCallback += new Action<int>(this.OnPlayerBoosted);
    PlayerData.OnPlayerBoosted += new Action<int>(this.OnPlayerBoosted);
    PlayerProfileBase.OnPlayerUpdated += new Action<PlayerData>(this.OnPlayerProfileUpdate);
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    AdMobController.OnGiveBoostCallback -= new Action<int>(this.OnPlayerBoosted);
    PlayerData.OnPlayerBoosted -= new Action<int>(this.OnPlayerBoosted);
    PlayerProfileBase.OnPlayerUpdated -= new Action<PlayerData>(this.OnPlayerProfileUpdate);
  }

  public override void Populate(PlayerData playerData, int clubID)
  {
    base.Populate(playerData, clubID);
    this.rating.Populate((float) playerData.DisplayRating);
    if (this.hidePotential)
      this.potential.transform.GetAncestor(2).gameObject.SetActive(false);
    else
      this.potential.Populate(playerData);
    this.age.SetText("{0}", (float) playerData.Age);
    this.playerValue.SetText(MonetaryHelpers.GetValueText((double) playerData.Value));
    this.playerInfo.SetText(Player.GetPlayerInfoString(playerData, playerData.ClubId));
    this.PopulateStatusInfo();
  }

  private void OnPlayerProfileUpdate(PlayerData playerData)
  {
    if (this.PlayerData.Id != playerData.Id)
      return;
    this.playerInfo.SetText(Player.GetPlayerInfoString(this.PlayerData, this.PlayerData.ClubId));
  }

  private void PopulateStatusInfo()
  {
    this.fitness.SetText("{0}%", (float) this.PlayerData.Fitness);
    this.fitness.color = App.instance.getColourForFitnessText((float) this.PlayerData.Fitness);
    this.morale.Populate((int) this.PlayerData.Morale);
    this.chemistry.Populate(this.PlayerData.StatusInfo != null ? this.PlayerData.TeamCohesion.Total : 0);
  }

  private void OnPlayerBoosted(int playerID)
  {
    if (this.PlayerData.Id != playerID)
      return;
    this.PopulateStatusInfo();
  }

  public override void ValidateTeamStatus(int clubID, TeamStatus teamStatus)
  {
    this.playerInfo.SetText(Player.GetPlayerInfoString(this.PlayerData, this.PlayerData.ClubId));
    base.ValidateTeamStatus(clubID, teamStatus);
  }
}
