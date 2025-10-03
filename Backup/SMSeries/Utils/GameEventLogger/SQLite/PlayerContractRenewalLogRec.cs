// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerContractRenewalLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerContractRenewalLogRec
{
  public int PlayerId { get; set; }

  public string PlayerName { get; set; }

  public string NationalityName { get; set; }

  public int Age { get; set; }

  public int Position { get; set; }

  public int Skill { get; set; }

  public int Potential { get; set; }

  public int Wage { get; set; }

  public string Expire { get; set; }

  public int Concerns { get; set; }

  public bool IsConcerned { get; set; }

  public int Value { get; set; }

  public int ClubId { get; set; }

  public int TierId { get; set; }

  public string ClubName { get; set; }

  public string LeagueName { get; set; }

  public string AssociationName { get; set; }

  [Conditional("LOG_PLAYER")]
  internal void SetClubInformation()
  {
    if (this.ClubId != -1)
    {
      Club club = Game.clubData((short) this.ClubId);
      this.ClubName = club.Name;
      this.LeagueName = LeagueData.GetName(club.LeagueID);
      this.AssociationName = CountryData.GetName(club.AssociationId);
      this.TierId = (int) club.transferTier;
    }
    else
    {
      this.ClubName = "";
      this.LeagueName = "";
      this.AssociationName = "";
      this.TierId = 0;
    }
  }

  public void AddItem(SQLiteCommand command, PlayerData playerData)
  {
    this.ClubId = (int) playerData.ClubId;
    command.AddRow((object) playerData.Id, (object) playerData.ShortName, (object) Game.instance.g_CountryData[(int) playerData.CountryDataId].Name, (object) playerData.Age, (object) (int) playerData.PrimaryRole, (object) playerData.RatingQuick, (object) playerData.SupposedPotential, (object) playerData.Contract.Wage, (object) playerData.Contract.ExpiryDate.ToString("yy-MM-dd"), (object) playerData.Value, (object) playerData.Concerns.ClubStatus.Concern, (object) playerData.Concerns.ContractSquadStatus.IsConcerned, (object) this.ClubId, (object) this.TierId, (object) this.ClubName, (object) this.LeagueName, (object) this.AssociationName);
  }
}
