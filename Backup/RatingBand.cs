// Decompiled with JetBrains decompiler
// Type: RatingBand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class RatingBand
{
  public static eRatingBand Calculate(int rating)
  {
    if (rating >= 95)
      return eRatingBand._95_99;
    if (rating >= 90)
      return eRatingBand._90_94;
    if (rating >= 85)
      return eRatingBand._85_89;
    if (rating >= 80 /*0x50*/)
      return eRatingBand._80_84;
    return rating >= 70 ? eRatingBand._70_79 : eRatingBand._60_69;
  }

  public static string RatingBandToString(eRatingBand ratingBand)
  {
    switch (ratingBand)
    {
      case eRatingBand._60_69:
        return "[60-69]";
      case eRatingBand._70_79:
        return "[70-79]";
      case eRatingBand._80_84:
        return "[80-84]";
      case eRatingBand._85_89:
        return "[85-89]";
      case eRatingBand._90_94:
        return "[90-94]";
      case eRatingBand._95_99:
        return "[95-99]";
      default:
        return "Unknown";
    }
  }

  public static string RatingToBandString(byte rating)
  {
    return RatingBand.RatingBandToString(RatingBand.Calculate((int) rating));
  }
}
