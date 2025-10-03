// Decompiled with JetBrains decompiler
// Type: TransferTransactionsPeriod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TransferTransactionsPeriod
{
  public TransferTransactionsItem TransactionsIn { get; } = new TransferTransactionsItem();

  public TransferTransactionsItem TransactionsOut { get; } = new TransferTransactionsItem();

  public int Balance => this.TransactionsIn.Balance - this.TransactionsOut.Balance;

  public void IncomingPlayerAction(PlayerData playerData, int amount)
  {
    this.TransactionsIn.PlayerAction(playerData, amount);
  }

  public void OutgoingPlayerAction(PlayerData playerData, int amount)
  {
    this.TransactionsOut.PlayerAction(playerData, amount);
  }

  public void Clear()
  {
    this.TransactionsIn.Clear();
    this.TransactionsOut.Clear();
  }
}
