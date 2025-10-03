// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.Search.SearchInternationalRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.Search;

public class SearchInternationalRow : MonoBehaviour, ISearchScreenRow
{
  [SerializeField]
  private TMP_Text clubName;
  [SerializeField]
  private Image clubImage;
  private InternationalTeam internationalTeam;

  public SearchScreen.ResultType ResultType => SearchScreen.ResultType.International;

  public bool IsActive => this.gameObject.activeInHierarchy;

  public void Populate(InternationalTeam internationalTeam)
  {
    this.internationalTeam = internationalTeam;
    this.clubName.SetText(internationalTeam.Name);
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.clubImage);
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickRow));
    this.gameObject.SetActive(true);
  }

  public void Toggle(bool enable) => this.gameObject.SetActive(enable);

  private void OnClickRow()
  {
    ModalController.Instance().ShowInternationalTeamModal(this.internationalTeam);
  }
}
