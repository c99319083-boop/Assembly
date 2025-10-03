// Decompiled with JetBrains decompiler
// Type: RatingBandingGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class RatingBandingGroup
{
  private const short NumRatingBandings = 6;

  internal RatingBanding[] ratingBandings { get; set; } = new RatingBanding[6];

  public RatingBanding Band(eRatingBanding i) => this.ratingBandings[(int) i];

  public int NumberPlayersRequired
  {
    get
    {
      int numberPlayersRequired = 0;
      foreach (RatingBanding ratingBanding in this.ratingBandings)
        numberPlayersRequired += ratingBanding.NumberAllPosition;
      return numberPlayersRequired;
    }
  }

  public RatingBandingGroup()
  {
    this.ratingBandings[0] = new RatingBanding();
    this.ratingBandings[1] = new RatingBanding();
    this.ratingBandings[2] = new RatingBanding();
    this.ratingBandings[3] = new RatingBanding();
    this.ratingBandings[4] = new RatingBanding();
    this.ratingBandings[5] = new RatingBanding();
  }

  public void Reset()
  {
    foreach (RatingBanding ratingBanding in this.ratingBandings)
      ratingBanding.Reset();
  }

  public void addPlayer(PlayerData playerData)
  {
    this.ratingBandings[RatingBandingGroup.getPlayerRatingBandingId((int) playerData.GetRating())].addPlayer(playerData.PrimaryRole, (short) playerData.Age);
  }

  public void removePlayer(PlayerData playerData)
  {
    this.ratingBandings[RatingBandingGroup.getPlayerRatingBandingId((int) playerData.GetRating())].removePlayer(playerData.PrimaryRole, (short) playerData.Age);
  }

  public static string RatingBandToString(eRatingBanding ratingBand)
  {
    string str;
    switch (ratingBand)
    {
      case eRatingBanding._60_69:
        str = "60-69";
        break;
      case eRatingBanding._70_79:
        str = "70-79";
        break;
      case eRatingBanding._80_84:
        str = "80-84";
        break;
      case eRatingBanding._85_89:
        str = "85-89";
        break;
      case eRatingBanding._90_94:
        str = "90-94";
        break;
      case eRatingBanding._95_99:
        str = "95-99";
        break;
      default:
        str = "";
        break;
    }
    return str;
  }

  public static int getPlayerRatingBandingId(int rating)
  {
    return rating < 85 ? (rating < 70 ? (rating >= 60 ? 0 : 0) : (rating >= 80 /*0x50*/ ? 2 : 1)) : (rating >= 95 ? 5 : (rating >= 90 ? 4 : 3));
  }

  public static int MinAverageRating(PlayerData playerData)
  {
    int num;
    switch (RatingBandingGroup.getPlayerRatingBandingId((int) playerData.RatingQuick))
    {
      case 0:
        num = 0;
        break;
      case 1:
        num = 0;
        break;
      case 2:
        num = 78;
        break;
      case 3:
        num = 78;
        break;
      case 4:
        num = 89;
        break;
      case 5:
        num = 90;
        break;
      default:
        num = 0;
        break;
    }
    return num;
  }

  public RatingBandingGroup Differences(RatingBandingGroup originalBandingGroup)
  {
    RatingBandingGroup ratingBandingGroup = new RatingBandingGroup();
    int num1 = 0;
    int num2 = 0;
    int num3 = 0;
    int num4 = 0;
    for (short index = 5; index >= (short) 0; --index)
    {
      RatingBanding ratingBanding1 = originalBandingGroup.ratingBandings[(int) index];
      RatingBanding ratingBanding2 = this.ratingBandings[(int) index];
      num1 += (int) ratingBanding1.numKeepers - (int) ratingBanding2.numKeepers;
      num2 += (int) ratingBanding1.numDefenders - (int) ratingBanding2.numDefenders;
      num3 += (int) ratingBanding1.numMidfielders - (int) ratingBanding2.numMidfielders;
      num4 += (int) ratingBanding1.numForwards - (int) ratingBanding2.numForwards;
      if (num1 > 0)
      {
        ratingBandingGroup.ratingBandings[(int) index].numKeepers = (byte) num1;
        num1 = 0;
      }
      if (num2 > 0)
      {
        ratingBandingGroup.ratingBandings[(int) index].numDefenders = (byte) num2;
        num2 = 0;
      }
      if (num3 > 0)
      {
        ratingBandingGroup.ratingBandings[(int) index].numMidfielders = (byte) num3;
        num3 = 0;
      }
      if (num4 > 0)
      {
        ratingBandingGroup.ratingBandings[(int) index].numForwards = (byte) num4;
        num4 = 0;
      }
    }
    return ratingBandingGroup;
  }

  public void CopyBand(eRatingBanding i, RatingBanding read)
  {
    this.ratingBandings[(int) i].CopyBand(read);
  }
}
