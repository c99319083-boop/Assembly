// Decompiled with JetBrains decompiler
// Type: ClubIdList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ClubIdList
{
  internal System.Collections.Generic.List<short> List { get; set; } = new System.Collections.Generic.List<short>();

  public int this[int i] => (int) this.List[i];

  internal bool Contains(short clubId) => this.List.Contains(clubId);

  internal void Clear() => this.List.Clear();

  internal int Count => this.List.Count;

  internal void Shuffle() => this.List.Shuffle<short>();

  internal Club ClubData(short idx) => Game.clubData(this.List[(int) idx]);

  internal void AddRange(IEnumerable<short> clubIds)
  {
    foreach (short clubId in clubIds)
      this.Add(clubId);
  }

  internal bool Add(short clubId)
  {
    bool flag = false;
    if (!this.List.Contains(clubId))
    {
      this.List.Add(clubId);
      flag = true;
    }
    return flag;
  }

  internal ClubIdList ForAssociation(CountryAssociationID associationId)
  {
    ClubIdList clubIdList = new ClubIdList();
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      if (club.AssociationId == associationId)
        clubIdList.Add(club.ID);
    }
    return clubIdList;
  }

  internal ClubIdList ForLeague(eLeagueDataId leagueId)
  {
    ClubIdList clubIdList = new ClubIdList();
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      if (club.LeagueID == leagueId)
        clubIdList.Add(club.ID);
    }
    return clubIdList;
  }

  internal bool Remove(short clubId)
  {
    if (!this.List.Contains(clubId))
      return false;
    this.List.Remove(clubId);
    return true;
  }
}
