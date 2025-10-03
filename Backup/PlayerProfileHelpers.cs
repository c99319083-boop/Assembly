// Decompiled with JetBrains decompiler
// Type: PlayerProfileHelpers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class PlayerProfileHelpers : MonoBehaviour
{
  public static void MakeTransferBid(PlayerData data)
  {
    switch (data.CanMakeTransferBidFor)
    {
      case CanTransferBid.RetiringSoon:
      case CanTransferBid.TransferBanned:
      case CanTransferBid.CantSpare:
        ModalController.Instance().ShowUnableToBidModal(data);
        break;
      case CanTransferBid.Allowed:
      case CanTransferBid.TooImportant:
        ModalController.Instance().ShowTransferBidsModal(data);
        break;
    }
  }

  public static void WithdrawBid(PlayerData data)
  {
    if (TransfersController.instance.TransferBidManager.HasUnprocessedBidFromClub(data.Id, Game.instance.CurrentManagedClubId))
    {
      TransfersController.instance.TransferBidManager.WithdrawTransferBid(data.Id, 1);
    }
    else
    {
      if (!TransfersController.instance.LoanManager.HasMadeLoanBid(data.Id, (int) Game.instance.CurrentManagedClubId))
        return;
      TransfersController.instance.LoanManager.WithdrawLoanBid(data.Id, Game.instance.CurrentManagedClubId, 1);
    }
  }

  public static void MoveToReserves(PlayerData data)
  {
    int[] lineUp = Game.instance.CurrentManagedClub.currentTactics.lineUp;
    for (int index = 0; index < 18; ++index)
    {
      if (lineUp[index] == data.Id)
      {
        Helpers.ShowToast($"{Translation.GetText("player-in-starting-lineup")} - {Translation.GetText("unable-to-move-player")}");
        return;
      }
    }
    data.SetReserveTeam();
  }

  public static void OfferContract(PlayerData data)
  {
    if (data.Age >= (int) data.RetirementAge)
      Helpers.ShowToast(Translation.SingularReplace("player-retire-end-season", data.ShortName));
    else if (!data.WillTalkToClub(Game.instance.CurrentManagedClubId))
      Helpers.ShowToast(Translation.TemplateReplace(Translation.GetText("msg-transfer-contract-rejected-title"), new Dictionary<string, string>()
      {
        {
          "Player Name",
          data.ShortName
        },
        {
          "Club From Name",
          Club.GetName(Game.instance.CurrentManagedClubId)
        }
      }));
    else if (data.IsOwnedByManagedClub && !data.CanExtendContract)
      Helpers.ShowToast(Translation.SingularReplace("player-will-not-discuss-contract", data.Name));
    else if ((int) data.ClubId == (int) Game.instance.CurrentManagedClubId && !data.WillPlayerRenewContract())
      Helpers.ShowToast(Translation.SingularReplace("player-will-not-discuss-contract", data.Name));
    else
      ModalController.Instance().ShowOfferContractModal(data);
  }

  public static void LoanTerminationSetup(PlayerData data)
  {
    ModalController.Instance().ShowLoanTerminationModal(data);
  }

  public static void RefreshPlayerProfile(bool switchToOverview = true)
  {
    PlayerProfileScreen objectOfType = Object.FindObjectOfType<PlayerProfileScreen>();
    if (!((Object) objectOfType != (Object) null))
      return;
    objectOfType.RefreshPlayerProfile(switchToOverview);
  }
}
