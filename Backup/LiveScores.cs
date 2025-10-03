// Decompiled with JetBrains decompiler
// Type: LiveScores
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class LiveScores
{
  public short homeClubID;
  public short awayClubID;
  public CompetitionID competitionID;
  public string homeClubName;
  public string awayClubName;
  public bool redCard;
  public bool goalEvent;
  public int homeScore;
  public int awayScore;
  public bool penalty;
  public bool isAtHome;
  public int playerID;
  public string playerName;
  public int eventTime;
  public int cardTime;
  public int[] leg1Score;
  public int type;
}
