// Decompiled with JetBrains decompiler
// Type: TransferSearch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class TransferSearch
{
  public List<Transfer> History { get; set; } = new List<Transfer>();

  public void RebuildHistory()
  {
    this.History.Clear();
    this.History = Game.instance.sqLiteService.TransferHistory();
  }

  public TransferSearch() => this.Reset();

  public void Reset()
  {
  }

  public IEnumerable<Transfer> SearchByClubTransfersIn(short clubId)
  {
    return this.History.Where<Transfer>((Func<Transfer, bool>) (x => (int) x.ClubBidFromId == (int) clubId && x.Type != eType.LoanReturn && x.Type != eType.Loan && x.Type != eType.Retired && x.Type != eType.NewContract && x.Type != eType.Respawn));
  }

  public IEnumerable<Transfer> SearchByClubLoansIn(short clubId)
  {
    return this.History.Where<Transfer>((Func<Transfer, bool>) (x => (int) x.ClubBidFromId == (int) clubId && x.Type == eType.LoanReturn));
  }

  public IEnumerable<Transfer> SearchByClubTransfersOut(short clubId)
  {
    return this.History.Where<Transfer>((Func<Transfer, bool>) (x => (int) x.ClubBidToId == (int) clubId && x.Type != eType.LoanReturn && x.Type != eType.Loan));
  }

  public IEnumerable<Transfer> SearchByClubLoansOut(short clubId)
  {
    return this.History.Where<Transfer>((Func<Transfer, bool>) (x =>
    {
      if ((int) x.ClubBidToId != (int) clubId)
        return false;
      return x.Type == eType.LoanReturn || x.Type == eType.Loan;
    }));
  }

  public List<Transfer> PaidTransfers()
  {
    return TransfersController.instance.HistoryManager.SeasonHistory().Where<Transfer>((Func<Transfer, bool>) (x => x.IsPaidTransfer && x.SeasonId == Season.GetCurrentSeasonID())).OrderByDescending<Transfer, int>((Func<Transfer, int>) (x => x.Amount)).ToList<Transfer>();
  }

  public List<Transfer> TopPaidTransfers(int count)
  {
    return TransfersController.instance.HistoryManager.SeasonHistory().Where<Transfer>((Func<Transfer, bool>) (x => x.IsPaidTransfer && x.SeasonId == Season.GetCurrentSeasonID() && x.playerData.Id != 0)).OrderByDescending<Transfer, int>((Func<Transfer, int>) (x => x.Amount)).ToList<Transfer>();
  }

  public List<Transfer> SearchByCountry(CountryAssociationID countryID)
  {
    return this.PaidTransfers().Where<Transfer>((Func<Transfer, bool>) (x => Game.playerData(x.PlayerId).HasClub)).Where<Transfer>((Func<Transfer, bool>) (x => Game.clubData(Game.playerData(x.PlayerId).ClubId).AssociationId == countryID)).OrderByDescending<Transfer, DateTime>((Func<Transfer, DateTime>) (x => x.Date)).ToList<Transfer>();
  }

  public List<Transfer> SearchByLeague(eLeagueDataId leagueID)
  {
    return this.PaidTransfers().Where<Transfer>((Func<Transfer, bool>) (x => Club.GetLeagueDataId(Game.playerData(x.PlayerId).ClubId) == leagueID)).OrderByDescending<Transfer, DateTime>((Func<Transfer, DateTime>) (x => x.Date)).ToList<Transfer>();
  }

  public List<Transfer> SearchByPlayer(int playerId)
  {
    return TransfersController.instance.HistoryManager.HistoryForPlayer(playerId);
  }
}
