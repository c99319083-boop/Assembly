// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.Search.SearchPlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.Search;

public class SearchPlayerRow : MonoBehaviour, ISortablePlayer, ISearchScreenRow
{
  [SerializeField]
  private SMSeries.UI.PlayerPosition position;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private RatingIcon rating;
  [SerializeField]
  private TMP_Text age;
  [SerializeField]
  private TMP_Text value;
  private int playerId;

  public SearchScreen.ResultType ResultType => SearchScreen.ResultType.Player;

  public bool IsActive => this.gameObject.activeInHierarchy;

  public PlayerSortInfo SortInfo { get; set; }

  public virtual void Populate(PlayerData playerData)
  {
    this.playerId = playerData.Id;
    this.SortInfo = new PlayerSortInfo(playerData);
    this.position.Populate(playerData.FavouredPosition());
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(playerData.CountryData().Code);
    this.playerName.SetText(playerData.Name);
    this.rating.Populate((float) playerData.DisplayRating);
    this.age.SetText("{0}", (float) playerData.Age);
    this.value.SetText(MonetaryHelpers.GetValueText((double) playerData.Value));
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickRow));
    this.gameObject.SetActive(true);
  }

  public void Toggle(bool enable) => this.gameObject.SetActive(enable);

  private void OnClickRow() => ModalController.Instance().ShowPlayerProfileModal(this.playerId);

  Transform ISortablePlayer.get_transform() => this.transform;
}
