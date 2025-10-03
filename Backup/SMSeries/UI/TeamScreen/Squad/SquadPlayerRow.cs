// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Squad.SquadPlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TeamScreen.Squad;

public abstract class SquadPlayerRow : MonoBehaviour, ISortablePlayer
{
  [SerializeField]
  private SMSeries.UI.PlayerPosition position;
  [SerializeField]
  private TMP_Text playerNumber;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private TMP_Text playerName;

  public PlayerData PlayerData { get; private set; }

  public PlayerSortInfo SortInfo { get; set; }

  public TeamStatus TeamStatus { get; private set; }

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickPlayerRow));
  }

  protected virtual void OnEnable()
  {
    SquadNumberModal.OnConfirmSquadNumberChanges += new System.Action(this.OnSquadNumberChanged);
  }

  protected virtual void OnDisable()
  {
    SquadNumberModal.OnConfirmSquadNumberChanges -= new System.Action(this.OnSquadNumberChanged);
  }

  private void OnSquadNumberChanged()
  {
    this.playerNumber.SetText(this.PlayerData.SquadNo > (byte) 0 ? this.PlayerData.SquadNo.ToString() : "-");
  }

  public virtual void Populate(PlayerData playerData, int clubID)
  {
    this.PlayerData = playerData;
    this.position.Populate(playerData.FavouredPosition());
    this.playerNumber.SetText(playerData.SquadNo > (byte) 0 ? playerData.SquadNo.ToString() : "-");
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(playerData.CountryData().Code);
    this.playerName.SetText(playerData.FullName);
    this.SortInfo = (PlayerSortInfo) new SquadSortInfo(playerData);
    this.TeamStatus = playerData.GetTeamStatus(clubID);
  }

  private void OnClickPlayerRow()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.PlayerData.Id);
  }

  public bool IsValidPlayer(int clubID)
  {
    return (this.TeamStatus == TeamStatus.LoanedOut ? 0 : ((int) this.PlayerData.ClubId != clubID ? 1 : 0)) == 0;
  }

  public void OnToggleTeamSelection(TeamStatus teamStatus)
  {
    this.gameObject.SetActive(this.TeamStatus == teamStatus);
  }

  public virtual void ValidateTeamStatus(int clubID, TeamStatus teamStatus)
  {
    this.TeamStatus = this.PlayerData.GetTeamStatus(clubID);
    this.OnToggleTeamSelection(teamStatus);
  }

  Transform ISortablePlayer.get_transform() => this.transform;
}
