// Decompiled with JetBrains decompiler
// Type: Sponsor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class Sponsor
{
  public const byte TotalSponsors = 4;
  public const int OneSeasonMultiplierMinimum = 75;
  public const int OneSeasonMultiplierMaximum = 80 /*0x50*/;
  public const int TwoSeasonMultiplierMinimum = 80 /*0x50*/;
  public const int TwoSeasonMultiplierMaximum = 85;
  public int ID;
  public int PerSeasonAmount;
  public int Seasons;
  public Sponsor.PaymentFrequency PayFrequency;

  public static List<int> GetAvailableSponsors()
  {
    return new List<int>() { 2, 1, 3, 4 };
  }

  public static bool ShouldGenerateSponsors()
  {
    int currentSeasonId = Game.instance.g_season.FindCurrentSeasonID();
    return Game.instance.managedClub[Game.instance.g_currUser].CurrentSponsor.ID == 0 && Game.instance.CurrentManagedClub.SponsorSeasonID != currentSeasonId || Game.instance.managedClub[Game.instance.g_currUser].AvailableSponsors.Count == 0;
  }

  public static void GenerateSponsors()
  {
    Game.instance.managedClub[Game.instance.g_currUser].AvailableSponsors.Clear();
    Game.instance.CurrentManagedClub.SponsorSeasonID = Game.instance.g_season.FindCurrentSeasonID();
    for (int index = 0; index < 4; ++index)
    {
      int id = index + 1;
      Sponsor sponsor = new Sponsor();
      sponsor.GenerateSponsor(id);
      Game.instance.managedClub[Game.instance.g_currUser].AvailableSponsors.Add(sponsor);
    }
  }

  public void GenerateSponsor(int id)
  {
    this.ID = id;
    this.Seasons = id > 2 ? (id > 4 ? (id > 6 ? 2 : 1) : 2) : 1;
    this.PerSeasonAmount = this.GenerateSeasonAmount(this.Seasons);
    if (id % 2 == 0)
    {
      this.PayFrequency = Sponsor.PaymentFrequency.Monthly;
    }
    else
    {
      this.PayFrequency = Sponsor.PaymentFrequency.Annual;
      this.PerSeasonAmount = (int) ((double) this.PerSeasonAmount * 0.60000002384185791);
    }
  }

  public int GetPerSeasonAmount()
  {
    return (int) ValueModifierController.ApplyModifier(ModifierType.Sponsorship, (double) this.PerSeasonAmount);
  }

  public bool IsUserSponsor() => this.ID == Game.instance.CurrentManagedClub.CurrentSponsor.ID;

  private int GenerateSeasonAmount(int Seasons)
  {
    int num1 = Economy.CalcSponsorshipMoney(Game.CurrentUserClubData);
    int num2 = 0;
    switch (Seasons)
    {
      case 1:
        num2 = Game.instance.Random.GetRand(75, 80 /*0x50*/);
        break;
      case 2:
        num2 = Game.instance.Random.GetRand(80 /*0x50*/, 85);
        break;
    }
    return (int) ValueModifierController.ApplyModifier(ModifierType.Sponsorship, (double) (num1 / 100 * num2));
  }

  public string GetSponsorAmountPerTime()
  {
    int perSeasonAmount = this.GetPerSeasonAmount();
    string translation = this.PayFrequency.GetTranslation();
    string sponsorAmountPerTime;
    switch (this.PayFrequency)
    {
      case Sponsor.PaymentFrequency.Weekly:
        sponsorAmountPerTime = $"{MonetaryHelpers.GetValueTextPrecise((double) (perSeasonAmount / 52))} {translation}";
        break;
      case Sponsor.PaymentFrequency.Monthly:
        sponsorAmountPerTime = $"{MonetaryHelpers.GetValueTextPrecise((double) (perSeasonAmount / 12))} {translation}";
        break;
      case Sponsor.PaymentFrequency.Annual:
        sponsorAmountPerTime = $"{MonetaryHelpers.GetValueTextPrecise((double) perSeasonAmount)} {translation}";
        break;
      default:
        sponsorAmountPerTime = $"{MonetaryHelpers.GetValueTextPrecise((double) (perSeasonAmount / 52))} {translation}";
        break;
    }
    return sponsorAmountPerTime;
  }

  public enum PaymentFrequency
  {
    Weekly,
    Monthly,
    Annual,
  }
}
