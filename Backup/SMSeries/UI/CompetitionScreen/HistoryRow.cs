// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.HistoryRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.CompetitionScreen;

public class HistoryRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text honourDate;
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private TMP_Text teamName;
  private short teamID;

  public void Populate(short year, short teamID, GameMode gameMode)
  {
    this.teamID = teamID;
    this.honourDate.SetText("{0}", (float) year);
    if (gameMode == GameMode.Club)
    {
      this.teamName.SetText(Game.clubData(teamID).Name);
      ImageController.GetInstance().LoadImage((int) teamID, this.teamImage, ImageType.Club);
      this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickClubHistoryRow));
    }
    else
    {
      InternationalTeam internationalTeam;
      if (Game.TryGetInternationalTeam((int) teamID, out internationalTeam))
      {
        this.teamName.SetText(internationalTeam.Name);
        ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.teamImage);
        this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickInternationalHistoryRow));
      }
      else
        this.teamName.SetText("-");
    }
    this.gameObject.SetActive(true);
  }

  private void OnClickClubHistoryRow()
  {
    ModalController.Instance().ShowOppositionClubModal((int) this.teamID);
  }

  private void OnClickInternationalHistoryRow()
  {
    ModalController.Instance().ShowInternationalTeamModal(Game.GetInternationalTeam((int) this.teamID));
  }
}
