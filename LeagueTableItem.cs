// Decompiled with JetBrains decompiler
// Type: LeagueTableItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class LeagueTableItem
{
  public FormString FormString = new FormString();

  public short ClubId { get; set; }

  public byte GamesPld { get; set; }

  public byte GamesWon { get; set; }

  public byte GamesDrawn { get; set; }

  public short GoalsFor { get; set; }

  public short GoalsAgainst { get; set; }

  public MatchResult[] Form => this.FormString.Form;

  public double AttendanceTotal { get; set; }

  public int Points => (int) this.GamesWon * 3 + (int) this.GamesDrawn;

  public int GamesLost => (int) this.GamesPld - (int) this.GamesWon - (int) this.GamesDrawn;

  public int GoalDifference => (int) this.GoalsFor - (int) this.GoalsAgainst;

  public short PointsFromLast6Games => this.FormString.PointsFromLast6Games;

  public float RecentPointsPerGame => this.FormString.RecentPointsPerGame;

  public double AttendanceAverage
  {
    get => this.GamesPld > (byte) 0 ? this.AttendanceTotal / (double) this.GamesPld : 0.0;
  }

  public int Capacity => Club.GetStadiumSize(this.ClubId);

  public void Reset(short clubId)
  {
    this.ClubId = clubId;
    this.GamesPld = (byte) 0;
    this.GoalsFor = this.GoalsAgainst = (short) (this.GamesWon = this.GamesDrawn = (byte) 0);
    this.FormString.Reset();
  }

  public void AddResult(byte club1Score, byte club2Score, int attendance = 0)
  {
    ++this.GamesPld;
    this.GoalsFor += (short) club1Score;
    this.GoalsAgainst += (short) club2Score;
    this.AttendanceTotal += (double) attendance;
    this.FormString.AddResult((int) club1Score, (int) club2Score);
    if ((int) club1Score > (int) club2Score)
    {
      ++this.GamesWon;
    }
    else
    {
      if ((int) club2Score != (int) club1Score)
        return;
      ++this.GamesDrawn;
    }
  }
}
