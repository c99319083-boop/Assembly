// Decompiled with JetBrains decompiler
// Type: ManyMatchesData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ManyMatchesData
{
  public int team1Continent;
  public int team1Country;
  public int team1League;
  public int team1team;
  public int team2Continent;
  public int team2Country;
  public int team2League;
  public int team2team;
  public int team1Formation;
  public int team2Formation;
  public int matchSpeed;
  public int numberOfMatches;
  private const string comma = ",";

  public ManyMatchesData(
    int t1c,
    int t1co,
    int t1l,
    int t1t,
    int t2c,
    int t2co,
    int t2l,
    int t2t,
    int speed,
    int num,
    int t1f,
    int t2f)
  {
    this.team1Continent = t1c;
    this.team1Country = t1co;
    this.team1League = t1l;
    this.team1team = t1t;
    this.team1Formation = t1f;
    this.team2Continent = t2c;
    this.team2Country = t2co;
    this.team2League = t2l;
    this.team2team = t2t;
    this.team2Formation = t2f;
    this.matchSpeed = speed;
    this.numberOfMatches = num;
  }

  public string SerializeData()
  {
    return $"{this.team1Continent.ToString()},{this.team1Country.ToString()},{this.team1League.ToString()},{this.team1team.ToString()},{this.team2Continent.ToString()},{this.team2Country.ToString()},{this.team2League.ToString()},{this.team2team.ToString()},{this.numberOfMatches.ToString()},{this.matchSpeed.ToString()},{this.team1Formation.ToString()},{this.team2Formation.ToString()}";
  }

  public static ManyMatchesData DeserializeData(string st)
  {
    try
    {
      string[] strArray = st.Split(',', StringSplitOptions.None);
      return new ManyMatchesData(int.Parse(strArray[0]), int.Parse(strArray[1]), int.Parse(strArray[2]), int.Parse(strArray[3]), int.Parse(strArray[4]), int.Parse(strArray[5]), int.Parse(strArray[6]), int.Parse(strArray[7]), int.Parse(strArray[9]), int.Parse(strArray[8]), int.Parse(strArray[10]), int.Parse(strArray[11]));
    }
    catch
    {
      return (ManyMatchesData) null;
    }
  }
}
