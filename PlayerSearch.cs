// Decompiled with JetBrains decompiler
// Type: PlayerSearch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

#nullable disable
public class PlayerSearch
{
  public const int MinAge = 15;
  public const int MaxAge = 35;
  public const int MinValue = 0;
  public const int MaxValue = 150000;
  public static Action<PlayerSearch> OnSearchComplete;
  public static Action<int> OnSetPlayerPosition;
  public static Action<int> OnSetPlayerRole;
  public static Action<List<AttributeSearch>> OnSetPlayerAttributes;
  public static Action<int, int> OnSetPlayerAge;
  public static Action<CountryAssociationID> OnSetPlayerCountry;
  public static Action<eLeagueDataId> OnSetPlayerLeague;
  public Dictionary<eLeagueDataId, LeagueData> leagueList = new Dictionary<eLeagueDataId, LeagueData>();
  public Dictionary<int, Club> clubList = new Dictionary<int, Club>();

  public static void SetPlayerPosition(int positionID)
  {
    Action<int> setPlayerPosition = PlayerSearch.OnSetPlayerPosition;
    if (setPlayerPosition == null)
      return;
    setPlayerPosition(positionID);
  }

  public static void SetPlayerRole(int roleID)
  {
    Action<int> onSetPlayerRole = PlayerSearch.OnSetPlayerRole;
    if (onSetPlayerRole == null)
      return;
    onSetPlayerRole(roleID);
  }

  public static void SetPlayerAttributes(List<AttributeSearch> attributes)
  {
    Action<List<AttributeSearch>> playerAttributes = PlayerSearch.OnSetPlayerAttributes;
    if (playerAttributes == null)
      return;
    playerAttributes(attributes);
  }

  public static void SetPlayerAge(int minAge, int maxAge)
  {
    Action<int, int> onSetPlayerAge = PlayerSearch.OnSetPlayerAge;
    if (onSetPlayerAge == null)
      return;
    onSetPlayerAge(minAge, maxAge);
  }

  public static void SetPlayerCountry(CountryAssociationID countryID)
  {
    Action<CountryAssociationID> setPlayerCountry = PlayerSearch.OnSetPlayerCountry;
    if (setPlayerCountry == null)
      return;
    setPlayerCountry(countryID);
  }

  public static void SetPlayerLeague(eLeagueDataId leagueID)
  {
    Action<eLeagueDataId> onSetPlayerLeague = PlayerSearch.OnSetPlayerLeague;
    if (onSetPlayerLeague == null)
      return;
    onSetPlayerLeague(leagueID);
  }

  public bool interestedOnly { get; set; }

  public List<int> selectedPositions { get; set; } = new List<int>();

  public string searchString { get; set; }

  public int roleID { get; set; }

  public CountryAssociationID natID { get; set; }

  public CountryAssociationID countryID { get; set; } = CountryAssociationID.NoAssociation;

  public eLeagueDataId leagueID { get; set; } = eLeagueDataId.NoLeague;

  public int clubID { get; set; }

  public int minRating { get; set; }

  public int maxRating { get; set; }

  public int minAge { get; set; }

  public int maxAge { get; set; }

  public int maxContractMonths { get; set; }

  public List<AttributeSearch> selectedAttributes { get; set; } = new List<AttributeSearch>();

  public int minVal { get; set; }

  public int maxVal { get; set; }

  public eTransferSearchStatus TransferSearchStatus { get; set; }

  private PlayerData playerData { get; set; }

  public ContractSearchEnquiry ContractSearchStatus { get; set; }

  public bool searching { get; set; }

  public Task SearchTask { get; set; }

  public CancellationTokenSource SearchCancel { get; set; } = new CancellationTokenSource();

  public List<PlayerData> resultsPlayers { get; set; } = new List<PlayerData>();

  public List<Club> resultsClubs { get; set; } = new List<Club>();

  public List<InternationalTeam> resultInternationalTeams { get; set; } = new List<InternationalTeam>();

  public PlayerSearch() => this.Reset();

  public void Reset()
  {
    this.interestedOnly = false;
    this.selectedPositions.Clear();
    this.searchString = "";
    this.roleID = 0;
    this.natID = ~CountryAssociationID.Undefined;
    this.countryID = CountryAssociationID.NoAssociation;
    this.leagueID = eLeagueDataId.NoLeague;
    this.clubID = -1;
    this.minRating = 61;
    this.maxRating = 99;
    this.minAge = 15;
    this.maxAge = 99;
    this.maxContractMonths = 60;
    this.selectedAttributes.Clear();
    this.minVal = 0;
    this.maxVal = 150000000;
    this.TransferSearchStatus = eTransferSearchStatus.Any;
    this.ContractSearchStatus = ContractSearchEnquiry.Any;
  }

