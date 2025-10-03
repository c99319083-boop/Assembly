// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.Search.SearchClubRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.Search;

public class SearchClubRow : MonoBehaviour, ISearchScreenRow
{
  [SerializeField]
  private TMP_Text clubName;
  [SerializeField]
  private Image clubImage;
  [SerializeField]
  private TMP_Text leagueName;
  [SerializeField]
  private Image leagueImage;
  private int clubId;

  public SearchScreen.ResultType ResultType => SearchScreen.ResultType.Club;

  public bool IsActive => this.gameObject.activeInHierarchy;

  public void Populate(Club club)
  {
    this.clubId = (int) club.ID;
    this.clubName.SetText(club.Name);
    ImageController.GetInstance().LoadImage((int) club.ID, this.clubImage, ImageType.Club);
    this.leagueName.SetText(club.League.Name);
    ImageController.GetInstance().LoadImage((int) club.LeagueID, this.leagueImage, ImageType.League);
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickRow));
    this.gameObject.SetActive(true);
  }

  public void Toggle(bool enable) => this.gameObject.SetActive(enable);

  private void OnClickRow() => ModalController.Instance().ShowOppositionClubModal(this.clubId);
}
