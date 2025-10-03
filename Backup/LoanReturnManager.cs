// Decompiled with JetBrains decompiler
// Type: LoanReturnManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class LoanReturnManager
{
  public List<LoanReturn> ReturnDates { get; set; } = new List<LoanReturn>();

  public void AddReturnDate(LoanReturn loanReturn)
  {
    if (this.DoesReturnDateForPlayerExist(loanReturn.PlayerId))
      return;
    this.ReturnDates.Add(loanReturn);
  }

  private bool DoesReturnDateForPlayerExist(int playerId)
  {
    foreach (LoanReturn returnDate in this.ReturnDates)
    {
      if (returnDate.IsLoanForPlayer(playerId))
        return true;
    }
    return false;
  }

  public List<LoanReturn> LoanedOutByClub(int clubId)
  {
    List<LoanReturn> loanReturnList = new List<LoanReturn>();
    foreach (LoanReturn returnDate in this.ReturnDates)
    {
      if (returnDate.IsLoanedOutByClub(clubId))
        loanReturnList.Add(returnDate);
    }
    return loanReturnList;
  }

  public List<int> PlayerIdsLoanedOutByClub(int clubId)
  {
    List<LoanReturn> loanReturnList = this.LoanedOutByClub(clubId);
    List<int> intList = new List<int>();
    foreach (LoanReturn loanReturn in loanReturnList)
      intList.Add(loanReturn.PlayerId);
    return intList;
  }

  public List<PlayerData> PlayersLoanedOutByClub(int clubId)
  {
    List<LoanReturn> loanReturnList = this.LoanedOutByClub(clubId);
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (LoanReturn loanReturn in loanReturnList)
      playerDataList.Add(Game.playerData(loanReturn.PlayerId));
    return playerDataList;
  }

  public bool TerminatePlayerLoan(PlayerData playerData)
  {
    foreach (LoanReturn returnDate in this.ReturnDates)
    {
      if (returnDate.IsLoanForPlayer(playerData.Id))
      {
        returnDate.TerminatePlayerLoan();
        this.LoanComplete(playerData.Id);
        return true;
      }
    }
    return false;
  }

  public void SetupPreGameLoans()
  {
    foreach (LoanReturn returnDate in this.ReturnDates)
      returnDate.SetupPreGameLoan();
  }

  public void Process()
  {
    for (int index = this.ReturnDates.Count - 1; index >= 0; --index)
    {
      if (this.ReturnDates[index].playerData.LoanParentClubId != (short) -1 && this.ReturnDates[index].Date <= Game.instance.CurrentDate)
      {
        this.ReturnDates[index].Process();
        this.ReturnDates.RemoveAt(index);
      }
    }
  }

  public bool RecallPlayerFromLoan(int playerId)
  {
    LoanReturn playersLoanEnd = this.GetPlayersLoanEnd(playerId);
    if (playersLoanEnd == null)
      return false;
    playersLoanEnd.RecallPlayerFromLoan();
    this.LoanComplete(playerId);
    return true;
  }

  public LoanReturn GetPlayersLoanEnd(int playerId)
  {
    foreach (LoanReturn returnDate in this.ReturnDates)
    {
      if (returnDate.PlayerId == playerId)
        return returnDate;
    }
    return (LoanReturn) null;
  }

  private void LoanComplete(int playerId)
  {
    for (int index = 0; index < this.ReturnDates.Count; ++index)
    {
      if (this.ReturnDates[index].PlayerId == playerId)
      {
        this.ReturnDates.RemoveAt(index);
        break;
      }
    }
  }
}
