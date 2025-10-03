// Decompiled with JetBrains decompiler
// Type: ConcernReasonFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ConcernReasonFactory
{
  public static ConcernReason Create(ConcernReasonType type)
  {
    switch (type)
    {
      case ConcernReasonType.SquadStatusNotNeeded:
        return (ConcernReason) new ConcernReasonNotNeededSquadStatus();
      case ConcernReasonType.SquadStatusTransferListed:
        return (ConcernReason) new ConcernReasonTransferListedSquadStatus();
      case ConcernReasonType.SquadStatusLowForAge:
        return (ConcernReason) new ConcernReasonSquadStatusLowForAge();
      case ConcernReasonType.SquadStatusBelowExpected:
        return (ConcernReason) new ConcernReasonSquadStatusBelowExpected();
      case ConcernReasonType.GameTimeHighForSquadStatus:
        return (ConcernReason) new ConcernReasonGameTimeHighForSquadStatus();
      case ConcernReasonType.GameTimeLowForSquadStatus:
        return (ConcernReason) new ConcernReasonGameTimeLowForSquadStatus();
      case ConcernReasonType.ClubStatusTooLow:
        return (ConcernReason) new ConcernReasonClubStatusTooLow();
      case ConcernReasonType.ContractWage:
        return (ConcernReason) new ConcernReasonContractWage();
      case ConcernReasonType.ClubResults:
        return (ConcernReason) new ConcernReasonClubResults();
      case ConcernReasonType.PlayerForm:
        return (ConcernReason) new ConcernReasonPlayerForm();
      case ConcernReasonType.ColourCode:
        return (ConcernReason) new ConcernReasonColourCode();
      case ConcernReasonType.ManagerFallOut:
        return (ConcernReason) new ConcernReasonManagerFallOutReason();
      case ConcernReasonType.MultipleBrokenPromises:
        return (ConcernReason) new ConcernReasonMultiplePromisesBroken();
      case ConcernReasonType.SquadStatusPromiseBroken:
        return (ConcernReason) new ConcernReasonSquadStatusPromiseBroken();
      case ConcernReasonType.GameTimePromiseBroken:
        return (ConcernReason) new ConcernReasonGameTimePromiseBroken();
      case ConcernReasonType.ClubStatusPromiseBroken:
        return (ConcernReason) new ConcernReasonClubStatusPromiseBroken();
      case ConcernReasonType.TransferRequestPromiseBroken:
        return (ConcernReason) new ConcernReasonTransferRequestPromiseBroken();
      case ConcernReasonType.ContractWagePromiseBroken:
        return (ConcernReason) new ConcernReasonContractWagePromiseBroken();
      default:
        return (ConcernReason) new ConcernReasonNull();
    }
  }
}
