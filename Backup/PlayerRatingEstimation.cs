// Decompiled with JetBrains decompiler
// Type: PlayerRatingEstimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public abstract class PlayerRatingEstimation
{
  protected abstract int MinRange { get; }

  protected abstract int MaxRange { get; }

  protected abstract int MinAccuracy { get; }

  protected abstract int MaxAccuracy { get; }

  protected abstract Facility FacilityID { get; }

  protected float FacilityStrength
  {
    get
    {
      return (float) Facilities.GetFacilityLevel(this.FacilityID) / (float) Facilities.GetNumLevels(this.FacilityID);
    }
  }

  private int Range
  {
    get
    {
      return (int) Math.Round((double) this.MaxRange - (double) (this.MaxRange - this.MinRange) * (double) this.FacilityStrength);
    }
  }

  private int Accuracy
  {
    get
    {
      return (int) Math.Round((double) this.MaxAccuracy - (double) (this.MaxAccuracy - this.MinAccuracy) * (double) this.FacilityStrength);
    }
  }

  public static PlayerRatingEstimation Create(ClubFacility facility)
  {
    if (facility == ClubFacility.YouthAcademy)
      return (PlayerRatingEstimation) new YouthAcademyRatingEstimation();
    return (PlayerRatingEstimation) new ScoutPlayerRatingEstimation();
  }

  public PlayerRatingEstimateRange GetCurrentRatingRangePrediction(PlayerData playerData)
  {
    int ratingPrediction = this.GenerateRatingPrediction(playerData, (int) playerData.Rating);
    return new PlayerRatingEstimateRange()
    {
      LowerRange = Math.Min(99, (int) ((double) ratingPrediction - (double) this.Range / 2.0)),
      UpperRange = Math.Min(99, (int) ((double) ratingPrediction + (double) this.Range / 2.0))
    };
  }

  public PlayerRatingEstimateRange GetPotentialRangePrediction(PlayerData playerData)
  {
    int ratingPrediction = this.GenerateRatingPrediction(playerData, (int) playerData.GeneratedPotential);
    int displayRating = playerData.DisplayRating;
    PlayerRatingEstimateRange potentialRangePrediction = new PlayerRatingEstimateRange()
    {
      LowerRange = (int) ((double) ratingPrediction - (double) this.Range / 2.0),
      UpperRange = (int) ((double) ratingPrediction + (double) this.Range / 2.0)
    };
    int val2 = Math.Min(Math.Max(Math.Max(ratingPrediction, this.GetMaxPotentialForPlayer(playerData)), displayRating), 99);
    potentialRangePrediction.LowerRange = Math.Max(potentialRangePrediction.LowerRange, displayRating);
    potentialRangePrediction.LowerRange = Math.Min(potentialRangePrediction.LowerRange, val2);
    potentialRangePrediction.UpperRange = Math.Min(potentialRangePrediction.UpperRange, val2);
    if (potentialRangePrediction.UpperRange <= potentialRangePrediction.LowerRange)
      potentialRangePrediction.UpperRange = Math.Min(99, potentialRangePrediction.LowerRange + 1);
    return potentialRangePrediction;
  }

  private int GenerateRatingPrediction(PlayerData playerData, int actualValue)
  {
    return (int) playerData.MapRatingToDisplayRating((double) actualValue) + Game.instance.Random.GetRand(-this.Accuracy, this.Accuracy);
  }

  private int GetMaxPotentialForPlayer(PlayerData playerData)
  {
    return Math.Min(99, (int) playerData.MapRatingToDisplayRating((double) PlayerPotentialManager.GetMaxPotentialFromAge(playerData.Rating, (byte) playerData.Age, playerData.Position == 1)));
  }

  private void PrintRatingDebug(int prediction, PlayerRatingEstimateRange range)
  {
  }

  private void PrintPotentialDebug(
    int maxPotential,
    int prediction,
    PlayerRatingEstimateRange range,
    PlayerData playerData)
  {
  }
}
