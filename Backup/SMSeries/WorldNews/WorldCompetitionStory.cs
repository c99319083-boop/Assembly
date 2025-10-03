// Decompiled with JetBrains decompiler
// Type: SMSeries.WorldNews.WorldCompetitionStory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.WorldNews;

public class WorldCompetitionStory : MonoBehaviour
{
  private Message message;
  private short winnerID = -1;
  private CompetitionID competitionID = CompetitionID.None;
  private eCompetitionType competitionType = eCompetitionType.None;
  private eLeagueDataId leagueID = eLeagueDataId.NoLeague;

  public void Draw(Message message)
  {
    this.message = message;
    this.transform.Find("Headline/Text").GetComponent<TextMeshProUGUI>().text = message.title.ToUpper();
    char[] separator = new char[2]{ '\r', '\n' };
    string[] strArray = message.Text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
    this.transform.Find("Compinfo/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = string.Join(" ", strArray);
    this.transform.Find("Headline/Date").GetComponent<TextMeshProUGUI>().text = TimeDateHelpers.FormatShortDateForVersion(message.Date);
    this.SetValues();
    Image component = this.transform.Find("LeftContainer/TrophyImage/TeamImage").GetComponent<Image>();
    if (message.TemplateID == MessageId.Not_In_CWC_Draw || message.TemplateID == MessageId.Not_In_CWC_Final || message.TemplateID == MessageId.Not_In_CWC_Schedule || message.TemplateID == MessageId.Not_In_CWC_Semi_Final)
    {
      this.competitionID = CompetitionID.ClubWorldCup;
      ImageController.GetInstance().LoadImage(7, component, ImageType.ContiComp);
    }
    else
    {
      if (message.SubType == MessageSubType.Competition)
      {
        if (this.competitionID == CompetitionID.None)
          this.competitionID = message.Match == null ? (CompetitionID) message.SponsorId : message.Match.CompetitionId;
        ImageController.GetInstance().LoadImage((int) this.competitionID, component, ImageType.ContiComp);
        component.color = Helpers.HexToColour("FFFFFF");
        this.transform.Find("LeftContainer/TrophyImage/Trophy").gameObject.SetActive(false);
        return;
      }
      if (this.winnerID > (short) -1)
        ImageController.GetInstance().LoadImage((int) this.winnerID, component, ImageType.Club);
      component.gameObject.SetActive(true);
    }
    if (this.leagueID != eLeagueDataId.NoLeague)
      this.PopulateLeagueImage(this.leagueID);
    else
      this.PopulateTrophyImage(this.competitionID, this.competitionType);
  }

  private void SetValues()
  {
    if (this.message.Club.ClubId > (short) -1)
      this.winnerID = this.message.Club.ClubId;
    if (this.message.Club.CompetitionID != CompetitionID.None)
      this.competitionID = this.message.Club.CompetitionID;
    if (this.message.Club.CompetitionType != eCompetitionType.None)
      this.competitionType = this.message.Club.CompetitionType;
    if (this.message.Club.LeagueID != eLeagueDataId.NoLeague && this.message.Club.LeagueID > ~eLeagueDataId.NoLeague)
      this.leagueID = this.message.Club.LeagueID;
    if (this.message.Match == null || this.message.SubType != MessageSubType.Match || this.message.Match.FixtureMessage == null)
      return;
    this.competitionID = this.message.Match.FixtureMessage.competitionid;
    this.competitionType = this.message.Match.FixtureMessage.competitiontype;
    this.SetWinnerID();
  }

  private void SetWinnerID()
  {
    this.winnerID = (int) this.message.Match.FixtureMessage.homeScore <= (int) this.message.Match.FixtureMessage.awayScore ? ((int) this.message.Match.FixtureMessage.awayScore <= (int) this.message.Match.FixtureMessage.homeScore ? ((int) this.message.Match.FixtureMessage.homePenalties <= (int) this.message.Match.FixtureMessage.awayPenalties ? this.message.Match.FixtureMessage.awayClubId : this.message.Match.FixtureMessage.homeClubId) : this.message.Match.FixtureMessage.awayClubId) : this.message.Match.FixtureMessage.homeClubId;
    if (this.winnerID != (short) -1)
      return;
    this.winnerID = Game.GetCurrentUserClubID();
  }

  private void PopulateTrophyImage(CompetitionID competitionID, eCompetitionType competitionType)
  {
    Image component = this.transform.Find("LeftContainer/TrophyImage/Trophy").GetComponent<Image>();
    component.gameObject.SetActive(competitionID != CompetitionID.None);
    if (competitionID == CompetitionID.None)
      return;
    Helpers.LoadCompetitionImage(competitionType, competitionID, component);
  }

  private void PopulateLeagueImage(eLeagueDataId leagueDataId)
  {
    Image component = this.transform.Find("LeftContainer/TrophyImage/Trophy").GetComponent<Image>();
    component.gameObject.SetActive(leagueDataId != eLeagueDataId.NoLeague);
    if (leagueDataId == eLeagueDataId.NoLeague)
      return;
    ImageController.GetInstance().LoadImage((int) leagueDataId, component, ImageType.League);
  }
}
