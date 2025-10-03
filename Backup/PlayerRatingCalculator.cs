// Decompiled with JetBrains decompiler
// Type: PlayerRatingCalculator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class PlayerRatingCalculator
{
  private PlayerData PlayerData;
  private DateTime Date;
  private bool GetTrainingIncrease;
  private int PlayerSeed;
  private bool IsTrainingPlayer;
  private bool IsOwnPlayer;
  private DateTime StartDate;
  private byte StartAge;
  private DateTime PotentialDate;
  private byte PotentialRating;
  private int PotentialAge;
  private float CurrentDateDays;
  private float DeclineDecrease;
  private float DeclineDelay;

  public double CalcRating(PlayerData playerData, DateTime date, bool getTrainingIncrease = false)
  {
    this.PlayerData = playerData;
    this.Date = date;
    this.GetTrainingIncrease = getTrainingIncrease;
    int seed = Game.instance.Random.GetSeed();
    this.SetDataFromPlayer();
    if (this.Date == DateTime.MinValue)
      this.Date = Game.instance.CurrentDate;
    if (this.Date == DateTime.MinValue || this.Date <= this.StartDate && !this.GetTrainingIncrease && !this.IsOwnPlayer)
    {
      Game.instance.Random.SetSeed(seed);
      return (double) this.PlayerData.StartRating;
    }
    double num;
    if (this.PlayerData.Id != -1)
    {
      if (this.IsTrainingPlayer)
        this.SetOwnPlayerTrainingIncreases();
      else
        this.CurrentDateDays = (float) (this.Date - this.StartDate).Days;
      num = !this.ShouldUseIncreasingWave() ? this.GetNonImprovingRating() : this.UseIncreasingWave();
    }
    else
      num = 60.0;
    Game.instance.Random.SetSeed(seed);
    return num;
  }

  public DateTime GetStartDate()
  {
    return this.PlayerData.RespawnDate != DateTime.MinValue ? this.PlayerData.RespawnDate : Game.instance.StartDate;
  }

  private void SetDataFromPlayer()
  {
    this.PlayerSeed = Game.instance.Seed + this.PlayerData.Id;
    Game.instance.Random.SetSeed(this.PlayerSeed);
    this.IsTrainingPlayer = Game.instance.g_trainingManager.TrainingPlayer.ContainsKey(this.PlayerData.Id);
    this.IsOwnPlayer = (int) this.PlayerData.ClubId == (int) Game.GetCurrentUserClubID();
    this.StartDate = this.GetStartDate();
    this.StartAge = this.PlayerData.AgeAtDate(this.StartDate);
    this.PotentialRating = this.PlayerData.GeneratedPotential;
    this.PotentialAge = (int) this.PlayerData.PotentialAge;
    this.PotentialDate = this.PlayerData.PotentialDate;
    if ((int) this.PotentialRating < (int) this.PlayerData.StartRating)
      this.PotentialRating = this.PlayerData.StartRating;
    this.CurrentDateDays = 0.0f;
    this.DeclineDecrease = 0.0f;
    this.DeclineDelay = 0.0f;
  }

  private void SetOwnPlayerTrainingIncreases()
  {
    if (!this.ShouldGetDeclineRating(this.GetDeclineDate(this.PlayerData.GetDeclineAge())))
      this.SetTrainingIncreases(this.PlayerData.Age >= this.PotentialAge);
    else
      this.SetDecliningTrainingIncreases();
  }

  private bool ShouldUseIncreasingWave()
  {
    return !this.PlayerData.StartInDecline && (int) this.PlayerData.StartRating < (int) this.PotentialRating && this.Date < this.PlayerData.PotentialDate;
  }

  private double GetNonImprovingRating()
  {
    DateTime declineDate = this.GetDeclineDate(this.PlayerData.GetDeclineAge(this.PlayerSeed, this.PotentialAge, this.StartAge));
    double nonImprovingRating = (double) this.PlayerData.StartRating;
    if (this.PlayerData.StartInDecline)
    {
      this.PotentialRating = this.PlayerData.StartRating;
      declineDate = this.StartDate;
    }
    else if (this.NotAtDeclineDate(declineDate))
      nonImprovingRating = this.GetPeakRating();
    if (this.ShouldGetDeclineRating(declineDate))
      nonImprovingRating = this.GetDecliningRating(declineDate);
    return nonImprovingRating;
  }

  private bool ShouldGetDeclineRating(DateTime declineDate)
  {
    return this.PlayerData.StartInDecline || this.Date >= declineDate;
  }

  private void SetTrainingIncreases(bool peaked)
  {
    float num = !this.GetTrainingIncrease || peaked ? 0.0f : Training.GetTrainingIncrease(this.PlayerData, TrainingManager.GetIncreaseAmounts());
    TrainingPlayer trainingPlayer;
    if (!Game.instance.g_trainingManager.TrainingPlayer.TryGetValue(this.PlayerData.Id, out trainingPlayer))
      return;
    this.CurrentDateDays = trainingPlayer.DaysIncrease + num;
    this.DeclineDecrease = trainingPlayer.DeclineDecrease + num;
    this.DeclineDelay = trainingPlayer.DeclineDelay + num;
  }

  private void SetDecliningTrainingIncreases()
  {
    float num = this.GetTrainingIncrease ? Training.GetTrainingIncrease(this.PlayerData, TrainingManager.GetIncreaseAmounts()) - TrainingConfig.IncreaseDaysAmount : 0.0f;
    if ((double) num < 0.0)
      num = 0.0f;
    this.DeclineDecrease = Game.instance.g_trainingManager.TrainingPlayer[this.PlayerData.Id].DeclineDecrease + num;
    this.CurrentDateDays = (float) (this.Date - this.StartDate).Days - this.DeclineDecrease;
    if ((double) this.CurrentDateDays >= 0.0)
      return;
    this.CurrentDateDays = 0.0f;
  }

  private double UseIncreasingWave()
  {
    byte num = (byte) ((uint) this.PotentialRating - (uint) this.PlayerData.StartRating);
    int days = (this.PotentialDate - this.StartDate).Days;
    double d = (double) Math.Min((int) this.CurrentDateDays, days) / (double) days * 90.0;
    if (double.IsNaN(d))
      d = 0.0;
    return (double) this.PlayerData.StartRating + Math.Sin(Math.PI / 180.0 * d) * (double) num;
  }

  private bool NotAtDeclineDate(DateTime declineDate) => this.Date < declineDate;

  private double GetPeakRating()
  {
    return this.IsTrainingPlayer ? this.UseIncreasingWave() : (double) this.PlayerData.GeneratedPotential;
  }

  private double GetDecliningRating(DateTime declineDate)
  {
    bool longevity = this.PlayerData.Longevity == PlayerLongevity.Good;
    if (!this.IsTrainingPlayer)
      return this.UseDecreasingWave(declineDate, this.PotentialRating, longevity);
    byte potentialRating = (byte) this.UseIncreasingWave();
    return this.UseDecreasingWave(declineDate, potentialRating, longevity);
  }

  private double UseDecreasingWave(DateTime declineDate, byte potentialRating, bool longevity)
  {
    int days1 = (declineDate - this.StartDate).Days;
    int days2 = (new DateTime(declineDate.Year + 15, this.StartDate.Month, Math.Min(this.StartDate.Day, 28)) - this.StartDate).Days;
    int val2 = (int) potentialRating - (longevity ? Game.instance.Random.GetRand(8, 13) : Game.instance.Random.GetRand(13, 18));
    if (potentialRating >= (byte) 93)
      val2 += 2;
    else if (potentialRating >= (byte) 90)
      ++val2;
    int val1 = Math.Min((int) potentialRating, val2);
    return this.GetDecreasingRatingFromSinWavePrecise(potentialRating, (byte) Math.Max(val1, 60), (double) days1, (double) days2, Math.Min((int) this.CurrentDateDays, days2));
  }

  private double GetDecreasingRatingFromSinWavePrecise(
    byte startRating,
    byte lowestRating,
    double startAge,
    double lowestRatingAge,
    int currentAge)
  {
    byte num1 = (byte) ((uint) startRating - (uint) lowestRating);
    double num2 = lowestRatingAge - startAge;
    double num3 = ((double) currentAge - startAge) / num2 * (double) num1;
    return (double) startRating - num3;
  }

  private DateTime GetDeclineDate(int declineAge)
  {
    return new DateTime(this.StartDate.Year + (declineAge - (int) this.StartAge), this.StartDate.Month, Math.Min(this.StartDate.Day, 28)).AddDays((double) this.DeclineDelay);
  }
}
