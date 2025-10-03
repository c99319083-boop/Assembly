// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.ShortList.ShortListRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.ShortList;

public class ShortListRow : MonoBehaviour
{
  [SerializeField]
  private SMSeries.UI.PlayerPosition playerPosition;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private TMP_Text age;
  [SerializeField]
  private RatingIcon rating;
  [SerializeField]
  private TMP_Text value;
  [SerializeField]
  private Button removeFromShortlist;
  private PlayerData playerData;

  public int PlayerId => this.playerData.Id;

  private void OnEnable()
  {
    ManagedClub.OnPlayerRemovedFromShortList += new Action<int>(this.OnPlayerRemovedFromShortList);
  }

  private void OnDisable()
  {
    ManagedClub.OnPlayerRemovedFromShortList -= new Action<int>(this.OnPlayerRemovedFromShortList);
  }

  private void OnPlayerRemovedFromShortList(int playerId)
  {
    if (playerId != this.PlayerId)
      return;
    this.OnClickRemove();
  }

  public void Populate(PlayerData playerData)
  {
    this.playerData = playerData;
    this.playerPosition.Populate(playerData.FavouredPosition());
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(playerData.CountryData().Code);
    this.playerName.SetText(playerData.FullName);
    this.teamName.SetText(playerData.IsFreeAgent ? Translation.GetText("free-agent") : playerData.ClubData.Name);
    this.age.SetText(playerData.Age.ToString());
    this.rating.Populate((float) playerData.DisplayRating);
    this.value.SetText(MonetaryHelpers.GetValueText((double) playerData.Value));
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickRow));
    this.removeFromShortlist.onClick.AddListener(new UnityAction(this.OnClickRemove));
    this.gameObject.SetActive(true);
  }

  private void OnClickRow()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.playerData.Id);
  }

  private void OnClickRemove() => this.playerData.RemoveFromShortList();
}
