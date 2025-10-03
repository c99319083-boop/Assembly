// Decompiled with JetBrains decompiler
// Type: PlayerContract
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class PlayerContract
{
  public const int MaxContractLength = 5;
  private const byte MaxOneYearContractsPerClub = 3;
  private const int MaxContractLengthOver32 = 3;
  private const int MinNewContractLengthMonths = 10;

  public DateTime ExpiryDate { get; set; }

  public int Wage { get; set; }

  public PlayerContract()
  {
  }

  public PlayerContract(PlayerData playerData, Club club) => this.Generate(playerData, club);

  public PlayerContract(PlayerData playerData, Club club, int length)
  {
    this.GenerateNewContractWages(playerData, club, this.LengthMultiplier(length));
    this.ExpiryDate = PlayerContract.ConvertContractYearsToDate(length);
  }

  public PlayerContract(int length, double wageModifier)
  {
    this.GenerateNewContractWages(wageModifier, this.LengthMultiplier(length));
    this.ExpiryDate = PlayerContract.ConvertContractYearsToDate(length);
  }

  public void CreateNew(ContractInfo contractInfo)
  {
    this.ExpiryDate = contractInfo.ExpiryDate;
    this.Wage = contractInfo.Wage;
  }

  public void GenerateInitial(PlayerContractHelper playerContractHelper, int leagueStartYear)
  {
    int initialLength = this.GenerateInitialLength(playerContractHelper);
    this.GenerateInitialWage(initialLength, playerContractHelper);
    this.ExpiryDate = new DateTime(leagueStartYear + initialLength, (int) playerContractHelper.LeagueStartMonth, 1, 0, 0, 0);
  }

  private void GenerateInitialWage(int contractLength, PlayerContractHelper playerContractHelper)
  {
    this.GenerateNewContractWages(playerContractHelper.PlayerData.WageModifierForClub(playerContractHelper), this.LengthMultiplier(contractLength));
    this.Wage = MonetaryHelpers.RoundMonetaryValue((double) this.Wage);
  }

  private int GenerateInitialLength(PlayerContractHelper helper)
  {
    int min = 2;
    if (helper.TeamOneYearContractCount < (byte) 3 && !helper.PlayerData.IsTransferBanned)
      min = 1;
    int max = 5;
    if (helper.PlayerData.Age >= 32 /*0x20*/)
      max = 3;
    int initialLength = 2;
    if (!helper.PlayerData.IsOnLoan)
      initialLength = Game.instance.Random.GetRand(min, max);
    if (initialLength == 1)
      ++helper.TeamOneYearContractCount;
    return initialLength;
  }

  public void Expire()
  {
    this.ExpiryDate = DateTime.MinValue;
    this.Wage = 0;
  }

  public byte YearsLeft
  {
    get
    {
      DateTime dateTime = this.ExpiryDate;
      int year1 = dateTime.Year;
      dateTime = Player.GetNextContractExpiryDate();
      int year2 = dateTime.Year;
      return (byte) (year1 - year2 + 1);
    }
  }

  public bool CanExtend(int age) => (int) this.YearsLeft < PlayerContract.MaximumOfferLength(age);

  public double RemainingDays => (this.ExpiryDate - Game.instance.CurrentDate).TotalDays;

  public double RemainingMonths => this.RemainingDays / 30.44;

  public float RemainingYears => (float) this.RemainingDays / 365f;

  public double ReleaseCompensationAmount
  {
    get => Math.Ceiling(this.RemainingDays / 7.0) * (double) this.Wage / 2.0;
  }

  public static int MaximumOfferLength(int age) => age >= 32 /*0x20*/ ? 3 : 5;

  internal bool IsLessThanDays(int numberOfDays) => this.RemainingDays < (double) numberOfDays;

  internal ContractInfo GenerateNewForUnmanagedClub(Club club, PlayerData playerData)
  {
    int minimum = club.IsTransferWindowOpen ? 1 : 2;
    this.Generate(playerData, club, this.GenerateNewLengthForUnmanagedClub(minimum, playerData.Age));
    ContractInfo forUnmanagedClub = new ContractInfo();
    forUnmanagedClub.Wage = this.Wage;
    forUnmanagedClub.ExpiryDate = this.ExpiryDate;
    return forUnmanagedClub;
  }

  public int GenerateNewLengthForUnmanagedClub(int minimum, int age)
  {
    int val2 = age < 23 ? 3 : 1;
    int num1 = Math.Max(minimum, val2);
    int num2 = (age >= 32 /*0x20*/ ? 3 : 5) - num1 + 1;
    return (int) (((double) Game.instance.Random.BellCurve(4) + 0.5) * (double) num2) + num1;
  }

  internal static DateTime ConvertContractYearsToDate(int numYears, eLeagueDataId leagueId = eLeagueDataId.NoLeague)
  {
    LeagueData userClubLeagueData;
    if (leagueId == eLeagueDataId.NoLeague || !Game.instance.g_LeagueData.TryGetValue(leagueId, out userClubLeagueData))
      userClubLeagueData = Game.CurrentUserClubLeagueData;
    DateTime contractExpiryDate = Player.GetNextContractExpiryDate(userClubLeagueData);
    return new DateTime(contractExpiryDate.Year + (numYears - 1), contractExpiryDate.Month, contractExpiryDate.Day);
  }

  public void Generate(PlayerData playerData, Club club, int minLength = 2)
  {
    int forUnmanagedClub = this.GenerateNewLengthForUnmanagedClub(minLength, playerData.Age);
    this.ExpiryDate = PlayerContract.ConvertContractYearsToDate(forUnmanagedClub, club.LeagueID);
    this.GenerateNewContractWages(playerData, club, this.LengthMultiplier(forUnmanagedClub));
    if (club.IsUserManaged)
      this.Wage = (int) ValueModifierController.ApplyModifier(ModifierType.WageNegotiator, (double) this.Wage);
    this.Wage = MonetaryHelpers.RoundMonetaryValue((double) this.Wage);
  }

  public void GenerateNewContractWages(PlayerData playerData, Club club, double lengthMultiplier)
  {
    int num = (int) (playerData.WageModifierForClub(club) * lengthMultiplier);
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    if ((int) currentManagedClubId == (int) club.ID)
    {
      UnlockedManagerTraitData trait;
      if (!playerData.IsOwnedBy(currentManagedClubId) && ManagerTraitsController.Instance.TryGetTrait(TraitId.HardBargain, out trait))
        num = Math.Max(0, (int) Helpers.ApplyPercentageModifier((float) num, trait.CurrentLevelData.AffectAmount));
      if (playerData.IsOwnedBy(currentManagedClubId) && ManagerTraitsController.Instance.TryGetTrait(TraitId.ToughNegotiator, out trait))
        num = Math.Max(0, (int) Helpers.ApplyPercentageModifier((float) num, trait.CurrentLevelData.AffectAmount));
    }
    this.Wage = Math.Max(num, 50);
  }

  public void GenerateNewContractWages(double wageModifierForClub, double lengthMultiplier)
  {
    this.Wage = Math.Max((int) (wageModifierForClub * lengthMultiplier), 50);
  }

  public void ExtendNonUserManagedPlayer(
    bool isLoanedToClub,
    short loanParentClubId,
    short clubId,
    PlayerData playerData)
  {
    int forUnmanagedClub = this.GenerateNewLengthForUnmanagedClub(2, playerData.Age);
    this.ExpiryDate = this.ExpiryDate.AddYears(forUnmanagedClub - 1);
    PlayerContractHelper helper = new PlayerContractHelper()
    {
      PlayerData = playerData
    };
    if (isLoanedToClub)
      helper.SetupForClub(loanParentClubId);
    else
      helper.SetupForClub(clubId);
    this.GenerateNewContractWageForUnmanagedClub(helper, forUnmanagedClub);
  }

  private void GenerateNewContractWageForUnmanagedClub(
    PlayerContractHelper helper,
    int contractLength)
  {
    this.GenerateNewContractWages(helper.PlayerData.WageModifierForClub(helper), this.LengthMultiplier(contractLength));
    this.Wage = MonetaryHelpers.RoundMonetaryValue((double) this.Wage);
  }

  public float CalculateExpectedNewLength(int age, bool isUserClub = false)
  {
    int num = this.MinimumContractOfferLength(age, isUserClub);
    return (float) Math.Round((double) (PlayerContract.MaximumOfferLength(age) - num) / 2.0 + (double) num);
  }

  public int MinimumContractOfferLength(int age, bool isUserClub = false)
  {
    int val1 = 1;
    if ((double) this.RemainingYears <= 0.5)
      val1 = 2;
    if (isUserClub)
      val1 = (int) this.YearsLeft + 1;
    if (age <= 22)
      val1 = Math.Max(val1, 3);
    return val1;
  }

  internal void TryGiveUnmanagedClubPlayerNewContract(
    PlayerContractHelper helper,
    PlayerData playerData)
  {
    int remainingDays = (int) this.RemainingDays;
    if (remainingDays > 396 && (remainingDays > 732 || Game.instance.Random.GetRand(10) >= 7) || (playerData.Age >= 40 || !playerData.WillPlayerRenewContract()) && (helper.IsPlayableLeague || playerData.IsNotNeededByClub))
      return;
    this.Generate(playerData, playerData.ClubData);
  }

  public void EnsureNotExpireBeforeYears(DateTime returnDate)
  {
    while (returnDate > this.ExpiryDate)
      this.ExpiryDate = this.ExpiryDate.AddYears(1);
  }

  internal void EnsureNotExpireBefore(DateTime date)
  {
    if (!(this.ExpiryDate <= date))
      return;
    this.ExpiryDate = date.AddMonths(1);
    this.ExpiryDate = this.ExpiryDate.AddDays((double) (1 - this.ExpiryDate.Day));
  }

  internal double LengthMultiplier(int contractLength)
  {
    return 1.0 + (double) (contractLength - 1) / 40.0;
  }

  public void SetExpiryDate(int numYears)
  {
    this.ExpiryDate = PlayerContract.ConvertContractYearsToDate(numYears);
  }
}
