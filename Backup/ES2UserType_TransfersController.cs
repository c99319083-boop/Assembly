// Decompiled with JetBrains decompiler
// Type: ES2UserType_TransfersController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_TransfersController : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    TransfersController transfersController = (TransfersController) obj;
    writer.Write<TransferBid>(transfersController.TransferBidManager.TransferBids);
    writer.Write<LoanBid>(transfersController.LoanManager.loanBids);
    writer.Write<LoanReturn>(transfersController.LoanManager.ReturnManager.ReturnDates);
    writer.writer.Write(transfersController.TransferListManager.TransferList.Count);
    foreach (int num in transfersController.TransferListManager.TransferList.List)
      writer.writer.Write(num);
    writer.writer.Write(transfersController.LoanManager.LoanList.List.Count);
    foreach (int num in transfersController.LoanManager.LoanList.List)
      writer.writer.Write(num);
    writer.Write<Transfer>(transfersController.HistoryManager.TransferHistory);
    writer.Write<PendingTransfer>(transfersController.PendingTransferList.list);
    writer.writer.Write(transfersController.BigPlayers.PlayersList.List.Count);
    foreach (int num in transfersController.BigPlayers.PlayersList.List)
      writer.writer.Write(num);
    writer.writer.Write(transfersController.BigPlayers.PlayersYear);
    writer.Write<RefusedBid>(transfersController.RefusedBidHistoryList.BidsList);
  }

  public override object Read(ES2Reader reader)
  {
    TransfersController c = new TransfersController();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    TransfersController transfersController = (TransfersController) c;
    transfersController.TransferBidManager.TransferBids = reader.ReadList<TransferBid>();
    transfersController.LoanManager.loanBids = reader.ReadList<LoanBid>();
    transfersController.LoanManager.ReturnManager.ReturnDates = reader.ReadList<LoanReturn>();
    int num1 = reader.reader.ReadInt32();
    transfersController.TransferListManager.TransferList.List.Capacity = num1;
    for (int index = 0; index < num1; ++index)
      transfersController.TransferListManager.TransferList.List.Add(reader.reader.ReadInt32());
    int num2 = reader.reader.ReadInt32();
    transfersController.LoanManager.LoanList.List.Capacity = num2;
    for (int index = 0; index < num2; ++index)
      transfersController.LoanManager.LoanList.List.Add(reader.reader.ReadInt32());
    transfersController.HistoryManager.TransferHistory = reader.ReadList<Transfer>();
    transfersController.PendingTransferList.list = reader.ReadList<PendingTransfer>();
    int num3 = reader.reader.ReadInt32();
    transfersController.BigPlayers.PlayersList.List.Capacity = num3;
    for (int index = 0; index < num3; ++index)
      transfersController.BigPlayers.PlayersList.List.Add(reader.reader.ReadInt32());
    transfersController.BigPlayers.PlayersYear = reader.reader.ReadInt32();
    transfersController.RefusedBidHistoryList.BidsList = reader.ReadList<RefusedBid>();
    if (Save.SaveVersion >= Save.SaveVersions.TransferAI)
      return;
    reader.ReadList<ClubTransferTierBoost>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_TransfersController()
    : base(typeof (TransfersController))
  {
  }
}
