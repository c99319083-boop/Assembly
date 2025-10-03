// Decompiled with JetBrains decompiler
// Type: ManagerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
[DebuggerDisplay("{Name} ({Id}) - Rating: {Rating}")]
public class ManagerData : PersonData
{
  public const int NoManager = -1;
  public const int UserManagerId = 0;
  private const byte RetireBaseChance = 50;
  private const byte RetireChanceIncrement = 10;
  public const int HoneyMoonPeriodWeeks = 20;
  private const byte RetireAge = 60;
  internal const byte RetireMaxAge = 76;
  internal const byte MaxHireAge = 74;
  private const byte ResignYears = 2;
  private const byte ResignBaseChance = 70;
  private const byte ResignBaseIncrement = 10;
  private const byte WorldNewsRatingLimit = 8;
  public const byte RumourGameAmount = 30;
  public const int MaxRating = 10;

  public short ClubId { get; set; } = -1;

  public int ManagerDataId { get; set; }

  public byte Rating { get; set; }

  public CareerEntryList CareerHistory { get; set; } = new CareerEntryList();

  public bool HasMediaSpeculation { get; set; }

  public bool HasBoardMessage { get; set; }

  public bool RetireThisSeason { get; set; }

  public bool ResignThisSeason { get; set; }

  public ManagerStatus Status { get; set; }

  public int GamesInTrouble { get; set; }

  public byte BoardConfidence { get; set; } = 50;

  public byte InTroubleConfidence { get; set; }

  public int WeeksAtClub => this.HasCareerHistories ? this.LastClubCareer.WeeksHere : 0;

  public bool IsHoneymoonPeriod => this.WeeksAtClub < 20;

  public bool IsUser => this.Id == 0;

  public Club Club => Game.clubData(this.ClubId);

  public ManagerData()
  {
  }

  public ManagerData(string[] fields)
  {
    this.Forename = "";
    this.Surname = "";
    this.CountryDataId = (CountryAssociationID) int.Parse(fields[3]);
    this.DateOfBirth = new DateTime().FromEpochSeconds((long) int.Parse(fields[4]));
    this.ClubId = short.Parse(fields[5]);
    this.PhotoFileName = "";
    this.ManagerDataId = int.Parse(fields[9]);
    this.Rating = (byte) 1;
  }

  public void LoadNamePack(string forenameString, string surNameString, string photoUrlString)
  {
    this.Forename = forenameString;
    this.Surname = surNameString;
    this.PhotoFileName = photoUrlString;
  }

  public void StartJob(short clubId)
  {
    this.ClubId = clubId;
    this.Status = ManagerStatus.EmployedSafe;
    this.BoardConfidence = (byte) 50;
    this.CareerHistory.CareerEntries.Add(new CareerEntry(clubId, Game.instance.CurrentDate, Season.GetCurrentSeasonID()));
  }

  public void ProcessSeason(int expectedPos, int finishedPos)
  {
    this.AdjustRating(expectedPos, finishedPos);
    if (this.IsUser)
      return;
    this.CheckRetireResign();
  }

  private void CheckRetireResign()
  {
    if (this.RetireThisSeason)
    {
      this.Retire();
    }
    else
    {
      if (this.CheckRetireNextSeason())
        this.SetRetire();
      if (this.ResignThisSeason && this.ClubId != (short) -1)
        this.Resign();
      else if (this.CheckResignNextSeason())
        this.SetResign();
      this.HasMediaSpeculation = false;
      this.HasBoardMessage = false;
    }
  }

  private void AdjustRating(int expectedPos, int finishedPos)
  {
    int num = expectedPos - finishedPos;
    if (num >= 2)
    {
      this.Rating = (byte) MathSM.Clamp<int>((int) this.Rating + 1, 1, 10);
      if (!this.ShouldCreateMessage())
        return;
      MessageManager.ManagerImproved(this.Id, this.ClubId);
    }
    else
    {
      if (num > -2)
        return;
      this.Rating = (byte) MathSM.Clamp<int>((int) this.Rating - 1, 1, 10);
    }
  }

  public void AdjustRating(int ratingModifier)
  {
    this.Rating = (byte) MathSM.Clamp<int>((int) this.Rating + ratingModifier, 1, 10);
  }

  public void EndOfSeasonRumourCheck()
  {
    if (this.Status != ManagerStatus.EmployedSafe)
      return;
    this.CheckResignRumour();
  }

  private void CheckResignRumour()
  {
    DateTime dateTime = Game.instance.CurrentDate;
    int year1 = dateTime.Year;
    dateTime = this.LastClubCareer.StartDate;
    int year2 = dateTime.Year;
    if (year1 - year2 < 2 || !this.ShouldCreateMessage())
      return;
    this.HasMediaSpeculation = true;
    MessageManager.ManagerResignRumour(this.Id, this.ClubId);
  }

  private bool CheckRetireNextSeason()
  {
    int age = this.Age;
    if (age >= 76)
      return true;
    if (age < 60)
      return false;
    int num = 50 + (age - 60) * 10;
    return Game.instance.Random.GetRand(0, 100) < num;
  }

  private void SetRetire()
  {
    this.RetireThisSeason = true;
    if (this.ClubId == (short) -1 || !this.ShouldCreateMessage())
      return;
    MessageManager.ManagerRetireAnnouncement(this.Id, this.ClubId);
  }

  private void Retire()
  {
    if (this.ShouldCreateMessage())
      MessageManager.ManagerRetireFinal(this.Id, this.ClubId);
    this.Status = ManagerStatus.Retired;
    this.LeaveClub(true);
    Game.instance.ManagerController.UnemployedManagers.Remove(this.Id);
  }

