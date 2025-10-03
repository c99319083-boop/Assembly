// Decompiled with JetBrains decompiler
// Type: Player
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class Player
{
  public const short PlayerTransferBanDays = 274;
  public const short PlayerBidBanDays = 14;
  public const int MinCreditAmount = 10;
  public const int MinCreditAmountDiscounted = 5;

  public static int GetGenericPositionMask(int position)
  {
    return (position & 1) == 0 ? ((position & 14) == 0 ? ((position & 8176) == 0 ? 57344 /*0xE000*/ : 8176) : 14) : 1;
  }

  public static int GetRandomPosition()
  {
    switch (Game.instance.Random.GetRand(3))
    {
      case 0:
        return 1;
      case 1:
        return 14;
      case 2:
        return 896;
      case 3:
        return 57344 /*0xE000*/;
      default:
        return 0;
    }
  }

  private static DateTime cachedNextContractExpiryWarningDate { get; set; } = DateTime.MinValue;

  public static DateTime GetNextContractExpiryDate(LeagueData leagueData = null)
  {
    if (leagueData == null)
      leagueData = Game.CurrentUserClubLeagueData;
    DateTime currentDate = Game.instance.CurrentDate;
    return currentDate.Month >= (int) leagueData.SeasonOneStart ? new DateTime(currentDate.Year + 1, (int) leagueData.SeasonOneStart, 1, 0, 0, 0) : new DateTime(currentDate.Year, (int) leagueData.SeasonOneStart, 1, 0, 0, 0);
  }

  public static DateTime NextContractExpiryWarningDate
  {
    get
    {
      if (Game.instance.CurrentDate.Date > Player.cachedNextContractExpiryWarningDate)
      {
        DateTime contractExpiryDate = Player.GetNextContractExpiryDate();
        if (Game.instance.CurrentDate < contractExpiryDate.AddMonths(-6))
          Player.cachedNextContractExpiryWarningDate = contractExpiryDate.AddMonths(-6);
        else if (Game.instance.CurrentDate < contractExpiryDate.AddMonths(-1))
          Player.cachedNextContractExpiryWarningDate = contractExpiryDate.AddMonths(-1);
        else if (Game.instance.CurrentDate < contractExpiryDate.AddDays(-7.0))
          Player.cachedNextContractExpiryWarningDate = contractExpiryDate.AddDays(-7.0);
      }
      return Player.cachedNextContractExpiryWarningDate;
    }
  }

  public static string GetPlayerInfoString(PlayerData playerData, short clubID)
  {
    eCompetitionType competitionType = eCompetitionType.None;
    CompetitionID competitionID = CompetitionID.None;
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(clubID);
    if (nextFixtureForTeam != null)
    {
      competitionType = nextFixtureForTeam.fixture.competitiontype;
      competitionID = nextFixtureForTeam.fixture.CompetitionID;
    }
    if (TransfersController.instance.TransferBidManager.UnprocessedBidForPlayer(playerData.Id).Where<TransferBid>((Func<TransferBid, bool>) (x => x.Type != eType.NewContract)).Count<TransferBid>() > 0)
      return Translation.GetText("playerinfo-transfer-bid-acronym");
    if (playerData.IsOnLoan)
      return Translation.GetText("playerinfo-on-loan-acronym");
    if (TransfersController.instance.LoanManager.getUnprocessedLoanBidCountForPlayer(playerData.Id) > 0)
      return Translation.GetText("playerinfo-loan-bid-acronym");
    if (playerData.IsInjured)
      return Translation.GetText("playerinfo-injured-acronym");
    if (playerData.IsAbsentFromSquad)
      return Translation.GetText("playerinfo-unavailable-acronym");
    if (playerData.IsOnInternationalDuty)
      return Translation.GetText("playerinfo-international-acronym");
    if (playerData.IsSuspended(playerData.AssociationID, competitionType, competitionID))
      return Translation.GetText("playerinfo-suspended-acronym");
    if (!playerData.IsFreeAgent)
    {
      if (playerData.IsOnTransferList)
      {
        if ((int) clubID == (int) Game.instance.CurrentManagedClubId || playerData.GetRating() < (byte) 90)
          return Translation.GetText("playerinfo-transfer-listed-acronym");
      }
      else
      {
        if (playerData.IsOnLoanList)
          return Translation.GetText("playerinfo-loan-listed-acronym");
        if (playerData.HasConcern && playerData.Morale < (byte) 4)
          return Translation.GetText("playerinfo-unhappy-acronym");
      }
    }
    return "";
  }

  public static int GetCreditPlayerValue(float passedValue)
  {
    double num1 = (double) passedValue / 60000.0;
    float x = 100f / (float) Game.CurrentUserClubData.AverageRating;
    double num2 = RemoteConfig.GetValue(RemoteKeys.PlayerCreditCostMultiplier, 1.0);
    double i = num1 * Math.Pow((double) x, 4.0) * num2;
    if (i < 10.0)
      i = 10.0;
    return (int) i.Round(5);
  }

  public static int GetCreditPlayerValueSpotlight(float passedValue)
  {
    double num1 = (double) passedValue / 60000.0;
    float x = 100f / (float) Game.CurrentUserClubData.AverageRating;
    double num2 = RemoteConfig.GetValue(RemoteKeys.PlayerCreditCostMultiplier, 1.0);
    double i = num1 * Math.Pow((double) x, 4.0) * 0.75 * num2;
    if (i < 5.0)
      i = 5.0;
    int playerValueSpotlight = (int) i.Round(5);
    if (playerValueSpotlight == 10)
      playerValueSpotlight = 5;
    return playerValueSpotlight;
  }

  public static string MoraleValueToString(int moraleValue)
  {
    float num = (float) moraleValue / 10f;
    if ((double) num <= 0.20000000298023224)
      return Translation.GetText("verypoor");
    if ((double) num <= 0.40000000596046448)
      return Translation.GetText("poor");
    if ((double) num <= 0.60000002384185791)
      return Translation.GetText("okay");
    return (double) num <= 0.800000011920929 ? Translation.GetText("good") : Translation.GetText("verygood");
  }

  public static string TeamChemistryValueToString(int chemistryValue)
  {
    float num = (float) chemistryValue / 100f;
    if ((double) num <= 0.60000002384185791)
      return Translation.GetText("verypoor");
    if ((double) num <= 0.699999988079071)
      return Translation.GetText("poor");
    if ((double) num <= 0.800000011920929)
      return Translation.GetText("okay");
    return (double) num <= 0.89999997615814209 ? Translation.GetText("good") : Translation.GetText("verygood");
  }

  public static bool MoveToFirstTeamNewPlayer(int playerID)
  {
    PlayerData playerData = Game.playerData(playerID);
    if (playerData.IsFirstTeam)
    {
      Helpers.ShowToast(Translation.GetText("sent-to-firstteam"));
      return true;
    }
    int num = playerData.SetFirstTeam() ? 1 : 0;
    if (num != 0)
    {
      Helpers.ShowToast(Translation.GetText("sent-to-firstteam"));
      ModalController.Instance().CloseAllModals();
      return num != 0;
    }
    Helpers.ShowToast(Translation.SingularReplace("first-team-max", (byte) 25.ToString()));
    ModalController.Instance().ShowMoveToFirstTeamModal(playerID);
    return num != 0;
  }

  public static bool MoveToReserveTeamNewPlayer(int playerID, bool showToast = true, int replacementID = -1)
  {
    PlayerData playerData = Game.playerData(playerID);
    bool flag = false;
    if (!playerData.IsFirstTeam)
    {
      Helpers.ShowToast(Translation.GetText("sent-to-reserveteam"));
      return true;
    }
    bool reserveTeamNewPlayer = playerData.SetReserveTeam();
    if (reserveTeamNewPlayer)
    {
      if (showToast)
        Helpers.ShowToast(Translation.GetText("sent-to-reserveteam"));
      int[] lineUp = Game.instance.CurrentManagedClub.currentTactics.lineUp;
      for (int index = 0; index < 18; ++index)
      {
        if (lineUp[index] == playerID)
          flag = true;
      }
      if (flag)
        Game.instance.CurrentManagedClub.SwapDepartingPlayerFromLineup(playerData, false, replacementID);
      ModalController.Instance().CloseAllModals();
    }
    return reserveTeamNewPlayer;
  }

  public static void ReleasePlayer(PlayerData playerData)
  {
    if (playerData.IsOnLoan)
    {
      Helpers.ShowToast(Translation.GetText("chairman-blocks-release"));
    }
    else
    {
      int num = 0;
      bool isNewYouthPlayer = Game.instance.g_youthManager.IsPlayerInYouthAcademy(playerData.Id);
      if (playerData.IsGoalKeeper)
      {
        foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
        {
          if (player.IsGoalKeeper)
            ++num;
        }
      }
      else
        num = 10;
      if (Game.CurrentUserClubData.squad.Players.Count <= 22 || num < 3)
      {
        Helpers.ShowToast(Translation.GetText("loan-reject-squad-numbers"));
      }
      else
      {
        string message = Translation.TemplateReplace(Translation.GetText("msg-player-release-text"), new Dictionary<string, string>()
        {
          {
            "Player Name",
            playerData.GetSurname()
          },
          {
            "player full name",
            playerData.GetSurname()
          }
        }) + "\n\n";
        double balance = Game.instance.CurrentManagedClub.Balance;
        bool enoughFunds = playerData.ReleaseCompensationAmount <= balance;
        if (!isNewYouthPlayer)
          message += Translation.TemplateReplace(Translation.GetText("transfer-release-are-you-sure-compo"), new Dictionary<string, string>()
          {
            {
              "Amount",
              $"{(enoughFunds ? "<color=red>" : "<color=red>")}{MonetaryHelpers.GetLongValueText(playerData.ReleaseCompensationAmount)}</color>"
            }
          });
        ModalController.Instance().ShowConfirmModal(Translation.GetText("msg-player-release-title"), message, (System.Action) (() =>
        {
          if (enoughFunds | isNewYouthPlayer)
            Player.ReleasePlayerConfirmed(playerData);
          else
            Helpers.ShowToast(Translation.GetText("not-enough-transfer-funds"));
        }));
      }
    }
  }

  private static void ReleasePlayerConfirmed(PlayerData playerData)
  {
    if (playerData.CanReleasePlayer())
    {
      string text = Translation.TemplateReplace(Translation.GetText("msg-player-released-title"), new Dictionary<string, string>()
      {
        {
          "Player Name",
          playerData.GetSurname()
        },
        {
          "Club Name",
          Club.GetName(Game.GetCurrentUserClubID())
        }
      });
      Game.instance.CurrentManagedClub.ReleasePlayer(playerData);
      if ((UnityEngine.Object) TacticsController.GetInstance().tacticsScreen != (UnityEngine.Object) null)
        TacticsController.GetInstance().tacticsScreen.UpdateTacticsScreen();
      Helpers.ShowToast(text);
      ModalController.Instance().CloseAllModals();
    }
    else
      Helpers.ShowToast(Translation.GetText("chairman-blocks-release"));
  }
}
