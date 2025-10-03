// Decompiled with JetBrains decompiler
// Type: TransferEnum
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
internal class TransferEnum
{
  public static string ProcessedString(eBidStatus processed)
  {
    string str;
    switch (processed)
    {
      case eBidStatus.Unprocessed:
        str = "Unprocessed";
        break;
      case eBidStatus.Accepted:
        str = "Accepted";
        break;
      case eBidStatus.AcceptedFinalised:
        str = "AcceptedFinalised";
        break;
      case eBidStatus.AcceptedTransferSoon:
        str = "AcceptedTransferSoon";
        break;
      case eBidStatus.AcceptedTransferNow:
        str = "AcceptedTransferNow";
        break;
      case eBidStatus.ClubRejectedImportantPlayer:
        str = "ClubRejectedImportantPlayer";
        break;
      case eBidStatus.ClubRejectedBidTooLow:
        str = "ClubRejectedBidTooLow";
        break;
      case eBidStatus.RejectedHappyAtClub:
        str = "RejectedHappyAtClub";
        break;
      case eBidStatus.RejectedClubRating:
        str = "RejectedClubRating";
        break;
      case eBidStatus.RejectedMoveCountry:
        str = "RejectedMoveCountry";
        break;
      case eBidStatus.PlayerRejectedCountryRating:
        str = "PlayerRejectedCountryRating";
        break;
      case eBidStatus.PlayerRejectedNoReplacement:
        str = "PlayerRejectedNoReplacement";
        break;
      case eBidStatus.PlayerRejectedClubRecentResults:
        str = "PlayerRejectedClubRecentResults";
        break;
      case eBidStatus.PlayerRejectedContract:
        str = "PlayerRejectedContract";
        break;
      case eBidStatus.ClubRejectedDeadlinePassed:
        str = "ClubRejectedDeadlinePassed";
        break;
      case eBidStatus.UnmanagedConsidering:
        str = "UnmanagedConsidering";
        break;
      case eBidStatus.InsufficientFunds:
        str = "InsufficientFunds";
        break;
      case eBidStatus.ClubRejectedHadBetterOffer:
        str = "ClubRejectedHadBetterOffer";
        break;
      case eBidStatus.ClubRejectedSellToRivals:
        str = "ClubRejectedSellToRivals";
        break;
      case eBidStatus.ClubRejectedNoReasonGiven:
        str = "ClubRejectedNoReasonGiven";
        break;
      case eBidStatus.ClubRejectedNoMoreNegotiations:
        str = "ClubRejectedNoMoreNegotiations";
        break;
      case eBidStatus.ClubRejectedNegotiationUnacceptable:
        str = "ClubRejectedNegotiationUnacceptable";
        break;
      case eBidStatus.PlayerRejectedClubRatingTooHigh:
        str = "PlayerRejectedClubRatingTooHigh";
        break;
      case eBidStatus.PlayerRejectedUpset:
        str = "PlayerRejectedUpset";
        break;
      case eBidStatus.PlayerRejectedRetiringSoon:
        str = "PlayerRejectedRetiringSoon";
        break;
      case eBidStatus.PlayerRejectedSeeingOutCareer:
        str = "PlayerRejectedSeeingOutCareer";
        break;
      case eBidStatus.LoanBidAccepted:
        str = "LoanBidAccepted";
        break;
      case eBidStatus.LoanBidRejected:
        str = "LoanBidRejected";
        break;
      case eBidStatus.LoanBidToBuyRejected:
        str = "LoanBidToBuyRejected";
        break;
      case eBidStatus.LoanBidReceived:
        str = "LoanBidReceived";
        break;
      case eBidStatus.ConsideringTransfer:
        str = "ConsideringTransfer";
        break;
      case eBidStatus.NegotiationsOpenToMove:
        str = "NegotiationsOpenToMove";
        break;
      case eBidStatus.NegotiationsKeenToMove:
        str = "NegotiationsKeenToMove";
        break;
      case eBidStatus.NegotiationsBrokeDown:
        str = "NegotiationsBrokeDown";
        break;
      case eBidStatus.NegotiationsBrokeDownInjury:
        str = "NegotiationsBrokeDownInjury";
        break;
      case eBidStatus.BidCancelled:
        str = "BidCancelled";
        break;
      case eBidStatus.AgreementReached:
        str = "AgreementReached";
        break;
      case eBidStatus.TooManyStaffType:
        str = "TooManyStaffType";
        break;
      case eBidStatus.Finalised:
        str = "Finalised";
        break;
      default:
        // ISSUE: reference to a compiler-generated method
        \u003CPrivateImplementationDetails\u003E.ThrowSwitchExpressionException((object) processed);
        break;
    }
    return str;
  }

  public static string TypeString(eType type)
  {
    string str;
    switch (type)
    {
      case eType.Transfer:
        str = "Transfer";
        break;
      case eType.Loan:
        str = "Loan";
        break;
      case eType.LoanReturn:
        str = "LoanReturn";
        break;
      case eType.Respawn:
        str = "Respawn";
        break;
      case eType.Retired:
        str = "Retired";
        break;
      case eType.NewContract:
        str = "NewContract";
        break;
      case eType.FreeAgent:
        str = "FreeAgent";
        break;
      case eType.PreContractAgreement:
        str = "PreContractAgreement";
        break;
      default:
        // ISSUE: reference to a compiler-generated method
        \u003CPrivateImplementationDetails\u003E.ThrowSwitchExpressionException((object) type);
        break;
    }
    return str;
  }
}