  private bool CheckResignNextSeason()
  {
    if (this.HasCareerHistories)
    {
      int num1 = Game.instance.CurrentDate.Year - this.LastClubCareer.StartDate.Year;
      if (num1 >= 2)
      {
        int num2 = 70 + (num1 - 2) * 10;
        int num3 = Game.instance.Random.GetRand(0, 100) < num2 ? 1 : 0;
        if (num3 != 0)
          return num3 != 0;
        if (!this.HasMediaSpeculation)
          return num3 != 0;
        if (!this.ShouldCreateMessage())
          return num3 != 0;
        MessageManager.ManagerResignDenyRumour(this.Id, this.ClubId);
        this.HasMediaSpeculation = false;
        return num3 != 0;
      }
    }
    return false;
  }

  private void SetResign()
  {
    this.ResignThisSeason = true;
    if (!this.ShouldCreateMessage())
      return;
    MessageManager.ManagerResignAnnouncement(this.Id, this.ClubId);
  }

  public void Resign()
  {
    if (this.Age > 76)
    {
      this.Retire();
    }
    else
    {
      if (this.ShouldCreateMessage())
        MessageManager.ManagerResignFinal(this.Id, this.ClubId);
      this.LeaveClub();
    }
  }

  public void LeaveClub(bool retiring = false)
  {
    if (this.ClubId == (short) -1)
      return;
    Game.instance.ManagerController.HiringScheduler.AddClubLookingForManager(this.ClubId);
    this.LastClubCareer.EndDate = Game.instance.CurrentDate;
    this.Club.ManagerId = -1;
    this.ClubId = (short) -1;
    if (retiring)
      return;
    this.Status = ManagerStatus.Unemployed;
    Game.instance.ManagerController.SetManagerUnemployed(this.Id);
  }

  public void Sacked()
  {
    if (this.ShouldCreateMessage())
      MessageManager.ManagerSacked(this.Id, this.ClubId);
    this.LeaveClub();
  }

  public void AdjustConfidence(int amount)
  {
    this.BoardConfidence = (byte) MathSM.Clamp<int>((int) this.BoardConfidence + amount, 0, 100);
  }

  public bool ShouldCreateMessage()
  {
    if (this.ClubId == (short) -1)
      return this.Rating >= (byte) 8;
    return this.Rating >= (byte) 8 && this.Club.transferTier < (byte) 5;
  }

  public void Init(int managerId)
  {
    if (this.ClubId != (short) -1)
      this.StartJob(this.ClubId);
    if (this.ClubId == (short) -1)
    {
      Game.instance.ManagerController.SetManagerUnemployed(managerId);
      this.Status = ManagerStatus.Unemployed;
    }
    else
      this.StartJob(this.ClubId);
  }

  public void WarnUnderPerforming(short clubId)
  {
    this.Status = ManagerStatus.EmployedTrouble;
    this.InTroubleConfidence = this.BoardConfidence;
    if (!this.ShouldCreateMessage() || this.HasMediaSpeculation)
      return;
    MessageManager.ManagerInTrouble(this.Id, clubId);
  }

  public bool ProcessUnderPerformingManager(short clubId)
  {
    ++this.GamesInTrouble;
    if (this.GamesInTrouble == 5)
    {
      if ((int) this.BoardConfidence < (int) this.InTroubleConfidence)
        return true;
      this.GamesInTrouble = 0;
      if (this.ShouldCreateMessage() && !this.HasMediaSpeculation)
      {
        this.HasMediaSpeculation = true;
        MessageManager.ManagerStillInTrouble(this.Id, clubId);
      }
    }
    return false;
  }

  public void CreateStartJobMessages(short clubId, int minManagerRating)
  {
    if (!this.ShouldCreateMessage())
      return;
    MessageManager.ManagerHired(this.Id, clubId);
    if ((int) this.Rating < minManagerRating)
    {
      MessageManager.ManagerLowHiring(this.ManagerDataId, clubId);
    }
    else
    {
      if ((int) this.Rating <= minManagerRating)
        return;
      MessageManager.ManagerHighHiring(this.ManagerDataId, clubId);
    }
  }

  public string Nationality => this.CountryData().Name;

  public DateTime StartDate
  {
    get => this.HasCareerHistories ? this.LastClubCareer.StartDate : DateTime.MinValue;
  }

  public bool CanPoach
  {
    get => this.Status == ManagerStatus.EmployedSafe && !this.IsHoneymoonPeriod && this.Age < 74;
  }

  public bool HasGoodReputationCurrently
  {
    get => this.ClubId != (short) -1 && (int) this.Rating * 10 > this.Club.MinManagerRating;
  }

  public bool HasCareerHistories => this.CareerHistory.CareerEntries.Count > 0;

  public CareerEntry LastClubCareer
  {
    get
    {
      List<CareerEntry> careerEntries = this.CareerHistory.CareerEntries;
      return careerEntries[careerEntries.Count - 1];
    }
  }

  public short GetLastClubFromLeague(eLeagueDataId leagueId)
  {
    for (int index = this.CareerHistory.CareerEntries.Count - 1; index >= 0; --index)
    {
      short clubId = this.CareerHistory.CareerEntries[index].ClubId;
      if (Game.clubData(clubId).LeagueID == leagueId)
        return clubId;
    }
    return -1;
  }

  public void EndOfSeason()
  {
    if (this.Status == ManagerStatus.Retired || this.Status != ManagerStatus.Unemployed && this.Club.IsActive)
      return;
    this.CheckRetireResign();
  }
}
