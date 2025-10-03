// Decompiled with JetBrains decompiler
// Type: LiveMatchTacticTeamInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class LiveMatchTacticTeamInfo
{
  public bool endOfMatch;
  public string lineUpTeam = "";
  public int[] subsOff = new int[18];
  public int[] subsOn = new int[18];
  public int[] redCards = new int[18];
  public int[] yellowCards = new int[18];
  public int[] secondYellowCards = new int[18];
  public int[] injuryTypes = new int[18];
  public int[] injuryOff = new int[18];
  public int[] teamFitness = new int[18];
  public int[] teamPerformance = new int[18];
  public TacticAction origTactics;
  public string kitHomeAway;
  public string screen = "currentScreen";
}
