// Decompiled with JetBrains decompiler
// Type: PlayerForBestTeamList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerForBestTeamList
{
  public System.Collections.Generic.List<PlayerForBestTeam> List = new System.Collections.Generic.List<PlayerForBestTeam>();

  public void Add(PlayerForBestTeam item) => this.List.Add(item);

  public PlayerForBestTeam this[int index]
  {
    get => this.List[index];
    set => this.List[index] = value;
  }

  public int Count() => this.List.Count;

  public void DumpToConsole()
  {
    foreach (PlayerForBestTeam playerForBestTeam in this.List)
      $"{playerForBestTeam.PlayerData.Name} {playerForBestTeam.PlayerData.PreferredPosition}";
  }
}
