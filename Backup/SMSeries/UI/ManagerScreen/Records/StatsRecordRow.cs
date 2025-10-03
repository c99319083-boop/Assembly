// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Records.StatsRecordRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Records;

public class StatsRecordRow : MonoBehaviour
{
  [Header("Info")]
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private TMP_Text season;
  [SerializeField]
  private TMP_Text teamName;
  [Header("Stats")]
  [SerializeField]
  private TMP_Text wins;
  [SerializeField]
  private TMP_Text draws;
  [SerializeField]
  private TMP_Text losses;
  [SerializeField]
  private TMP_Text winPercentage;
  [SerializeField]
  private TMP_Text trophies;

  public void PopulateClub(short clubID, string seasonID, SeasonHistory seasonHistory)
  {
    Club club = Game.clubData(clubID);
    this.teamName.SetText(club.Name);
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(club.Country.Code);
    this.Populate(clubID, seasonID, seasonHistory);
  }

  public void PopulateInternational(short teamID, string seasonID, SeasonHistory seasonHistory)
  {
    InternationalTeam internationalTeam = Game.GetInternationalTeam((int) teamID);
    this.teamName.SetText(internationalTeam.Name);
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.nationality);
    this.Populate(teamID, seasonID, seasonHistory);
  }

  private void Populate(short teamID, string seasonID, SeasonHistory seasonHistory)
  {
    this.season.SetText(seasonID);
    this.wins.SetText("{0}", (float) seasonHistory.Wins);
    this.draws.SetText("{0}", (float) seasonHistory.Draws);
    this.losses.SetText("{0}", (float) seasonHistory.Loses);
    this.winPercentage.SetText(seasonHistory.WinPercentage.ToString("0") + "%");
    this.trophies.SetText("{0}", (float) Game.instance.ManagedClubProfile.GetSeasonTrophyCount(teamID, seasonID));
    this.gameObject.SetActive(true);
  }
}
