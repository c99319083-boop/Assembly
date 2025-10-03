// Decompiled with JetBrains decompiler
// Type: Top50Players
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class Top50Players
{
  private const byte GOAL50_RATING = 87;

  internal static List<int> GetTop50Players()
  {
    Dictionary<int, int> source = new Dictionary<int, int>();
    List<short> shortList = new List<short>();
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      if (competition != null)
        shortList.AddRange((IEnumerable<short>) competition.ClubIDs);
    }
    List<CountryAssociationID> chosenCountries = Game.instance.ChosenCountries;
    int num = 87;
    while (source.Count < 50)
    {
      foreach (Club club in Game.instance.g_ClubData.Values)
      {
        if (chosenCountries.Contains(club.AssociationId) || shortList.Contains(club.ID))
        {
          foreach (PlayerData player in (ReadOnlyList<PlayerData>) club.squad.Players)
          {
            int displayRating = player.DisplayRating;
            if (displayRating >= num)
              source.TryAdd(player.Id, displayRating);
          }
        }
      }
      --num;
    }
    return source.OrderByDescending<KeyValuePair<int, int>, int>((Func<KeyValuePair<int, int>, int>) (x => x.Value)).ToDictionary<KeyValuePair<int, int>, int, int>((Func<KeyValuePair<int, int>, int>) (x => x.Key), (Func<KeyValuePair<int, int>, int>) (x => x.Value)).Keys.ToList<int>();
  }
}
