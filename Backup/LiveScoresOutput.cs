// Decompiled with JetBrains decompiler
// Type: LiveScoresOutput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class LiveScoresOutput
{
  public short homeClubID;
  public short awayClubID;
  public CompetitionID competitionID;
  public string homeClubName;
  public string awayClubName;
  public int homeScore;
  public int awayScore;
  public int eventTime;
  public int playerID;
  public string playerName;
  public bool HomeEvent;
  public bool goalEvent;
  public int[] leg1Score;
  public int type;
  public bool redCard;
  public int cardTime;
}