  internal List<PlayerData> Search(CancellationToken token)
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    if (this.maxAge == 35)
      this.maxAge = 99;
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (token.IsCancellationRequested)
      {
        playerDataList.Clear();
        return playerDataList;
      }
      this.playerData = playerData;
      if (!this.playerData.IsRetired && (this.natID == CountryAssociationID.NoAssociation || this.playerData.CountryDataId == this.natID) && (this.countryID == CountryAssociationID.NoAssociation || this.playerData.AssociationID == this.countryID) && (this.leagueID == eLeagueDataId.NoLeague || this.playerData.ClubId == (short) -1 || this.leagueID == Club.GetLeagueDataId(this.playerData.ClubId)) && this.playerData.Contract.RemainingMonths <= (double) this.maxContractMonths)
      {
        int num1 = this.playerData.Value;
        if (num1 >= this.minVal && num1 <= this.maxVal)
        {
          int age = this.playerData.Age;
          if (age >= this.minAge && age <= this.maxAge && (this.roleID == 0 || (int) this.playerData.Description == this.roleID))
          {
            if (this.ContractSearchStatus != ContractSearchEnquiry.Any && this.playerData.Contract != null)
            {
              switch (this.ContractSearchStatus)
              {
                case ContractSearchEnquiry.SixMonths:
                  if (this.playerData.Contract.RemainingMonths < 6.0)
                    break;
                  continue;
                case ContractSearchEnquiry.TwelveMonths:
                  if (this.playerData.Contract.RemainingMonths < 12.0)
                    break;
                  continue;
                case ContractSearchEnquiry.EighteenMonths:
                  if (this.playerData.Contract.RemainingMonths < 18.0)
                    break;
                  continue;
                case ContractSearchEnquiry.TwentyFourMonths:
                  if (this.playerData.Contract.RemainingMonths >= 24.0)
                    continue;
                  break;
              }
            }
            switch (this.TransferSearchStatus)
            {
              case eTransferSearchStatus.NotListed:
                if (playerData.IsFreeAgent || playerData.IsTransferListed || TransfersController.instance.LoanManager.IsPlayerOnLoanList(playerData))
                  continue;
                break;
              case eTransferSearchStatus.Listed:
                if (playerData.IsFreeAgent || !playerData.IsTransferListed)
                  continue;
                break;
              case eTransferSearchStatus.LoanListed:
                if (playerData.IsFreeAgent || !TransfersController.instance.LoanManager.IsPlayerOnLoanList(playerData))
                  continue;
                break;
              case eTransferSearchStatus.FreeAgent:
                if (!this.playerData.IsFreeAgent)
                  continue;
                break;
            }
            if (this.selectedPositions.Count > 0)
            {
              int num2 = 0;
              bool flag = false;
              foreach (int selectedPosition in this.selectedPositions)
              {
                if ((playerData.Position & selectedPosition) > 0)
                  ++num2;
              }
              if (num2 >= this.selectedPositions.Count)
                flag = true;
              if (!flag)
                continue;
            }
            if (!this.interestedOnly || playerData.WillTalkToClub(currentManagedClubId) && !playerData.IsRetiring && (int) playerData.ClubId != (int) currentManagedClubId)
            {
              if (this.selectedAttributes.Count > 0)
              {
                if (this.HasSelectedAttribute(playerData))
                  playerDataList.Add(playerData);
              }
              else
                playerDataList.Add(playerData);
            }
          }
        }
      }
    }
    playerDataList.Sort((Comparison<PlayerData>) ((a, b) => (int) b.RatingQuick - (int) a.RatingQuick));
    return playerDataList;
  }

  private bool HasSelectedAttribute(PlayerData data)
  {
    PlayerAttributes attributesForDisplay = Attribs.GetAttributesForDisplay(data);
    int num = 0;
    for (int index1 = 0; index1 < this.selectedAttributes.Count; ++index1)
    {
      for (int index2 = 0; index2 < ((IEnumerable<float>) attributesForDisplay.attrsDisplay).Count<float>(); ++index2)
      {
        if (index2 == this.selectedAttributes[index1].attributeID && (double) attributesForDisplay.attrsDisplay[index2] >= (double) this.selectedAttributes[index1].minimumValue && (double) attributesForDisplay.attrsDisplay[index2] <= (double) this.selectedAttributes[index1].maximumValue)
          ++num;
      }
    }
    return num >= this.selectedAttributes.Count;
  }

  public List<PlayerData> SearchByName(CancellationToken token)
  {
    List<PlayerData> results = new List<PlayerData>();
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (token.IsCancellationRequested)
      {
        results.Clear();
        return results;
      }
      this.AddPlayerIfMatch(playerData, this.searchString, results);
    }
    return this.OrderResults(results);
  }

  public List<PlayerData> SearchByName()
  {
    List<PlayerData> results = new List<PlayerData>();
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
      this.AddPlayerIfMatch(playerData, this.searchString, results);
    return this.OrderResults(results);
  }

  private void AddPlayerIfMatch(
    PlayerData playerData,
    string searchString,
    List<PlayerData> results)
  {
    if ((playerData.IsRetired ? 0 : (playerData.NameContains(searchString) ? 1 : 0)) == 0)
      return;
    results.Add(playerData);
  }

  private List<PlayerData> OrderResults(List<PlayerData> results)
  {
    results.Sort((Comparison<PlayerData>) ((a, b) => b.Value - a.Value));
    return results;
  }

  public void PopulateLeagues(CountryAssociationID associationID)
  {
    this.leagueList.Clear();
    if (associationID > ~CountryAssociationID.Undefined)
    {
      foreach (eLeagueDataId key in Game.instance.g_LeagueData.Keys)
      {
        LeagueData leagueData = Game.instance.g_LeagueData[key];
        if (leagueData.AssociationID == associationID)
          this.leagueList.Add(key, leagueData);
      }
      KeyValuePair<eLeagueDataId, LeagueData> keyValuePair = this.leagueList.First<KeyValuePair<eLeagueDataId, LeagueData>>();
      this.PopulateClubs(keyValuePair.Value);
      keyValuePair = this.leagueList.First<KeyValuePair<eLeagueDataId, LeagueData>>();
      this.leagueID = keyValuePair.Value.Id;
    }
    else
      this.leagueID = eLeagueDataId.NoLeague;
  }

  public void PopulateClubs(LeagueData league)
  {
    this.clubList.Clear();
    foreach (short clubId in league.ClubIdList)
    {
      Club club = Game.instance.g_ClubData[(int) clubId];
      this.clubList.Add((int) clubId, club);
    }
  }

  public async Task Search()
  {
    PlayerSearch playerSearch = this;
    playerSearch.searching = true;
    playerSearch.resultsPlayers.Clear();
    playerSearch.SearchCancel = new CancellationTokenSource();
    // ISSUE: reference to a compiler-generated method
    playerSearch.SearchTask = Task.Run(new Func<Task>(playerSearch.\u003CSearch\u003Eb__129_0), playerSearch.SearchCancel.Token);
    await playerSearch.SearchTask;
    playerSearch.DisposeSearchTask();
    playerSearch.searching = false;
    Action<PlayerSearch> onSearchComplete = PlayerSearch.OnSearchComplete;
    if (onSearchComplete == null)
      return;
    onSearchComplete(playerSearch);
  }

  public void DisposeSearchTask()
  {
    if (!this.SearchTask.IsCompleted)
      return;
    this.SearchTask.Dispose();
  }

  public bool IsSearchFinished()
  {
    return this.SearchTask.IsCompleted && !this.SearchCancel.IsCancellationRequested;
  }

  protected async Task GetSearchResults(CancellationToken token)
  {
    this.resultsPlayers = this.Search(token);
  }

  public async Task QuickSearch(string searchString)
  {
    PlayerSearch playerSearch = this;
    playerSearch.searching = true;
    playerSearch.searchString = Helpers.RemoveDiacritics(searchString).ToLower();
    playerSearch.resultsPlayers.Clear();
    playerSearch.resultsClubs.Clear();
    playerSearch.resultInternationalTeams.Clear();
    playerSearch.SearchCancel = new CancellationTokenSource();
    // ISSUE: reference to a compiler-generated method
    playerSearch.SearchTask = Task.Run(new Func<Task>(playerSearch.\u003CQuickSearch\u003Eb__133_0), playerSearch.SearchCancel.Token);
    await playerSearch.SearchTask;
    playerSearch.DisposeSearchTask();
    playerSearch.searching = false;
    Action<PlayerSearch> onSearchComplete = PlayerSearch.OnSearchComplete;
    if (onSearchComplete == null)
      return;
    onSearchComplete(playerSearch);
  }

  protected async Task GetQuickSearchResults(CancellationToken token)
  {
    PlayerSearch playerSearch = this;
    playerSearch.resultsPlayers = playerSearch.SearchByName(token);
    if (token.IsCancellationRequested)
      return;
    List<Club> values = Game.instance.g_ClubData.Values;
    Dictionary<CountryAssociationID, InternationalTeam> internationalTeam = Game.instance.g_InternationalTeam;
    playerSearch.resultInternationalTeams = internationalTeam.Values.ToList<InternationalTeam>();
    if (playerSearch.searchString.Length <= 0)
      return;
    // ISSUE: reference to a compiler-generated method
    playerSearch.resultsClubs = values.Where<Club>(new Func<Club, bool>(playerSearch.\u003CGetQuickSearchResults\u003Eb__134_0)).ToList<Club>();
    // ISSUE: reference to a compiler-generated method
    playerSearch.resultInternationalTeams = internationalTeam.Values.Where<InternationalTeam>(new Func<InternationalTeam, bool>(playerSearch.\u003CGetQuickSearchResults\u003Eb__134_1)).ToList<InternationalTeam>();
  }
}
