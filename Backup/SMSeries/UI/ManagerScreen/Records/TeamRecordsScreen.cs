// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Records.TeamRecordsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Records;

public class TeamRecordsScreen : MonoBehaviour
{
  [SerializeField]
  private RecordsRow recordAttendance;
  [SerializeField]
  private RecordsRow recordWin;
  [SerializeField]
  private RecordsRow recordLoss;
  [SerializeField]
  private RecordsRow recordSigning;
  [SerializeField]
  private RecordsRow recordSigningReceived;
  [SerializeField]
  private RecordsRow recordWinStreak;
  [SerializeField]
  private RecordsRow recordUnbeatenStreak;
  private ManagedTeamProfile profile;

  private void OnEnable()
  {
    this.profile = global::UI.GetInstance().CurrentTeamProfile;
    this.Populate();
  }

  private void Populate()
  {
    this.PopulateRecordAttendance(this.recordAttendance);
    this.PopulateRecordWin(this.recordWin);
    this.PopulateRecordLoss(this.recordLoss);
    if (global::UI.IsClubMode)
    {
      this.PopulateRecordSigning(this.recordSigning);
      this.PopulateRecordSigningReceived(this.recordSigningReceived);
    }
    else
    {
      InternationalTeam internationalTeam = Game.instance.CurrentManagedInternationalTeam;
      this.PopulateRecordInternationalAppearances(this.recordSigning, internationalTeam);
      this.PopulateRecordInternationalGoals(this.recordSigningReceived, internationalTeam);
    }
    this.PopulateRecordStreak(this.recordWinStreak, this.profile.HighestWinStreak);
    this.PopulateRecordStreak(this.recordUnbeatenStreak, this.profile.HighestUnbeatenStreak);
  }

  private void PopulateRecordAttendance(RecordsRow recordsRow)
  {
    short recordAttendanceId = (short) this.profile.RecordAttendanceID;
    if (recordAttendanceId == (short) -1)
      return;
    string text = Util.NumberFormatter((float) this.profile.RecordAttendance);
    recordsRow.PopulateTeam(text, recordAttendanceId, global::UI.IsClubMode);
  }

  private void PopulateRecordWin(RecordsRow recordsRow)
  {
    short recordWinOppositionId = this.profile.RecordWinOppositionID;
    if (recordWinOppositionId == (short) -1)
      return;
    int[] recordWinScore = this.profile.RecordWinScore;
    string text = $"{recordWinScore[0].ToString()} - {recordWinScore[1].ToString()}";
    recordsRow.PopulateTeam(text, recordWinOppositionId, global::UI.IsClubMode);
  }

  private void PopulateRecordLoss(RecordsRow recordsRow)
  {
    short lossOppositionId = this.profile.RecordLossOppositionID;
    if (lossOppositionId == (short) -1)
      return;
    int[] recordLossScore = this.profile.RecordLossScore;
    string text = $"{recordLossScore[0].ToString()} - {recordLossScore[1].ToString()}";
    recordsRow.PopulateTeam(text, lossOppositionId, global::UI.IsClubMode);
  }

  private void PopulateRecordSigning(RecordsRow recordsRow)
  {
    recordsRow.SetTitle(Translation.GetText("record-signing"));
    int recordSigningPlayerId = Game.instance.ManagedClubProfile.RecordSigningPlayerId;
    if (recordSigningPlayerId == -1)
      return;
    string valueText = MonetaryHelpers.GetValueText((double) Game.instance.ManagedClubProfile.RecordSigningAmount);
    recordsRow.PopulatePlayer(valueText, recordSigningPlayerId);
  }

  private void PopulateRecordSigningReceived(RecordsRow recordsRow)
  {
    recordsRow.SetTitle(Translation.GetText("record-fee-received"));
    int receivedPlayerId = Game.instance.ManagedClubProfile.RecordSigningReceivedPlayerId;
    if (receivedPlayerId == -1)
      return;
    string valueText = MonetaryHelpers.GetValueText((double) Game.instance.ManagedClubProfile.RecordSigningReceivedAmount);
    recordsRow.PopulatePlayer(valueText, receivedPlayerId);
  }

  private void PopulateRecordInternationalAppearances(
    RecordsRow recordsRow,
    InternationalTeam internationalTeam)
  {
    recordsRow.SetTitle(Translation.GetText("record-most-appearances"));
    int highestStatRecord;
    InternationalPlayer playerWithHighestStat = internationalTeam.GetPlayerWithHighestStat(StatType.Appearances, out highestStatRecord);
    if (playerWithHighestStat == null)
      return;
    recordsRow.PopulatePlayer(highestStatRecord.ToString(), playerWithHighestStat.ID);
  }

  private void PopulateRecordInternationalGoals(
    RecordsRow recordsRow,
    InternationalTeam internationalTeam)
  {
    recordsRow.SetTitle(Translation.GetText("record-most-goals"));
    int highestStatRecord;
    InternationalPlayer playerWithHighestStat = internationalTeam.GetPlayerWithHighestStat(StatType.Goal, out highestStatRecord);
    if (playerWithHighestStat == null)
      return;
    recordsRow.PopulatePlayer(highestStatRecord.ToString(), playerWithHighestStat.ID);
  }

  private void PopulateRecordStreak(RecordsRow recordsRow, int value)
  {
    short teamID = global::UI.IsClubMode ? Game.GetCurrentUserClubID() : (short) Game.instance.CurrentManagedInternationalTeam.AssociationID;
    recordsRow.PopulateTeam(value.ToString(), teamID, global::UI.IsClubMode);
  }
}
