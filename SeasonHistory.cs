// Decompiled with JetBrains decompiler
// Type: SeasonHistory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class SeasonHistory
{
  public string SeasonId { get; set; }

  public byte Wins { get; set; }

  public byte Loses { get; set; }

  public byte Draws { get; set; }

  public byte GamesPlayed { get; set; }

  public double GamePoints { get; set; }

  public byte mediaQuestionsReceived { get; set; }

  public byte mediaQuestionsAnswered { get; set; }

  public float WinPercentage { get; set; }

  public float DrawPercentage { get; set; }

  public float LosePercentage { get; set; }

  public int TrophiesWon { get; set; }

  public SeasonHistory()
  {
  }

  public SeasonHistory(string seasonId) => this.SeasonId = seasonId;
}
