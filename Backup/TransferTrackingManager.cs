// Decompiled with JetBrains decompiler
// Type: TransferTrackingManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
internal class TransferTrackingManager
{
  internal static void Add(TransferBid bid, string message)
  {
  }

  internal static void TransferBidAccepted(TransferBid bid)
  {
    MessageManager.TransferBidAccepted(bid);
  }

  internal static void TransferBidWithdrawn(TransferBid bid, bool isManagedClub)
  {
    MessageManager.TransferBidWithdrawn(bid, isManagedClub);
  }

  internal static void TransferContractAccepted(TransferBid bid)
  {
    MessageManager.TransferContractAccepted(bid);
  }

  internal static void TransferContractCancelled(TransferBid bid)
  {
    MessageManager.TransferContractCancelled(bid);
  }

  internal static void TransferContractNegotiations(int playerId, TransferBid bid)
  {
    MessageManager.TransferContractNegotiations(playerId, bid);
  }

  internal static void TransferContractReceived(TransferBid bid)
  {
    MessageManager.TransferContractReceived(bid);
  }

  internal static void TransferContractRejected(
    TransferBid bid,
    int demandedWages,
    eContractRejectReason reason,
    short preferredClub = 0)
  {
    MessageManager.TransferContractRejected(bid, demandedWages, reason, preferredClub);
  }

  internal static void TransferContractWithdrawn(TransferBid bid)
  {
    MessageManager.TransferContractWithdrawn(bid);
  }

  internal static void TransferFailedLackOfFunds(TransferBid bid)
  {
    MessageManager.TransferFailedLackOfFunds(bid);
  }

  internal static void UnmanagedTransferBidPlaced(TransferBid bid)
  {
    MessageManager.UnmanagedTransferBidPlaced(bid);
  }

  internal static void TransferBidReceived(TransferBid bid)
  {
    MessageManager.TransferBidRecieved(bid, 1);
  }

  internal static void UnmanagedTransferBidRejected(TransferBid bid)
  {
    MessageManager.UnmanagedTransferBidRejected(bid);
  }

  internal static void TransferBidSent(TransferBid bid, int stringToUse)
  {
    MessageManager.TransferBidSent(bid, stringToUse);
  }

  internal static void TransferShortlistBidRecieved(TransferBid bid)
  {
    MessageManager.TransferShortlistBidReceived(bid);
  }

  internal static void TransferRenewedContractWithdrawn(TransferBid bid)
  {
    MessageManager.TransferRenewedContractWithdrawn(bid);
  }

  internal static void TransferRenewedContractFailedFunds(TransferBid bid)
  {
    MessageManager.TransferRenewedContractFailedFunds(bid);
  }

  internal static void TransferBidWithdrawn(TransferBid bid, eBidStatus bidStatus)
  {
    MessageManager.TransferBidWithdrawn(bid, bidStatus);
  }

  internal static void TransferBidRejected(TransferBid bid)
  {
    MessageManager.TransferBidRejected(bid);
  }

  internal static void TransferBidAcceptedPlayerRejected(TransferBid bid)
  {
    MessageManager.TransferBidAcceptedPlayerRejected(bid);
  }

  internal static void TransferBidAcceptedManagedPlayerRejected(TransferBid bid)
  {
    MessageManager.TransferBidAcceptedManagedPlayerRejected(bid);
  }

  internal static void TransferBidRejected(TransferBid bid, float suggestedAmount)
  {
  }

  internal static void TransferShortlistBidCancelled(TransferBid bid)
  {
    MessageManager.TransferShortlistBidCancelled(bid);
  }

  internal static void TransferShortlistBidCompleted(TransferBid bid)
  {
    MessageManager.TransferShortlistBidCompleted(bid);
  }

  internal static void TransferShortlistBidRejected(TransferBid bid)
  {
    MessageManager.TransferShortlistBidRejected(bid);
  }

  internal static void UnmanagedTransferCancelled(TransferBid bid)
  {
    MessageManager.UnmanagedTransferCancelled(bid);
  }

  internal static void UnmanagedTransferCompleted(TransferBid bid)
  {
    MessageManager.UnmanagedTransferCompleted(bid);
  }

  internal static void OutgoingPendingTransferCreated(TransferBase transfer)
  {
    MessageManager.OutgoingPendingTransferCreated(transfer);
  }

  internal static void IncomingPendingTransferCreated(TransferBase transfer)
  {
    MessageManager.IncomingPendingTransferCreated(transfer);
  }

  internal static void PlayerReleased(int playerID) => MessageManager.PlayerReleased(playerID);
}
