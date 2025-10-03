// Decompiled with JetBrains decompiler
// Type: ClubBudgetRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class ClubBudgetRec
{
  public string SeasonId { get; set; }

  public string Name { get; set; }

  public int Budget { get; set; }

  public int TransferTier { get; set; }

  public string Reason { get; set; }

  public string Country { get; set; }

  public int DivId { get; set; }

  public void AddItem(SQLiteCommand command, Club club, int amount, string reason)
  {
    this.SeasonId = Game.instance.g_season.SeasonID;
    this.Name = club.Name;
    this.TransferTier = (int) club.transferTier;
    this.Budget = club.TransferBudget;
    this.Reason = reason;
    this.Country = Game.instance.g_CountryData[(int) club.AssociationId].Name;
    this.DivId = (int) club.LeagueID;
    command.AddRow((object) this.SeasonId, (object) this.Name, (object) this.Budget, (object) this.TransferTier, (object) this.Reason, (object) this.Country, (object) this.DivId);
  }
}
