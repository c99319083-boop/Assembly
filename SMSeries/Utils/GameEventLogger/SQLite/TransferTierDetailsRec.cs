// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferTierDetailsRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferTierDetailsRec
{
  public int TierId { get; set; }

  public int NumberOfClubs { get; set; }

  public int AvgSquad { get; set; }

  public int NumberOfClubsLoanOutPlayers { get; set; }

  public int NumberOfClubsLoanInPlayers { get; set; }

  public void AddItem(SQLiteCommand command)
  {
    command.AddRow((object) this.TierId, (object) this.NumberOfClubs, (object) this.AvgSquad, (object) this.NumberOfClubsLoanOutPlayers, (object) this.NumberOfClubsLoanInPlayers);
  }
}
