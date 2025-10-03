// Decompiled with JetBrains decompiler
// Type: TransferTransactionsItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TransferTransactionsItem
{
  public TransferTransactionsData[] Items { get; set; } = new TransferTransactionsData[4];

  private int LastRole { get; set; }

  internal int Balance
  {
    get
    {
      int balance = 0;
      foreach (TransferTransactionsData transactionsData in this.Items)
        balance += transactionsData.Amount;
      return balance;
    }
  }

  public TransferTransactionsItem()
  {
    this.Items[0] = new TransferTransactionsData();
    this.Items[1] = new TransferTransactionsData();
    this.Items[2] = new TransferTransactionsData();
    this.Items[3] = new TransferTransactionsData();
  }

  public void PlayerAction(PlayerData playerData, int Amount)
  {
    int primaryRole = (int) playerData.PrimaryRole;
    if (primaryRole == this.LastRole)
      ++this.Items[primaryRole].Consecutive;
    else
      this.Items[primaryRole].Consecutive = 0;
    this.LastRole = primaryRole;
    ++this.Items[primaryRole].Count;
    this.Items[primaryRole].Amount += Amount;
    this.Items[primaryRole].DateOfLast = Game.instance.CurrentDate;
  }

  public void Clear()
  {
    foreach (TransferTransactionsData transactionsData in this.Items)
      transactionsData.Clear();
  }
}
