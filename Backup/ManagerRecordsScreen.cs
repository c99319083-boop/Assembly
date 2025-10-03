// Decompiled with JetBrains decompiler
// Type: ManagerRecordsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ManagerRecordsScreen : MonoBehaviour
{
  private InternationalTeam managedInternationalTeam;

  private void OnEnable() => this.DrawRecords();

  private void DrawRecords()
  {
    this.PopulateRecordAttendance();
    this.PopulateRecordWin();
    this.PopulateRecordLoss();
    if (global::UI.IsClubMode)
    {
      this.PopulateRecordSigning();
      this.PopulateRecordSigningReceived();
    }
    else
    {
      this.managedInternationalTeam = Game.instance.CurrentManagedInternationalTeam;
      this.PopulateRecordInternationalAppearances();
      this.PopulateRecordInternationalGoals();
    }
    this.PopulateWinningStreak();
    this.PopulateUnbeatenStreak();
  }

  private void PopulateRecordAttendance()
  {
    Transform transform = this.transform.Find("TopPanel/Record3");
    transform.Find("RecordHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("record-attendance");
    if (global::UI.GetInstance().CurrentTeamProfile.RecordAttendanceID == -1)
      return;
    Image component = transform.Find("ImageContainer/TeamImage").GetComponent<Image>();
    transform.Find("RecordValue/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = Util.NumberFormatter((float) global::UI.GetInstance().CurrentTeamProfile.RecordAttendance);
    ImageController.GetInstance().LoadImage(global::UI.GetInstance().CurrentTeamProfile.RecordAttendanceID, component, ImageType.Club);
  }

  private void PopulateRecordWin()
  {
    Transform transform = this.transform.Find("TopPanel/Record1");
    transform.Find("RecordHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("record-win");
    if (global::UI.GetInstance().CurrentTeamProfile.RecordWinOppositionID == (short) -1)
      return;
    Image component = transform.Find("ImageContainer/TeamImage").GetComponent<Image>();
    int[] recordWinScore = global::UI.GetInstance().CurrentTeamProfile.RecordWinScore;
    string str = $"{recordWinScore[0].ToString()} - {recordWinScore[1].ToString()}";
    transform.Find("RecordValue/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = str;
    short recordWinOppositionId = global::UI.GetInstance().CurrentTeamProfile.RecordWinOppositionID;
    if (global::UI.Mode == GameMode.Club)
    {
      transform.Find("TeamName/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = Club.GetName(recordWinOppositionId);
      ImageController.GetInstance().LoadImage((int) recordWinOppositionId, component, ImageType.Club);
    }
    else
    {
      transform.Find("TeamName/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = Game.GetInternationalTeam((int) recordWinOppositionId).Name;
      ImageController.GetInstance().LoadInternationalTeamImage(Game.GetInternationalTeam((int) recordWinOppositionId), component);
    }
  }

  private void PopulateRecordLoss()
  {
    Transform transform = this.transform.Find("TopPanel/Record2");
    transform.Find("RecordHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("record-loss");
    if (global::UI.GetInstance().CurrentTeamProfile.RecordLossOppositionID == (short) -1)
      return;
    Image component = transform.Find("ImageContainer/TeamImage").GetComponent<Image>();
    string str = $"{global::UI.GetInstance().CurrentTeamProfile.RecordLossScore[0].ToString()} - {global::UI.GetInstance().CurrentTeamProfile.RecordLossScore[1].ToString()}";
    transform.Find("RecordValue/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = str;
    short lossOppositionId = global::UI.GetInstance().CurrentTeamProfile.RecordLossOppositionID;
    if (global::UI.Mode == GameMode.Club)
    {
      transform.Find("TeamName/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = Club.GetName(lossOppositionId);
      ImageController.GetInstance().LoadImage((int) lossOppositionId, component, ImageType.Club);
    }
    else
    {
      transform.Find("TeamName/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = Game.GetInternationalTeam((int) lossOppositionId).Name;
      ImageController.GetInstance().LoadInternationalTeamImage(Game.GetInternationalTeam((int) lossOppositionId), component);
    }
  }

  private void PopulateWinningStreak()
  {
    Transform transform = this.transform.Find("BottomPanel/Record1");
    transform.Find("RecordHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("record-win-streak");
    Image component = transform.Find("ImageContainer/TeamImage").GetComponent<Image>();
    transform.Find("RecordValue/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = global::UI.GetInstance().CurrentTeamProfile.HighestWinStreak.ToString();
    if (global::UI.Mode == GameMode.Club)
      ImageController.GetInstance().LoadImage((int) Game.GetCurrentUserClubID(), component, ImageType.Club);
    else
      ImageController.GetInstance().LoadInternationalTeamImage(Game.instance.CurrentManagedInternationalTeam, component);
  }

  private void PopulateUnbeatenStreak()
  {
    Transform transform = this.transform.Find("BottomPanel/Record2");
    transform.Find("RecordHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("record-games-unbeaten");
    Image component = transform.Find("ImageContainer/TeamImage").GetComponent<Image>();
    transform.Find("RecordValue/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = global::UI.GetInstance().CurrentTeamProfile.HighestUnbeatenStreak.ToString();
    if (global::UI.Mode == GameMode.Club)
      ImageController.GetInstance().LoadImage((int) Game.GetCurrentUserClubID(), component, ImageType.Club);
    else
      ImageController.GetInstance().LoadInternationalTeamImage(Game.instance.CurrentManagedInternationalTeam, component);
  }

  private void PopulateRecordSigning()
  {
    Transform transform = this.transform.Find("MiddlePanel/Record1");
    transform.Find("RecordHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("record-signing");
    if (Game.instance.ManagedClubProfile.RecordSigningPlayerId == -1)
      return;
    Image component = transform.Find("ImageContainer/TeamImage").GetComponent<Image>();
    transform.Find("RecordValue/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText((double) Game.instance.ManagedClubProfile.RecordSigningAmount);
    transform.Find("TeamName/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = Game.playerData(Game.instance.ManagedClubProfile.RecordSigningPlayerId).ShortName;
    ImageController.GetInstance().LoadImage(Game.instance.ManagedClubProfile.RecordSigningPlayerId, component, ImageType.Player);
  }

  private void PopulateRecordSigningReceived()
  {
    Transform transform = this.transform.Find("MiddlePanel/Record2");
    transform.Find("RecordHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("record-fee-received");
    if (Game.instance.ManagedClubProfile.RecordSigningReceivedPlayerId == -1)
      return;
    Image component = transform.Find("ImageContainer/TeamImage").GetComponent<Image>();
    transform.Find("RecordValue/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText((double) Game.instance.ManagedClubProfile.RecordSigningReceivedAmount);
    transform.Find("TeamName/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = Game.playerData(Game.instance.ManagedClubProfile.RecordSigningReceivedPlayerId).ShortName;
    ImageController.GetInstance().LoadImage(Game.instance.ManagedClubProfile.RecordSigningReceivedPlayerId, component, ImageType.Player);
  }

  private void PopulateRecordInternationalAppearances()
  {
    this.PopulateRecord(this.transform.Find("MiddlePanel/Record1"), Translation.GetText("record-most-appearances"), StatType.Appearances);
  }

  private void PopulateRecordInternationalGoals()
  {
    this.PopulateRecord(this.transform.Find("MiddlePanel/Record2"), Translation.GetText("record-most-goals"), StatType.Goal);
  }

  private void PopulateRecord(Transform recordPanel, string title, StatType statType)
  {
    recordPanel.Find("RecordHeader/Text").GetComponent<TextMeshProUGUI>().text = title;
    int highestStatRecord;
    InternationalPlayer playerWithHighestStat = this.managedInternationalTeam.GetPlayerWithHighestStat(statType, out highestStatRecord);
    TMP_Text component1 = (TMP_Text) recordPanel.Find("TeamName/ContentTextBlue").GetComponent<TextMeshProUGUI>();
    TMP_Text component2 = (TMP_Text) recordPanel.Find("RecordValue/ContentTextBlue").GetComponent<TextMeshProUGUI>();
    Image component3 = recordPanel.Find("ImageContainer/TeamImage").GetComponent<Image>();
    if (playerWithHighestStat == null)
      return;
    component2.text = highestStatRecord.ToString();
    component1.text = Game.playerData(playerWithHighestStat.ID).ShortName;
    ImageController.GetInstance().LoadImage(playerWithHighestStat.ID, component3, ImageType.Player);
  }
}
