// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.International.Squad.SquadInternationalPlayerRow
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
namespace SMSeries.UI.International.Squad;

public class SquadInternationalPlayerRow : MonoBehaviour, ISortablePlayer
{
  public Action<PlayerData> OnRemovePlayer;
  [SerializeField]
  private SMSeries.UI.PlayerPosition position;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private TMP_Text clubName;
  [SerializeField]
  private Image clubImage;
  [SerializeField]
  private RatingIcon rating;
  [SerializeField]
  private TMP_Text playerInfo;
  [SerializeField]
  private TMP_Text age;
  [SerializeField]
  private TMP_Text fitness;
  [SerializeField]
  private MoraleIcon morale;
  [SerializeField]
  private Button removeButton;

  public PlayerSortInfo SortInfo { get; set; }

  public PlayerData PlayerData { get; private set; }

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickPlayerRow));
  }

  public void Populate(PlayerData playerData)
  {
    this.PlayerData = playerData;
    this.position.Populate(playerData.FavouredPosition());
    this.playerName.text = playerData.FullName;
    ImageController.GetInstance().LoadImage((int) playerData.ClubId, this.clubImage, ImageType.Club);
    this.clubName.text = playerData.IsFreeAgent ? Translation.GetText("free-agent") : playerData.ClubData.Name;
    this.rating.Populate((float) playerData.DisplayRating);
    this.age.SetText("{0}", (float) playerData.Age);
    this.playerInfo.SetText(Player.GetPlayerInfoString(playerData, playerData.ClubId));
    this.fitness.SetText("{0}%", (float) playerData.Fitness);
    this.morale.Populate((int) playerData.Morale);
    this.removeButton.onClick.AddListener(new UnityAction(this.OnClickRemovePlayer));
    this.SortInfo = (PlayerSortInfo) new SquadSortInfo(playerData);
    this.gameObject.SetActive(true);
  }

  private void OnClickPlayerRow()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.PlayerData.Id);
  }

  private void OnClickRemovePlayer()
  {
    SquadErrorCode errorCode = InternationalController.Instance.TryRemovePlayerFromTeam(this.PlayerData);
    if (errorCode == SquadErrorCode.OK)
    {
      Action<PlayerData> onRemovePlayer = this.OnRemovePlayer;
      if (onRemovePlayer == null)
        return;
      onRemovePlayer(this.PlayerData);
    }
    else
      Helpers.ShowToast(TranslationHelpers.GetSquadErrorCodeString(errorCode, this.PlayerData));
  }

  Transform ISortablePlayer.get_transform() => this.transform;
}
