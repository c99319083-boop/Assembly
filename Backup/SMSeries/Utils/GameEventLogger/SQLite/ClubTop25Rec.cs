// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ClubTop25Rec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ClubTop25Rec
{
  public string Season { get; set; }

  public int LeagueId { get; set; }

  public int ClubId { get; set; }

  public string ClubName { get; set; }

  public int TransferTierId { get; set; }

  public int MinRating { get; set; }

  public int MaxRating { get; set; }

  public int AvgRating { get; set; }

  public int MinPotential { get; set; }

  public int MaxPotential { get; set; }

  public int AvgPotential { get; set; }

  public long SquadValue { get; set; }

  public int WageBill { get; set; }

  public int U23CountGk { get; set; }

  public int U23CountDef { get; set; }

  public int U23CountMid { get; set; }

  public int U23CountAtt { get; set; }

  public int PrimeCountGk { get; set; }

  public int PrimeCountDef { get; set; }

  public int PrimeCountMid { get; set; }

  public int PrimeCountAtt { get; set; }

  public int O30CountGk { get; set; }

  public int O30CountDef { get; set; }

  public int O30CountMid { get; set; }

  public int O30CountAtt { get; set; }

  public void Initialise(Club club)
  {
    this.Clear();
    this.ClubName = club.Name;
    this.ClubId = (int) club.ID;
    this.LeagueId = (int) club.LeagueID;
    this.TransferTierId = (int) club.transferTier;
    this.SquadValue = club.squad.TotalValue;
    this.WageBill = club.squad.TotalWages;
  }

  public void Clear()
  {
    this.LeagueId = this.ClubId = this.TransferTierId = 0;
    this.SquadValue = 0L;
    this.WageBill = 0;
    this.MinRating = this.MaxRating = this.AvgRating = 0;
    this.MinPotential = this.MaxPotential = this.AvgPotential = 0;
    this.U23CountGk = this.U23CountDef = this.U23CountMid = this.U23CountAtt = 0;
    this.PrimeCountGk = this.PrimeCountDef = this.PrimeCountMid = this.PrimeCountAtt = 0;
    this.O30CountGk = this.O30CountDef = this.O30CountMid = this.O30CountAtt = 0;
  }

  public void AddData(PlayerData playerData)
  {
    this.WageBill += playerData.Contract.Wage;
    this.SquadValue += (long) playerData.Value;
    this.MinRating = Math.Min(this.MinRating, (int) playerData.Rating);
    this.MaxRating = Math.Max(this.MaxRating, (int) playerData.Rating);
    this.AvgRating += (int) playerData.Rating;
    this.MinPotential = Math.Min(this.MinPotential, (int) playerData.SupposedPotential);
    this.MaxPotential = Math.Max(this.MaxPotential, (int) playerData.SupposedPotential);
    this.AvgPotential += (int) playerData.SupposedPotential;
    int age = playerData.Age;
    if (age >= 23)
    {
      if (age > 30)
      {
        switch (playerData.BasicPosition)
        {
          case BasicPosition.Keeper:
            ++this.O30CountGk;
            break;
          case BasicPosition.Defender:
            ++this.O30CountDef;
            break;
          case BasicPosition.Midfielder:
            ++this.O30CountMid;
            break;
          case BasicPosition.Forward:
            ++this.O30CountAtt;
            break;
        }
      }
      else
      {
        switch (playerData.BasicPosition)
        {
          case BasicPosition.Keeper:
            ++this.PrimeCountGk;
            break;
          case BasicPosition.Defender:
            ++this.PrimeCountDef;
            break;
          case BasicPosition.Midfielder:
            ++this.PrimeCountMid;
            break;
          case BasicPosition.Forward:
            ++this.PrimeCountAtt;
            break;
        }
      }
    }
    else
    {
      switch (playerData.BasicPosition)
      {
        case BasicPosition.Keeper:
          ++this.U23CountGk;
          break;
        case BasicPosition.Defender:
          ++this.U23CountDef;
          break;
        case BasicPosition.Midfielder:
          ++this.U23CountMid;
          break;
        case BasicPosition.Forward:
          ++this.U23CountAtt;
          break;
      }
    }
  }
}
