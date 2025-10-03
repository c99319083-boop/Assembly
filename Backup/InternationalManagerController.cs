// Decompiled with JetBrains decompiler
// Type: InternationalManagerController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class InternationalManagerController
{
  public const byte CompetitionEndResultConfidenceMultiplier = 25;
  public const byte MatchConfidenceDefault = 5;
  public const byte MatchConfidenceBigResult = 25;
  public const byte UserJobOffersAmount = 3;
  private List<InternationalTeam> currentJobOffers = new List<InternationalTeam>();
  private InternationalTeam currentPremiumJobOffer = new InternationalTeam();

  public Dictionary<int, InternationalManager> InternationalManagers { get; set; } = new Dictionary<int, InternationalManager>();

  public InternationalManagerHiringScheduler HiringScheduler { get; set; } = new InternationalManagerHiringScheduler();

  public List<InternationalTeam> CurrentJobOffers
  {
    get
    {
      if (this.currentJobOffers == null || this.currentJobOffers.Count == 0 || this.AreJobOffersInvalid())
        this.RefreshJobOffers();
      return this.currentJobOffers;
    }
  }

  public InternationalTeam CurrentPremiumJobOffer
  {
    get
    {
      if (this.currentPremiumJobOffer == null || this.AreJobOffersInvalid())
        this.RefreshJobOffers();
      return this.currentPremiumJobOffer;
    }
  }

  public void SpawnManagerForCountry(CountryAssociationID countryId)
  {
    CountryAssociationID countrydataid = countryId;
    Generator.NameParts name = Generator.GetName(countrydataid);
    int num = 5;
    ManagerData managerData1 = new ManagerData();
    managerData1.Rating = (byte) Game.instance.Random.GetRand(num - 1, num + 1);
    managerData1.CountryDataId = countrydataid;
    managerData1.DateOfBirth = Generator.GetManagerDOB();
    managerData1.Forename = name.Forename;
    managerData1.Surname = name.Surname;
    managerData1.ClubId = (short) -1;
    managerData1.Status = ManagerStatus.Unemployed;
    ManagerData managerData2 = managerData1;
    Game.instance.ManagerController.SpawnManager(managerData2);
    Game.instance.ManagerController.SetManagerUnemployed(managerData2.Id);
    this.StartJob(managerData2, Game.GetInternationalTeam(countryId));
  }

  public void InitManagers()
  {
    foreach (InternationalTeam team in Game.instance.g_InternationalTeam.Values)
    {
      if (team.ManagerID > 0)
      {
        int key = Game.instance.ManagerController.ManagerWikiIdLookup[team.ManagerID];
        this.StartJob(Game.instance.ManagerController.ManagerDataList[key], team);
      }
      else
      {
        team.ManagerID = -1;
        InternationalController.Instance.ManagerController.HiringScheduler.AddCountryLookingForManager(team.AssociationID);
      }
    }
  }

  public InternationalManager CreateManager(ManagerData manager)
  {
    int id = manager.Id;
    InternationalManager manager1 = new InternationalManager()
    {
      ManagerID = id
    };
    this.InternationalManagers.Add(id, manager1);
    return manager1;
  }

  public InternationalManager CreateOrGetManager(ManagerData manager)
  {
    InternationalManager manager1;
    if (!this.InternationalManagers.TryGetValue(manager.Id, out manager1))
      manager1 = this.CreateManager(manager);
    return manager1;
  }

  public bool IsManagerEmployed(ManagerData manager)
  {
    InternationalManager internationalManager;
    return this.InternationalManagers.TryGetValue(manager.Id, out internationalManager) && internationalManager.TeamID != CountryAssociationID.NoAssociation;
  }

  public void StartJob(ManagerData manager, InternationalTeam team)
  {
    InternationalManager orGetManager = this.CreateOrGetManager(manager);
    if (orGetManager.TeamID != CountryAssociationID.NoAssociation)
      orGetManager.LeaveTeam();
    team.HireManager(orGetManager);
    orGetManager.StartJob(team);
  }

  public static void AdjustIntManagerConfidence(Fixture fixture)
  {
    InternationalTeam internationalTeam1 = Game.instance.g_InternationalTeam[fixture.InternationalHomeTeamID];
    InternationalTeam internationalTeam2 = Game.instance.g_InternationalTeam[fixture.InternationalAwayTeamID];
    if (InternationalManagerController.IsManagerIDValid(internationalTeam1.ManagerID))
      internationalTeam1.Manager.AdjustConfindence(internationalTeam1, internationalTeam2, fixture);
    if (!InternationalManagerController.IsManagerIDValid(internationalTeam2.ManagerID))
      return;
    internationalTeam2.Manager.AdjustConfindence(internationalTeam2, internationalTeam1, fixture);
  }

  public static bool IsManagerIDValid(int managerId) => managerId > -1;

  private void RefreshJobOffers()
  {
    this.currentJobOffers = this.GenerateUserJobOffers();
    this.currentPremiumJobOffer = this.GeneratePremiumJobOffers();
  }

  private List<InternationalTeam> GenerateUserJobOffers()
  {
    return this.GetUserJobOffers(InternationalExpectations.GetExpectationsForUserManager(), 3, true);
  }

  private InternationalTeam GeneratePremiumJobOffers()
  {
    InternationalTeam.CompetitionResult expectationsForUserManager = InternationalExpectations.GetExpectationsForUserManager();
    if (expectationsForUserManager != InternationalTeam.CompetitionResult.WIN)
      --expectationsForUserManager;
    return this.GetUserJobOffers(expectationsForUserManager, 1, true).First<InternationalTeam>();
  }

  private List<InternationalTeam> GetUserJobOffers(
    InternationalTeam.CompetitionResult expectation,
    int offerAmount,
    bool shuffleResults = false)
  {
    List<InternationalTeam> list1 = Game.instance.g_InternationalTeam.Values.Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.CurrentExpectation == expectation)).ToList<InternationalTeam>();
    if (list1.Count <= 0)
      list1 = Game.instance.g_InternationalTeam.Values.ToList<InternationalTeam>();
    List<InternationalTeam> list2 = list1.Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.AssociationID != Game.instance.CurrentManagedAssociationId)).ToList<InternationalTeam>();
    if (shuffleResults)
      list2.Shuffle<InternationalTeam>();
    return list2.Take<InternationalTeam>(offerAmount).ToList<InternationalTeam>();
  }

  private bool AreJobOffersInvalid()
  {
    for (int index = 0; index < this.currentJobOffers.Count; ++index)
    {
      if (this.IsJobOfferInvalid(this.currentJobOffers[index]))
        return true;
    }
    return this.IsJobOfferInvalid(this.currentPremiumJobOffer) || this.currentJobOffers.Contains(this.currentPremiumJobOffer);
  }

  private bool IsJobOfferInvalid(InternationalTeam internationalTeam)
  {
    return internationalTeam.AssociationID == Game.instance.CurrentManagedAssociationId;
  }

  public static bool IsManagerAtHighestExpectation()
  {
    return InternationalExpectations.GetExpectationsForUserManager() == InternationalTeam.CompetitionResult.WIN;
  }

  public enum Confidence
  {
    Sacked = 1,
    ExpectationNotMet = 25, // 0x00000019
    InTrouble = 45, // 0x0000002D
  }
}
