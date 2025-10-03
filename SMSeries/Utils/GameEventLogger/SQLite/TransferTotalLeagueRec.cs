// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferTotalLeagueRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

internal class TransferTotalLeagueRec
{
  public eLeagueDataId LeagueId { get; set; }

  public string Name { get; set; }

  public int TransfersIn { get; set; }

  public int TransfersOut { get; set; }

  public long Income { get; set; }

  public long Expenditure { get; set; }

  public int AverageInFee { get; set; }

  public int AverageOutFee { get; set; }

  public int FreeIn { get; set; }

  public int FreeOut { get; set; }

  public string Association { get; set; }

  public void Clear()
  {
    this.Association = "";
    this.TransfersIn = this.TransfersOut = this.AverageInFee = this.AverageOutFee = 0;
    this.Income = this.Expenditure = 0L;
    this.FreeIn = this.FreeOut = 0;
  }

  public void CalculateAverages()
  {
    LeagueData leagueData;
    if (Game.instance.g_LeagueData.TryGetValue(this.LeagueId, out leagueData))
      this.Association = CountryData.GetName(leagueData.AssociationID);
    if (this.TransfersOut > 0)
      this.AverageInFee = (int) (this.Income / (long) this.TransfersOut);
    if (this.TransfersIn <= 0)
      return;
    this.AverageOutFee = (int) (this.Expenditure / (long) this.TransfersIn);
  }
}
