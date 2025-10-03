// Decompiled with JetBrains decompiler
// Type: ClubDataList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ClubDataList
{
  internal List<Club> Values { get; set; }

  internal int Count => this.Values.Count;

  public Club RandomClub => this.Values.RandomElement<Club>();

  public Club this[int id] => this.Values[id];

  private List<short> allClubsTransferTier { get; set; } = new List<short>();

  private int allClubsTransferTierCurrentTier { get; set; }

  internal bool TryGetValue(int clubId, out Club club)
  {
    if (clubId < 0)
    {
      CrashReportLogging.Log("ClubDataList.TryGetValue().  clubID is negative: " + clubId.ToString());
      UnityEngine.Debug.LogError((object) "ClubDataList.TryGetValue() attempted with invalid clubId");
      club = (Club) null;
      return false;
    }
    if (clubId > this.Values.Count)
    {
      CrashReportLogging.Log("ClubDataList.TryGetValue().  clubID is out of range: " + clubId.ToString());
      UnityEngine.Debug.LogError((object) "ClubDataList.TryGetValue() attempted with invalid clubId");
      club = (Club) null;
      return false;
    }
    if (this.Values[clubId] != null)
    {
      club = this.Values[clubId];
      return true;
    }
    club = (Club) null;
    return false;
  }

  public void AddList(List<Club> clubs)
  {
    foreach (Club club in clubs)
      this.Values.Add(club);
  }

  public void RemoveAt(int loopCount) => this.Values.RemoveAt(loopCount);

  public void SetSize(int capacity)
  {
    if (this.Values == null)
      this.Values = new List<Club>(capacity);
    else
      this.Values.Clear();
    for (int index = 0; index < capacity; ++index)
      this.Values.Add((Club) null);
  }

  internal void PostStaticLoad()
  {
    foreach (KeyValuePair<short, List<short>> keyValuePair in TransferLeagueData.CLUB_RIVALS)
    {
      short key1 = keyValuePair.Key;
      if (Game.instance.WikiIDToClubID.ContainsKey(key1))
      {
        short index = Game.instance.WikiIDToClubID[key1];
        foreach (short key2 in keyValuePair.Value)
        {
          if (Game.instance.WikiIDToClubID.ContainsKey(key2))
          {
            short num = Game.instance.WikiIDToClubID[key2];
            this.Values[(int) index].BitterRivals.Add(num);
          }
        }
      }
    }
    foreach (ClubArchetypeRec clubArchetypeRec in Game.instance.sqLiteDataService.clubArchetypeTbl.GetItems())
      this.Values[(int) Game.instance.WikiIDToClubID[(short) clubArchetypeRec.ClubDataId]].Archetype = (ClubArchetype) clubArchetypeRec.ArchetypeId;
  }

  internal void PostLoad()
  {
    Game.instance.WikiIDToClubID.Clear();
    foreach (Club club in this.Values)
    {
      Game.instance.WikiIDToClubID[club.WikiId] = club.ID;
      club.squad.RefreshCounts();
    }
  }

  public List<short> AllClubsTransferTier(int minimumTransferTier)
  {
    this.allClubsTransferTier.Clear();
    foreach (Club club in this.Values)
    {
      if ((int) club.transferTier <= minimumTransferTier && !club.IsUserManaged)
        this.allClubsTransferTier.Add(club.ID);
    }
    return this.allClubsTransferTier;
  }
}
