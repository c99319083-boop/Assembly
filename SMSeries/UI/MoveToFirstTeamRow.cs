// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MoveToFirstTeamRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class MoveToFirstTeamRow : MonoBehaviour, ISortablePlayer
{
  public static Action<int> OnSelectMoveToFirstTeamButton;
  [SerializeField]
  private PlayerPosition position;
  [SerializeField]
  private TMP_Text playerNumber;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private RatingIcon playerRating;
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
  private Button moveToFirstTeamButton;

  public PlayerData PlayerData { get; private set; }

  public PlayerSortInfo SortInfo { get; set; }

  public void Populate(PlayerData playerData)
  {
    this.PlayerData = playerData;
    this.PopulateBasicInfo();
    this.PopulateStatusInfo();
    this.SortInfo = (PlayerSortInfo) new SquadSortInfo(playerData);
    this.moveToFirstTeamButton.onClick.AddListener(new UnityAction(this.OnClickMoveToFirstTeam));
  }

  private void PopulateBasicInfo()
  {
    this.position.Populate(this.PlayerData.FavouredPosition());
    this.playerNumber.SetText(this.PlayerData.SquadNo.ToString());
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(this.PlayerData.CountryData().Code);
    this.playerName.SetText(this.PlayerData.FullName);
    this.playerRating.Populate((float) this.PlayerData.DisplayRating);
    this.age.SetText("{0}", (float) this.PlayerData.Age);
    this.playerValue.SetText(MonetaryHelpers.GetValueText((double) this.PlayerData.Value));
  }

  private void PopulateStatusInfo()
  {
    this.fitness.SetText("{0}%", (float) this.PlayerData.Fitness);
    this.fitness.color = App.instance.getColourForFitnessText((float) this.PlayerData.Fitness);
    this.morale.Populate((int) this.PlayerData.Morale);
    this.chemistry.Populate(this.PlayerData.StatusInfo != null ? this.PlayerData.TeamCohesion.Total : 0);
  }

  public void OnClickMoveToFirstTeam()
  {
    Action<int> toFirstTeamButton = MoveToFirstTeamRow.OnSelectMoveToFirstTeamButton;
    if (toFirstTeamButton == null)
      return;
    toFirstTeamButton(this.PlayerData.Id);
  }

  Transform ISortablePlayer.get_transform() => this.transform;
}
