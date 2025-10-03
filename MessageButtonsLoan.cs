// Decompiled with JetBrains decompiler
// Type: MessageButtonsLoan
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class MessageButtonsLoan
{
  internal static void ConfirmLoanToBuy(PlayerData data)
  {
    if ((double) data.LoanOptionToBuyFee < Game.instance.CurrentManagedClub.Balance)
    {
      ModalController.Instance().ShowPlayerProfileModal(data.Id);
      PlayerProfileHelpers.OfferContract(Game.playerData(data.Id));
    }
    else
      MessageManager.LoanToBuyFailedLackOfFunds((TransferBase) new PendingTransfer());
  }

  internal static void TerminateLoanToBuy(PlayerData data)
  {
    TransfersController.instance.TransferBidManager.WithdrawTransferBid(data.Id, 1);
  }
}
