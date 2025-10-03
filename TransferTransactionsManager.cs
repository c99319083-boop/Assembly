// Decompiled with JetBrains decompiler
// Type: TransferTransactionsManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TransferTransactionsManager
{
  private TransferTransactionsPeriod TotalTransactions { get; set; } = new TransferTransactionsPeriod();

  private TransferTransactionsPeriod CurrentTransactions { get; set; } = new TransferTransactionsPeriod();

  public int CurrentBalance => this.TotalTransactions.Balance;

  public void IncomingPlayerAction(PlayerData playerData, int Amount)
  {
    this.CurrentTransactions.IncomingPlayerAction(playerData, Amount);
    this.TotalTransactions.IncomingPlayerAction(playerData, Amount);
  }

  public void OutgoingPlayerAction(PlayerData playerData, int Amount)
  {
    this.CurrentTransactions.OutgoingPlayerAction(playerData, Amount);
    this.TotalTransactions.OutgoingPlayerAction(playerData, Amount);
  }

  public void PeriodEnded(Club clubData)
  {
  }
}
