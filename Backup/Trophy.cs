// Decompiled with JetBrains decompiler
// Type: Trophy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class Trophy
{
  public string TrophyID { get; set; }

  public string TrophyImagePath { get; set; }

  public int TimesWon { get; set; }

  public List<string> SeasonsWon { get; set; } = new List<string>();

  public Trophy.TrophyType Type { get; set; }

  public CompetitionID CompID { get; set; }

  public Trophy()
  {
  }

  public Trophy(Trophy.TrophyType type, CompetitionID compId, string trophyId, string imagePath)
  {
    this.Type = type;
    this.CompID = compId;
    this.TrophyID = trophyId;
    this.TrophyImagePath = imagePath;
    ++this.TimesWon;
    this.SeasonsWon.Add(Game.instance.g_season.SeasonID);
  }

  public Trophy(Trophy baseTrophy)
  {
    this.Type = baseTrophy.Type;
    this.CompID = baseTrophy.CompID;
    this.TrophyID = baseTrophy.TrophyID;
    this.TrophyImagePath = baseTrophy.TrophyImagePath;
    this.TimesWon = baseTrophy.TimesWon;
    this.SeasonsWon = baseTrophy.SeasonsWon;
  }

  public Sprite GetTrophyImage() => Resources.Load<Sprite>(this.TrophyImagePath);

  public string TrophyName
  {
    get
    {
      string trophyName;
      switch (this.Type)
      {
        case Trophy.TrophyType.League:
          trophyName = LeagueData.GetName((eLeagueDataId) this.CompID);
          break;
        case Trophy.TrophyType.Cup:
          trophyName = CupData.GetName((int) this.CompID);
          break;
        case Trophy.TrophyType.Continental:
          trophyName = Competition.GetName(this.CompID);
          break;
        default:
          trophyName = "";
          break;
      }
      return trophyName;
    }
  }

  public string GetCurrentWinnerClubName()
  {
    string currentWinnerClubName;
    switch (this.Type)
    {
      case Trophy.TrophyType.League:
        currentWinnerClubName = LeagueData.GetLastWinnerClubName((eLeagueDataId) this.CompID);
        break;
      case Trophy.TrophyType.Cup:
        currentWinnerClubName = CupData.GetLastWinnerClubName((int) this.CompID);
        break;
      case Trophy.TrophyType.Continental:
        currentWinnerClubName = Competition.GetLastWinnerClubName(this.CompID);
        break;
      default:
        currentWinnerClubName = "N/A";
        break;
    }
    return currentWinnerClubName;
  }

  public enum TrophyType
  {
    League,
    Cup,
    Continental,
  }
}
