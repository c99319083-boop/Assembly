// Decompiled with JetBrains decompiler
// Type: BestLineup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class BestLineup
{
  private static Team TeamHelper = new Team();
  public PlayerData[] Lineup = new PlayerData[11];
  public bool IsSet;

  public void CalculateBestLineup(Club club)
  {
    this.IsSet = BestLineup.TeamHelper.PickBestTeamIgnoreAvailability(club);
    if (!this.IsSet)
      return;
    for (int index = 0; index < 11; ++index)
      this.Lineup[index] = Game.playerData(BestLineup.TeamHelper.lineup[index]);
  }

  public bool Contains(int id)
  {
    for (int index = 0; index < this.Lineup.Length; ++index)
    {
      if (this.Lineup[index].Id == id)
        return true;
    }
    return false;
  }
}
