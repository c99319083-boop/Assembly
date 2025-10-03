// Decompiled with JetBrains decompiler
// Type: FixtureKitHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using ColorMine.ColorSpaces;
using ColorMine.ColorSpaces.Comparisons;
using System;
using UnityEngine;

#nullable disable
public class FixtureKitHelper
{
  private bool isClubFixture;
  private static readonly short[] Bundesliga2WikiIds = new short[18]
  {
    (short) 405,
    (short) 1512,
    (short) 418,
    (short) 2968,
    (short) 386,
    (short) 482,
    (short) 398,
    (short) 481,
    (short) 402,
    (short) 404,
    (short) 406,
    (short) 1662,
    (short) 483,
    (short) 400,
    (short) 1751,
    (short) 1753,
    (short) 394,
    (short) 389
  };
  public const int PRIMARY = 0;
  public const int SECONDARY = 1;
  public const int SHORTS = 2;
  public const int SOCKS = 3;
  public const int TRIM_1 = 4;
  public const int TRIM_2 = 5;
  public const int NAME_1 = 6;
  public const int NAME_2 = 7;
  public const int NUMBER_1 = 8;
  public const int NUMBER_2 = 9;
  public const int SHORTS_NUMBER_1 = 10;
  public const int SHORTS_NUMBER_2 = 11;
  private static readonly Color navyBlue = Helpers.HexToColour("172F53");
  private static readonly Color brightGreen = Helpers.HexToColour("8FF41F");
  private static readonly Color darkGreen = Helpers.HexToColour("25514E");
  private static readonly Color darkBlue = Helpers.HexToColour("001E50");
  private static readonly Color gold = Helpers.HexToColour("E3BF94");
  private static readonly Color darkRed = Helpers.HexToColour("6F1425");
  private static readonly Color purple = Helpers.HexToColour("3C0D5E");
  private static readonly Color maroon = Helpers.HexToColour("840427");
  private static readonly Color bochumBlue = Helpers.HexToColour("172F53");
  private static readonly Color augsburgGreen = Helpers.HexToColour("3f7053");
  private static readonly Color gladbachGrey = Helpers.HexToColour("7F8676");
  private static readonly Color pauliBrown = Helpers.HexToColour("45312d");
  private static readonly Color werderCyan = Helpers.HexToColour("0BB0A0");
  private static readonly Color kielBlue = Helpers.HexToColour("494B7B");
  private static readonly Color kielLightBlue = Helpers.HexToColour("8EB3DD");
  private static readonly Color schalkeBlue = Helpers.HexToColour("88C5D8");
  private static readonly Color turquoise = Helpers.HexToColour("1DC1DD");
  private static readonly Color mainzGrey = Helpers.HexToColour("D8D2D6");
  public Color homeColour1;
  public Color homeColour2;
  public LicencedKitData.KitData homeKitData;
  public Color homeKeeperColour;
  public LicencedKitData.KitData homeKeeperKitData;
  public Color awayColour1;
  public Color awayColour2;
  public LicencedKitData.KitData awayKitData;
  public Color awayKeeperColour;
  public LicencedKitData.KitData awayKeeperKitData;
  public short homePremiumKitId;
  public short awayPremiumKitId;
  public ClubKitStyle homeKitStyle;
  public ClubKitStyle awayKitStyle;
  public bool isAwayUsingHomeKit;
  private Color refShirtColour;
  private Color refTrim;

  public FixtureKitHelper(Fixture fixture)
  {
    this.isClubFixture = fixture.IsClubMode;
    FixtureKitHelper.KitData homeTeamKit = new FixtureKitHelper.KitData();
    FixtureKitHelper.KitData awayFirstKit = new FixtureKitHelper.KitData();
    FixtureKitHelper.KitData awaySecondKit = new FixtureKitHelper.KitData();
    short homeWikiID = -1;
    short awayWikiID = -1;
    if (fixture.IsClubMode)
    {
      Club club1 = Game.instance.g_ClubData[(int) fixture.HomeTeamID];
      Club club2 = Game.instance.g_ClubData[(int) fixture.AwayTeamID];
      homeWikiID = club1.WikiId;
      awayWikiID = club2.WikiId;
      homeTeamKit.SetClubKit(club1, true);
      awayFirstKit.SetClubKit(club2, true);
      awaySecondKit.SetClubKit(club2, false);
      LicencedKitData.KitData licencedKitForClub1 = this.GetLicencedKitForClub(club1.WikiId, LicencedKitData.KitType.HOME);
      if (licencedKitForClub1 != null)
        homeTeamKit.SetLicencedKit(licencedKitForClub1);
      LicencedKitData.KitData licencedKitForClub2 = this.GetLicencedKitForClub(club2.WikiId, LicencedKitData.KitType.HOME);
      if (licencedKitForClub2 != null)
        awayFirstKit.SetLicencedKit(licencedKitForClub2);
      LicencedKitData.KitData licencedKitForClub3 = this.GetLicencedKitForClub(club2.WikiId, LicencedKitData.KitType.AWAY);
      if (licencedKitForClub3 != null)
        awaySecondKit.SetLicencedKit(licencedKitForClub3);
      if (CreateClub.IsClubCreatedClub(Game.CurrentUserClub.ClubID))
      {
        short premiumKitIndex1 = KitLoader.GetPremiumKitIndex(Game.CurrentUserClub.CacData.HomeKit.CustomKitID);
        if (KitLoader.IsPremiumKit((int) premiumKitIndex1))
        {
          LicencedKitData.KitData licencedKitForClub4 = this.GetLicencedKitForClub(premiumKitIndex1, LicencedKitData.KitType.HOME);
          if (licencedKitForClub4 != null && (int) fixture.HomeTeamID == (int) Game.CurrentUserClub.ClubID)
            homeTeamKit.SetPremiumKit(licencedKitForClub4, (int) premiumKitIndex1);
          if (licencedKitForClub4 != null && (int) fixture.AwayTeamID == (int) Game.CurrentUserClub.ClubID)
            awayFirstKit.SetPremiumKit(licencedKitForClub4, (int) premiumKitIndex1);
        }
        short premiumKitIndex2 = KitLoader.GetPremiumKitIndex(Game.CurrentUserClub.CacData.AwayKit.CustomKitID);
        if (KitLoader.IsPremiumKit((int) premiumKitIndex2))
        {
          LicencedKitData.KitData licencedKitForClub5 = this.GetLicencedKitForClub(premiumKitIndex2, LicencedKitData.KitType.HOME);
          if (licencedKitForClub5 != null && (int) fixture.AwayTeamID == (int) Game.CurrentUserClub.ClubID)
            awaySecondKit.SetPremiumKit(licencedKitForClub5, (int) premiumKitIndex2);
        }
      }
    }
    else
    {
      InternationalTeam team1 = Game.instance.g_InternationalTeam[fixture.InternationalHomeTeamID];
      InternationalTeam team2 = Game.instance.g_InternationalTeam[fixture.InternationalAwayTeamID];
      homeTeamKit.SetInternationalKit(team1, true);
      awayFirstKit.SetInternationalKit(team2, true);
      awaySecondKit.SetInternationalKit(team2, false);
    }
    this.SetFixtureKits(homeTeamKit, awayFirstKit, awaySecondKit, fixture, homeWikiID, awayWikiID);
  }

  private void SetFixtureKits(
    FixtureKitHelper.KitData homeTeamKit,
    FixtureKitHelper.KitData awayFirstKit,
    FixtureKitHelper.KitData awaySecondKit,
    Fixture fixture,
    short homeWikiID,
    short awayWikiID)
  {
    this.homeColour1 = Helpers.HexToColour(homeTeamKit.colour1);
    this.homeColour2 = Helpers.HexToColour(homeTeamKit.colour2);
    this.homeKitStyle = homeTeamKit.style;
    this.homeKitData = homeTeamKit.customKitData;
    this.homePremiumKitId = (short) homeTeamKit.premiumKitId;
    float num1 = FixtureKitHelper.HexColorDelta(homeTeamKit.colour1, awayFirstKit.colour1);
    float num2 = FixtureKitHelper.HexColorDelta(homeTeamKit.colour1, awaySecondKit.colour1);
    if ((double) num1 == (double) num2)
    {
      awayFirstKit.colour1 = "000000";
      awayFirstKit.colour2 = "000000";
      awaySecondKit.colour1 = "FFFFFF";
      awaySecondKit.colour2 = "FFFFFF";
      if ((double) FixtureKitHelper.HexColorDelta(homeTeamKit.colour1, awayFirstKit.colour1) > (double) FixtureKitHelper.HexColorDelta(homeTeamKit.colour1, awaySecondKit.colour1))
      {
        this.awayColour1 = Helpers.HexToColour(awayFirstKit.colour1);
        this.awayColour2 = Helpers.HexToColour(awayFirstKit.colour2);
        this.awayKitStyle = awayFirstKit.style;
        this.awayKitData = awayFirstKit.customKitData;
        this.awayPremiumKitId = (short) awayFirstKit.premiumKitId;
      }
      else
      {
        this.awayColour1 = Helpers.HexToColour(awaySecondKit.colour1);
        this.awayColour2 = Helpers.HexToColour(awaySecondKit.colour2);
        this.awayKitStyle = awaySecondKit.style;
        this.awayKitData = awaySecondKit.customKitData;
        this.awayPremiumKitId = (short) awaySecondKit.premiumKitId;
        this.isAwayUsingHomeKit = true;
      }
    }
    else if ((double) num1 + 30.0 > (double) num2)
    {
      this.awayColour1 = Helpers.HexToColour(awayFirstKit.colour1);
      this.awayColour2 = Helpers.HexToColour(awayFirstKit.colour2);
      this.awayKitStyle = awayFirstKit.style;
      this.awayKitData = awayFirstKit.customKitData;
      this.awayPremiumKitId = (short) awayFirstKit.premiumKitId;
      this.isAwayUsingHomeKit = true;
    }
    else
    {
      this.awayColour1 = Helpers.HexToColour(awaySecondKit.colour1);
      this.awayColour2 = Helpers.HexToColour(awaySecondKit.colour2);
      this.awayKitStyle = awaySecondKit.style;
      this.awayKitData = awaySecondKit.customKitData;
      this.awayPremiumKitId = (short) awaySecondKit.premiumKitId;
    }
    this.SetBestHomeKeeperColor(new Color[2]
    {
      this.homeColour1,
      this.awayColour1
    }, homeWikiID);
    this.SetAwayKeeperColor(this.homeColour1, this.awayColour1, this.homeKeeperColour, awayWikiID);
    this.SetBestHomeKeeperColor(new Color[3]
    {
      this.homeColour1,
      this.awayColour1,
      this.awayKeeperColour
    }, homeWikiID);
  }

  private LicencedKitData.KitData GetLicencedKitForClub(short wikiID, LicencedKitData.KitType type)
  {
    if (type == LicencedKitData.KitType.GOALKEEPER || type == LicencedKitData.KitType.GOALKEEPER_2)
      return (LicencedKitData.KitData) null;
    if (wikiID > (short) -1 && RemoteConfig.GetValue(RemoteKeys.DisableBundesliga2Kits, true) && Array.IndexOf<short>(FixtureKitHelper.Bundesliga2WikiIds, wikiID) > -1)
      return (LicencedKitData.KitData) null;
    KitImporterKit kitMatForMatch = KitImporterBackEnd.GetKitMatForMatch(wikiID, type == LicencedKitData.KitType.HOME, type == LicencedKitData.KitType.GOALKEEPER_2 || type == LicencedKitData.KitType.GOALKEEPER);
    try
    {
      if (kitMatForMatch != null)
        return kitMatForMatch.ConvertToKitData();
    }
    catch (Exception ex)
    {
      UnityEngine.Debug.LogError((object) ex.Message);
    }
    return (LicencedKitData.KitData) null;
  }

  public static float HexColorDelta(string hex1, string hex2)
  {
    int int32_1 = Convert.ToInt32(hex1.Substring(0, 2), 16 /*0x10*/);
    int int32_2 = Convert.ToInt32(hex1.Substring(2, 2), 16 /*0x10*/);
    int int32_3 = Convert.ToInt32(hex1.Substring(4, 2), 16 /*0x10*/);
    int int32_4 = Convert.ToInt32(hex2.Substring(0, 2), 16 /*0x10*/);
    int int32_5 = Convert.ToInt32(hex2.Substring(2, 2), 16 /*0x10*/);
    int int32_6 = Convert.ToInt32(hex2.Substring(4, 2), 16 /*0x10*/);
    return (float) new Rgb()
    {
      R = ((double) int32_1),
      G = ((double) int32_2),
      B = ((double) int32_3)
    }.Compare((IColorSpace) new Rgb()
    {
      R = (double) int32_4,
      G = (double) int32_5,
      B = (double) int32_6
    }, (IColorSpaceComparison) new Cie1976Comparison());
  }

  public static float ColorDelta(Color c0, Color c1)
  {
    return FixtureKitHelper.HexColorDelta(FixtureKitHelper.ColorToHex(c0), FixtureKitHelper.ColorToHex(c1));
  }

  public static string ColorToHex(Color color)
  {
    int num = Mathf.FloorToInt(color.r * (float) byte.MaxValue);
    string str1 = num.ToString("X2");
    num = Mathf.FloorToInt(color.g * (float) byte.MaxValue);
    string str2 = num.ToString("X2");
    num = Mathf.FloorToInt(color.b * (float) byte.MaxValue);
    string str3 = num.ToString("X2");
    return str1 + str2 + str3;
  }

  public static Color FindHighestContrastColor(Color[] decidedColours, params Color[] colors)
  {
    float[] numArray1 = new float[colors.Length];
    float[] numArray2 = new float[decidedColours.Length];
    for (int index1 = 0; index1 < numArray1.Length; ++index1)
    {
      for (int index2 = 0; index2 < numArray2.Length; ++index2)
        numArray2[index2] = FixtureKitHelper.ColorDelta(decidedColours[index2], colors[index1]);
      numArray1[index1] = Mathf.Min(numArray2);
    }
    float num = 0.0f;
    int index3 = 0;
    for (int index4 = 0; index4 < numArray1.Length; ++index4)
    {
      if ((double) numArray1[index4] > (double) num)
      {
        num = numArray1[index4];
        index3 = index4;
      }
    }
    return colors[index3];
  }

  public void SetBestHomeKeeperColor(Color[] decidedColours, short wikiID = -1)
  {
    LicencedKitData.KitData kitData1 = (LicencedKitData.KitData) null;
    LicencedKitData.KitData kitData2 = (LicencedKitData.KitData) null;
    if (this.isClubFixture)
    {
      kitData1 = this.GetLicencedKitForClub(wikiID, LicencedKitData.KitType.GOALKEEPER);
      kitData2 = this.GetLicencedKitForClub(wikiID, LicencedKitData.KitType.GOALKEEPER_2);
    }
    if (kitData1 != null)
    {
      if (kitData2 != null)
      {
        if (FixtureKitHelper.FindHighestContrastColor(decidedColours, kitData1.shirtPrimaryColour, kitData2.shirtPrimaryColour) == kitData1.shirtPrimaryColour)
        {
          this.homeKeeperKitData = kitData1;
          this.homeKeeperColour = kitData1.shirtPrimaryColour;
        }
        else
        {
          this.homeKeeperKitData = kitData2;
          this.homeKeeperColour = kitData2.shirtPrimaryColour;
        }
      }
      else
      {
        this.homeKeeperKitData = kitData1;
        this.homeKeeperColour = kitData1.shirtPrimaryColour;
      }
    }
    else
    {
      Color color1 = new Color(0.725f, 1f, 0.0f);
      Color color2 = new Color(0.0f, 0.725f, 1f);
      Color color3 = new Color(1f, 0.0f, 0.725f);
      this.homeKeeperColour = FixtureKitHelper.FindHighestContrastColor(decidedColours, color1, color2, color3);
    }
  }

  public void SetAwayKeeperColor(
    Color homeColour1,
    Color awayColour1,
    Color homeKeeperColour,
    short wikiId = -1)
  {
    LicencedKitData.KitData kitData1 = (LicencedKitData.KitData) null;
    LicencedKitData.KitData kitData2 = (LicencedKitData.KitData) null;
    if (this.isClubFixture)
    {
      kitData1 = this.GetLicencedKitForClub(wikiId, LicencedKitData.KitType.GOALKEEPER);
      kitData2 = this.GetLicencedKitForClub(wikiId, LicencedKitData.KitType.GOALKEEPER_2);
    }
    if (kitData1 != null)
    {
      if (kitData2 != null)
      {
        if (FixtureKitHelper.FindHighestContrastColor(new Color[3]
        {
          homeColour1,
          awayColour1,
          homeKeeperColour
        }, kitData1.shirtPrimaryColour, kitData2.shirtPrimaryColour) == kitData1.shirtPrimaryColour)
        {
          this.awayKeeperKitData = kitData1;
          this.awayKeeperColour = kitData1.shirtPrimaryColour;
        }
        else
        {
          this.awayKeeperKitData = kitData2;
          this.awayKeeperColour = kitData2.shirtPrimaryColour;
        }
      }
      else
      {
        this.awayKeeperKitData = kitData1;
        this.awayKeeperColour = kitData1.shirtPrimaryColour;
      }
    }
    else
    {
      Color color1 = new Color(0.0f, 1f, 0.776f);
      Color color2 = new Color(1f, 0.776f, 0.0f);
      Color color3 = new Color(0.776f, 0.0f, 1f);
      this.awayKeeperColour = FixtureKitHelper.FindHighestContrastColor(new Color[3]
      {
        homeColour1,
        awayColour1,
        homeKeeperColour
      }, color1, color2, color3);
    }
  }

  public static Color GetHomeKeeperColor(Color homeColour1, Color awayColour1)
  {
    Color color1 = new Color(0.725f, 1f, 0.0f);
    Color color2 = new Color(0.0f, 0.725f, 1f);
    Color color3 = new Color(1f, 0.0f, 0.725f);
    return FixtureKitHelper.FindHighestContrastColor(new Color[2]
    {
      homeColour1,
      awayColour1
    }, color1, color2, color3);
  }

  public static Color GetBlackOrWhite(Color kitColor1)
  {
    return (double) kitColor1.grayscale <= 0.85000002384185791 ? Color.white : Color.black;
  }

  public Color[] GetColourUsingPlayerType(CharacterData.Type type, short clubID)
  {
    Color[] colourUsingPlayerType = new Color[12];
    short clubDataID = -1;
    if (this.isClubFixture && clubID != (short) -1)
      clubDataID = Game.clubData(clubID).WikiId;
    switch (type)
    {
      case CharacterData.Type.HOME_GOALKEEPER:
        Color blackOrWhite1 = FixtureKitHelper.GetBlackOrWhite(this.homeKeeperColour);
        colourUsingPlayerType[0] = this.homeKeeperColour;
        colourUsingPlayerType[1] = this.homeKeeperColour;
        colourUsingPlayerType[2] = this.homeKeeperColour;
        colourUsingPlayerType[3] = this.homeKeeperColour;
        colourUsingPlayerType[4] = blackOrWhite1;
        colourUsingPlayerType[5] = blackOrWhite1;
        colourUsingPlayerType[6] = blackOrWhite1;
        colourUsingPlayerType[7] = blackOrWhite1;
        colourUsingPlayerType[8] = blackOrWhite1;
        colourUsingPlayerType[9] = blackOrWhite1;
        colourUsingPlayerType[10] = blackOrWhite1;
        colourUsingPlayerType[11] = blackOrWhite1;
        break;
      case CharacterData.Type.AWAY_GOALKEEPER:
        Color blackOrWhite2 = FixtureKitHelper.GetBlackOrWhite(this.awayKeeperColour);
        colourUsingPlayerType[0] = this.awayKeeperColour;
        colourUsingPlayerType[1] = this.awayKeeperColour;
        colourUsingPlayerType[2] = this.awayKeeperColour;
        colourUsingPlayerType[3] = this.awayKeeperColour;
        colourUsingPlayerType[4] = blackOrWhite2;
        colourUsingPlayerType[5] = blackOrWhite2;
        colourUsingPlayerType[6] = blackOrWhite2;
        colourUsingPlayerType[7] = blackOrWhite2;
        colourUsingPlayerType[8] = blackOrWhite2;
        colourUsingPlayerType[9] = blackOrWhite2;
        colourUsingPlayerType[10] = blackOrWhite2;
        colourUsingPlayerType[11] = blackOrWhite2;
        break;
      case CharacterData.Type.HOME_PLAYER:
        colourUsingPlayerType[0] = FixtureKitHelper.GetHomePrimaryColour(this.homeColour1, clubDataID);
        colourUsingPlayerType[1] = FixtureKitHelper.GetHomeSecondaryColour(this.homeColour2, clubDataID);
        colourUsingPlayerType[2] = this.GetHomeShortsColour(colourUsingPlayerType[1], clubDataID);
        colourUsingPlayerType[3] = this.GetHomeSockColour(colourUsingPlayerType[0], clubDataID);
        colourUsingPlayerType[4] = FixtureKitHelper.GetHomeTrimPrimaryColour(FixtureKitHelper.GetBlackOrWhite(colourUsingPlayerType[0]), clubDataID);
        colourUsingPlayerType[5] = FixtureKitHelper.GetHomeTrimSecondaryColour(FixtureKitHelper.GetBlackOrWhite(colourUsingPlayerType[1]), clubDataID);
        colourUsingPlayerType[6] = FixtureKitHelper.GetHomeNamePrimaryColour(colourUsingPlayerType[4], clubDataID);
        colourUsingPlayerType[7] = FixtureKitHelper.GetHomeNameSecondaryColour(colourUsingPlayerType[5], clubDataID);
        colourUsingPlayerType[8] = FixtureKitHelper.GetHomeNumberPrimaryColour(colourUsingPlayerType[4], clubDataID);
        colourUsingPlayerType[9] = FixtureKitHelper.GetHomeNumberSecondaryColour(colourUsingPlayerType[5], clubDataID);
        colourUsingPlayerType[10] = FixtureKitHelper.GetHomeShortsNumberPrimaryColour(colourUsingPlayerType[4], clubDataID);
        colourUsingPlayerType[11] = FixtureKitHelper.GetHomeShortsNumberSecondaryColour(colourUsingPlayerType[5], clubDataID);
        break;
      case CharacterData.Type.AWAY_PLAYER:
        colourUsingPlayerType[0] = this.awayColour1;
        colourUsingPlayerType[1] = this.awayColour2;
        colourUsingPlayerType[2] = this.GetAwayShortsColour(colourUsingPlayerType[1], clubDataID, this.isAwayUsingHomeKit);
        colourUsingPlayerType[3] = this.GetAwaySockColour(colourUsingPlayerType[0], clubDataID, this.isAwayUsingHomeKit);
        colourUsingPlayerType[4] = FixtureKitHelper.GetBlackOrWhite(colourUsingPlayerType[0]);
        colourUsingPlayerType[5] = FixtureKitHelper.GetBlackOrWhite(colourUsingPlayerType[1]);
        colourUsingPlayerType[6] = colourUsingPlayerType[4];
        colourUsingPlayerType[7] = colourUsingPlayerType[5];
        colourUsingPlayerType[8] = colourUsingPlayerType[4];
        colourUsingPlayerType[9] = colourUsingPlayerType[5];
        colourUsingPlayerType[10] = colourUsingPlayerType[4];
        colourUsingPlayerType[11] = colourUsingPlayerType[5];
        break;
      case CharacterData.Type.REFEREE:
        this.refShirtColour = FixtureKitHelper.FindHighestContrastColor(new Color[2]
        {
          this.homeColour1,
          this.awayColour1
        }, new Color(0.0f, 0.0f, 0.0f), new Color(0.0f, 1f, 0.95f), new Color(1f, 0.0f, 0.68f), new Color(1f, 1f, 0.0f));
        this.refTrim = FixtureKitHelper.GetBlackOrWhite(this.refShirtColour);
        colourUsingPlayerType[0] = this.refShirtColour;
        colourUsingPlayerType[1] = Color.black;
        colourUsingPlayerType[2] = Color.black;
        colourUsingPlayerType[3] = Color.black;
        colourUsingPlayerType[4] = this.refTrim;
        colourUsingPlayerType[5] = this.refTrim;
        colourUsingPlayerType[6] = this.refTrim;
        colourUsingPlayerType[7] = this.refTrim;
        colourUsingPlayerType[8] = this.refTrim;
        colourUsingPlayerType[9] = this.refTrim;
        colourUsingPlayerType[10] = this.refTrim;
        colourUsingPlayerType[11] = this.refTrim;
        break;
      case CharacterData.Type.PHYSIO:
        colourUsingPlayerType[0] = Color.black;
        colourUsingPlayerType[1] = Color.black;
        colourUsingPlayerType[2] = Color.black;
        colourUsingPlayerType[3] = Color.black;
        colourUsingPlayerType[4] = Color.white;
        colourUsingPlayerType[5] = Color.white;
        colourUsingPlayerType[6] = Color.white;
        colourUsingPlayerType[7] = Color.white;
        colourUsingPlayerType[8] = Color.white;
        colourUsingPlayerType[9] = Color.white;
        colourUsingPlayerType[10] = Color.white;
        colourUsingPlayerType[11] = Color.white;
        break;
      case CharacterData.Type.MEDIC:
        Color kitColor1 = new Color(0.6f, 0.6f, 0.1f);
        Color blackOrWhite3 = FixtureKitHelper.GetBlackOrWhite(kitColor1);
        colourUsingPlayerType[0] = kitColor1;
        colourUsingPlayerType[1] = kitColor1;
        colourUsingPlayerType[2] = kitColor1;
        colourUsingPlayerType[3] = kitColor1;
        colourUsingPlayerType[4] = blackOrWhite3;
        colourUsingPlayerType[5] = blackOrWhite3;
        colourUsingPlayerType[6] = blackOrWhite3;
        colourUsingPlayerType[7] = blackOrWhite3;
        colourUsingPlayerType[8] = blackOrWhite3;
        colourUsingPlayerType[9] = blackOrWhite3;
        colourUsingPlayerType[10] = blackOrWhite3;
        colourUsingPlayerType[11] = blackOrWhite3;
        break;
      case CharacterData.Type.LINESMAN:
        colourUsingPlayerType[0] = this.refShirtColour;
        colourUsingPlayerType[1] = Color.black;
        colourUsingPlayerType[2] = Color.black;
        colourUsingPlayerType[3] = Color.black;
        colourUsingPlayerType[4] = this.refTrim;
        colourUsingPlayerType[5] = this.refTrim;
        colourUsingPlayerType[6] = this.refTrim;
        colourUsingPlayerType[7] = this.refTrim;
        colourUsingPlayerType[8] = this.refTrim;
        colourUsingPlayerType[9] = this.refTrim;
        colourUsingPlayerType[10] = this.refTrim;
        colourUsingPlayerType[11] = this.refTrim;
        break;
      default:
        colourUsingPlayerType[0] = Color.white;
        colourUsingPlayerType[1] = Color.white;
        colourUsingPlayerType[2] = Color.white;
        colourUsingPlayerType[3] = Color.white;
        colourUsingPlayerType[4] = Color.black;
        colourUsingPlayerType[5] = Color.black;
        colourUsingPlayerType[6] = Color.black;
        colourUsingPlayerType[7] = Color.black;
        colourUsingPlayerType[8] = Color.black;
        colourUsingPlayerType[9] = Color.black;
        colourUsingPlayerType[10] = Color.black;
        colourUsingPlayerType[11] = Color.black;
        break;
    }
    return colourUsingPlayerType;
  }

  public Texture2D GetKitPatternTexture(CharacterData.Type type, short clubID)
  {
    ClubKitStyle kitPattern = ClubKitStyle.Block;
    short clubDataID = -1;
    if (this.isClubFixture && clubID != (short) -1)
    {
      Club club = Game.clubData(clubID);
      if (club != null)
        clubDataID = club.WikiId;
    }
    switch (type)
    {
      case CharacterData.Type.HOME_PLAYER:
        kitPattern = FixtureKitHelper.GetHomeKitPattern(this.homeKitStyle, clubDataID);
        break;
      case CharacterData.Type.AWAY_PLAYER:
        kitPattern = !this.isAwayUsingHomeKit ? ClubKitStyle.Block : FixtureKitHelper.GetHomeKitPattern(this.awayKitStyle, clubDataID);
        break;
    }
    return this.GetKitPatternTexture(kitPattern);
  }

  public Texture2D GetKitPatternTexture(ClubKitStyle kitPattern)
  {
    switch (kitPattern)
    {
      case ClubKitStyle.Block:
        return (Texture2D) null;
      case ClubKitStyle.Stripes:
        return Resources.Load<Texture2D>("SM_Player_Kit_Stripes");
      case ClubKitStyle.Sleeves:
        return Resources.Load<Texture2D>("SM_Player_Kit_Sleeves");
      case ClubKitStyle.HalfHalf:
        return Resources.Load<Texture2D>("SM_Player_Kit_Half_And_Half");
      case ClubKitStyle.Hoops:
        return Resources.Load<Texture2D>("SM_Player_Kit_Hoops");
      default:
        return (Texture2D) null;
    }
  }

  public static Color GetHomePrimaryColour(Color originalColour, short clubDataID)
  {
    Color homePrimaryColour;
    switch (clubDataID)
    {
      case 385:
        homePrimaryColour = Color.white;
        break;
      case 386:
        homePrimaryColour = FixtureKitHelper.darkRed;
        break;
      case 389:
        homePrimaryColour = Color.blue;
        break;
      case 390:
        homePrimaryColour = Color.red;
        break;
      case 391:
        homePrimaryColour = Color.red;
        break;
      case 392:
        homePrimaryColour = Color.yellow;
        break;
      case 393:
        homePrimaryColour = Color.white;
        break;
      case 395:
        homePrimaryColour = Color.black;
        break;
      case 398:
        homePrimaryColour = Color.blue;
        break;
      case 399:
        homePrimaryColour = Color.red;
        break;
      case 400:
        homePrimaryColour = Color.white;
        break;
      case 401:
        homePrimaryColour = Color.white;
        break;
      case 402:
        homePrimaryColour = Color.red;
        break;
      case 403:
        homePrimaryColour = Color.blue;
        break;
      case 404:
        homePrimaryColour = Color.white;
        break;
      case 406:
        homePrimaryColour = Color.blue;
        break;
      case 411:
        homePrimaryColour = Color.red;
        break;
      case 414:
        homePrimaryColour = FixtureKitHelper.werderCyan;
        break;
      case 417:
        homePrimaryColour = Color.white;
        break;
      case 418:
        homePrimaryColour = FixtureKitHelper.bochumBlue;
        break;
      case 419:
        homePrimaryColour = FixtureKitHelper.brightGreen;
        break;
      case 481:
        homePrimaryColour = Color.red;
        break;
      case 483:
        homePrimaryColour = Color.blue;
        break;
      case 750:
        homePrimaryColour = Color.red;
        break;
      case 792:
        homePrimaryColour = Color.red;
        break;
      case 793:
        homePrimaryColour = Color.blue;
        break;
      case 1109:
        homePrimaryColour = FixtureKitHelper.pauliBrown;
        break;
      case 1435:
        homePrimaryColour = Color.white;
        break;
      case 1437:
        homePrimaryColour = Color.white;
        break;
      case 1512:
        homePrimaryColour = FixtureKitHelper.kielBlue;
        break;
      case 1513:
        homePrimaryColour = Color.red;
        break;
      case 1657:
        homePrimaryColour = Color.white;
        break;
      case 1751:
        homePrimaryColour = Color.blue;
        break;
      default:
        homePrimaryColour = originalColour;
        break;
    }
    return homePrimaryColour;
  }

  public static Color GetHomeSecondaryColour(Color originalColour, short clubDataID)
  {
    Color homeSecondaryColour;
    switch (clubDataID)
    {
      case 389:
        homeSecondaryColour = Color.white;
        break;
      case 390:
        homeSecondaryColour = Color.black;
        break;
      case 404:
        homeSecondaryColour = Color.blue;
        break;
      case 750:
        homeSecondaryColour = FixtureKitHelper.augsburgGreen;
        break;
      case 1437:
        homeSecondaryColour = Color.red;
        break;
      default:
        homeSecondaryColour = originalColour;
        break;
    }
    return homeSecondaryColour;
  }

  public static ClubKitStyle GetHomeKitPattern(ClubKitStyle originalStyle, short clubDataID)
  {
    ClubKitStyle homeKitPattern;
    switch (clubDataID)
    {
      case 385:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 386:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 389:
        homeKitPattern = ClubKitStyle.Stripes;
        break;
      case 390:
        homeKitPattern = ClubKitStyle.Stripes;
        break;
      case 391:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 392:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 393:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 395:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 398:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 399:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 400:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 401:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 402:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 403:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 404:
        homeKitPattern = ClubKitStyle.Stripes;
        break;
      case 406:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 411:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 414:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 417:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 418:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 419:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 481:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 483:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 750:
        homeKitPattern = ClubKitStyle.Stripes;
        break;
      case 792:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 793:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 1109:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 1435:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 1437:
        homeKitPattern = ClubKitStyle.Sleeves;
        break;
      case 1512:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 1513:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 1657:
        homeKitPattern = ClubKitStyle.Block;
        break;
      case 1751:
        homeKitPattern = ClubKitStyle.Block;
        break;
      default:
        homeKitPattern = originalStyle;
        break;
    }
    return homeKitPattern;
  }

  public static Color GetHomeTrimPrimaryColour(Color originalColour, short clubDataID)
  {
    Color trimPrimaryColour;
    switch (clubDataID)
    {
      case 385:
        trimPrimaryColour = Color.red;
        break;
      case 390:
        trimPrimaryColour = Color.black;
        break;
      case 391:
        trimPrimaryColour = Color.white;
        break;
      case 392:
        trimPrimaryColour = Color.black;
        break;
      case 395:
        trimPrimaryColour = Color.red;
        break;
      case 399:
        trimPrimaryColour = Color.white;
        break;
      case 400:
        trimPrimaryColour = Color.green;
        break;
      case 401:
        trimPrimaryColour = Color.black;
        break;
      case 402:
        trimPrimaryColour = Color.white;
        break;
      case 404:
        trimPrimaryColour = Color.blue;
        break;
      case 411:
        trimPrimaryColour = Color.white;
        break;
      case 414:
        trimPrimaryColour = Color.white;
        break;
      case 417:
        trimPrimaryColour = Color.red;
        break;
      case 481:
        trimPrimaryColour = Color.white;
        break;
      case 483:
        trimPrimaryColour = Color.black;
        break;
      case 792:
        trimPrimaryColour = Color.white;
        break;
      case 793:
        trimPrimaryColour = Color.blue;
        break;
      case 1109:
        trimPrimaryColour = FixtureKitHelper.pauliBrown;
        break;
      case 1435:
        trimPrimaryColour = Color.black;
        break;
      case 1437:
        trimPrimaryColour = Color.red;
        break;
      case 1512:
        trimPrimaryColour = FixtureKitHelper.kielLightBlue;
        break;
      case 1513:
        trimPrimaryColour = Color.blue;
        break;
      case 1657:
        trimPrimaryColour = Color.red;
        break;
      case 1751:
        trimPrimaryColour = Color.white;
        break;
      default:
        trimPrimaryColour = originalColour;
        break;
    }
    return trimPrimaryColour;
  }

  public static Color GetHomeTrimSecondaryColour(Color originalColour, short clubDataID)
  {
    return FixtureKitHelper.GetHomeTrimPrimaryColour(originalColour, clubDataID);
  }

  public static Color GetHomeNamePrimaryColour(Color originalColour, short clubDataID)
  {
    Color namePrimaryColour;
    switch (clubDataID)
    {
      case 385:
        namePrimaryColour = Color.red;
        break;
      case 386:
        namePrimaryColour = Color.white;
        break;
      case 389:
        namePrimaryColour = Color.white;
        break;
      case 390:
        namePrimaryColour = Color.white;
        break;
      case 391:
        namePrimaryColour = Color.white;
        break;
      case 392:
        namePrimaryColour = Color.black;
        break;
      case 393:
        namePrimaryColour = Color.black;
        break;
      case 395:
        namePrimaryColour = Color.white;
        break;
      case 398:
        namePrimaryColour = Color.white;
        break;
      case 399:
        namePrimaryColour = Color.white;
        break;
      case 400:
        namePrimaryColour = Color.green;
        break;
      case 401:
        namePrimaryColour = Color.black;
        break;
      case 402:
        namePrimaryColour = Color.white;
        break;
      case 403:
        namePrimaryColour = Color.white;
        break;
      case 404:
        namePrimaryColour = Color.blue;
        break;
      case 406:
        namePrimaryColour = Color.white;
        break;
      case 411:
        namePrimaryColour = Color.white;
        break;
      case 414:
        namePrimaryColour = Color.white;
        break;
      case 417:
        namePrimaryColour = Color.black;
        break;
      case 418:
        namePrimaryColour = Color.white;
        break;
      case 419:
        namePrimaryColour = FixtureKitHelper.darkBlue;
        break;
      case 481:
        namePrimaryColour = Color.white;
        break;
      case 483:
        namePrimaryColour = Color.white;
        break;
      case 750:
        namePrimaryColour = Color.white;
        break;
      case 792:
        namePrimaryColour = Color.white;
        break;
      case 793:
        namePrimaryColour = Color.white;
        break;
      case 1109:
        namePrimaryColour = Color.white;
        break;
      case 1435:
        namePrimaryColour = Color.black;
        break;
      case 1437:
        namePrimaryColour = Color.red;
        break;
      case 1512:
        namePrimaryColour = Color.white;
        break;
      case 1513:
        namePrimaryColour = Color.white;
        break;
      case 1657:
        namePrimaryColour = Color.red;
        break;
      case 1751:
        namePrimaryColour = Color.white;
        break;
      default:
        namePrimaryColour = originalColour;
        break;
    }
    return namePrimaryColour;
  }

  public static Color GetHomeNameSecondaryColour(Color originalColour, short clubDataID)
  {
    return FixtureKitHelper.GetHomeNamePrimaryColour(originalColour, clubDataID);
  }

  public static Color GetHomeNumberPrimaryColour(Color originalColour, short clubDataID)
  {
    Color numberPrimaryColour;
    switch (clubDataID)
    {
      case 385:
        numberPrimaryColour = Color.red;
        break;
      case 386:
        numberPrimaryColour = Color.white;
        break;
      case 389:
        numberPrimaryColour = Color.white;
        break;
      case 390:
        numberPrimaryColour = Color.white;
        break;
      case 391:
        numberPrimaryColour = Color.white;
        break;
      case 392:
        numberPrimaryColour = Color.black;
        break;
      case 393:
        numberPrimaryColour = Color.black;
        break;
      case 395:
        numberPrimaryColour = Color.white;
        break;
      case 398:
        numberPrimaryColour = Color.white;
        break;
      case 399:
        numberPrimaryColour = Color.white;
        break;
      case 400:
        numberPrimaryColour = Color.green;
        break;
      case 401:
        numberPrimaryColour = Color.black;
        break;
      case 402:
        numberPrimaryColour = Color.white;
        break;
      case 403:
        numberPrimaryColour = Color.white;
        break;
      case 404:
        numberPrimaryColour = Color.blue;
        break;
      case 406:
        numberPrimaryColour = Color.white;
        break;
      case 411:
        numberPrimaryColour = Color.white;
        break;
      case 414:
        numberPrimaryColour = Color.white;
        break;
      case 417:
        numberPrimaryColour = Color.black;
        break;
      case 418:
        numberPrimaryColour = Color.white;
        break;
      case 419:
        numberPrimaryColour = FixtureKitHelper.darkBlue;
        break;
      case 481:
        numberPrimaryColour = Color.white;
        break;
      case 483:
        numberPrimaryColour = Color.white;
        break;
      case 750:
        numberPrimaryColour = Color.white;
        break;
      case 792:
        numberPrimaryColour = Color.white;
        break;
      case 793:
        numberPrimaryColour = Color.white;
        break;
      case 1109:
        numberPrimaryColour = Color.white;
        break;
      case 1435:
        numberPrimaryColour = Color.black;
        break;
      case 1437:
        numberPrimaryColour = Color.red;
        break;
      case 1512:
        numberPrimaryColour = Color.white;
        break;
      case 1513:
        numberPrimaryColour = Color.white;
        break;
      case 1657:
        numberPrimaryColour = Color.red;
        break;
      case 1751:
        numberPrimaryColour = Color.white;
        break;
      default:
        numberPrimaryColour = originalColour;
        break;
    }
    return numberPrimaryColour;
  }

  public static Color GetHomeNumberSecondaryColour(Color originalColour, short clubDataID)
  {
    return FixtureKitHelper.GetHomeNumberPrimaryColour(originalColour, clubDataID);
  }

  public Color GetHomeShortsColour(Color originalColour, short clubDataID)
  {
    if (this.isClubFixture && App.instance.IsCreateClubSave && (int) clubDataID == (int) Game.CurrentUserClubData.WikiId)
      return Helpers.HexToColour(Game.CurrentUserClubData.HomeShortsColour1);
    Color homeShortsColour;
    switch (clubDataID)
    {
      case 385:
        homeShortsColour = Color.white;
        break;
      case 386:
        homeShortsColour = Color.black;
        break;
      case 389:
        homeShortsColour = Color.black;
        break;
      case 390:
        homeShortsColour = Color.black;
        break;
      case 391:
        homeShortsColour = Color.red;
        break;
      case 392:
        homeShortsColour = Color.black;
        break;
      case 393:
        homeShortsColour = Color.white;
        break;
      case 395:
        homeShortsColour = Color.black;
        break;
      case 398:
        homeShortsColour = Color.white;
        break;
      case 399:
        homeShortsColour = Color.white;
        break;
      case 400:
        homeShortsColour = Color.white;
        break;
      case 401:
        homeShortsColour = Color.red;
        break;
      case 402:
        homeShortsColour = Color.black;
        break;
      case 403:
        homeShortsColour = Color.white;
        break;
      case 404:
        homeShortsColour = Color.blue;
        break;
      case 406:
        homeShortsColour = Color.blue;
        break;
      case 411:
        homeShortsColour = Color.white;
        break;
      case 414:
        homeShortsColour = Color.white;
        break;
      case 417:
        homeShortsColour = Color.white;
        break;
      case 418:
        homeShortsColour = FixtureKitHelper.bochumBlue;
        break;
      case 419:
        homeShortsColour = FixtureKitHelper.brightGreen;
        break;
      case 481:
        homeShortsColour = Color.red;
        break;
      case 483:
        homeShortsColour = Color.black;
        break;
      case 750:
        homeShortsColour = FixtureKitHelper.augsburgGreen;
        break;
      case 792:
        homeShortsColour = Color.red;
        break;
      case 793:
        homeShortsColour = Color.blue;
        break;
      case 1109:
        homeShortsColour = FixtureKitHelper.pauliBrown;
        break;
      case 1435:
        homeShortsColour = Color.white;
        break;
      case 1437:
        homeShortsColour = Color.red;
        break;
      case 1512:
        homeShortsColour = Color.white;
        break;
      case 1513:
        homeShortsColour = Color.red;
        break;
      case 1657:
        homeShortsColour = Color.red;
        break;
      case 1751:
        homeShortsColour = Color.white;
        break;
      default:
        homeShortsColour = originalColour;
        break;
    }
    return homeShortsColour;
  }

  public static Color GetHomeShortsNumberPrimaryColour(Color originalColour, short clubDataID)
  {
    Color numberPrimaryColour;
    switch (clubDataID)
    {
      case 385:
        numberPrimaryColour = Color.red;
        break;
      case 386:
        numberPrimaryColour = Color.white;
        break;
      case 389:
        numberPrimaryColour = Color.white;
        break;
      case 390:
        numberPrimaryColour = Color.white;
        break;
      case 391:
        numberPrimaryColour = Color.white;
        break;
      case 392:
        numberPrimaryColour = Color.white;
        break;
      case 393:
        numberPrimaryColour = Color.black;
        break;
      case 395:
        numberPrimaryColour = Color.white;
        break;
      case 398:
        numberPrimaryColour = Color.blue;
        break;
      case 399:
        numberPrimaryColour = Color.red;
        break;
      case 400:
        numberPrimaryColour = Color.black;
        break;
      case 401:
        numberPrimaryColour = Color.white;
        break;
      case 402:
        numberPrimaryColour = Color.white;
        break;
      case 403:
        numberPrimaryColour = Color.blue;
        break;
      case 404:
        numberPrimaryColour = Color.white;
        break;
      case 406:
        numberPrimaryColour = Color.white;
        break;
      case 411:
        numberPrimaryColour = Color.black;
        break;
      case 414:
        numberPrimaryColour = FixtureKitHelper.werderCyan;
        break;
      case 417:
        numberPrimaryColour = Color.black;
        break;
      case 418:
        numberPrimaryColour = Color.white;
        break;
      case 419:
        numberPrimaryColour = Color.white;
        break;
      case 481:
        numberPrimaryColour = Color.white;
        break;
      case 483:
        numberPrimaryColour = Color.white;
        break;
      case 750:
        numberPrimaryColour = Color.white;
        break;
      case 792:
        numberPrimaryColour = Color.white;
        break;
      case 793:
        numberPrimaryColour = Color.white;
        break;
      case 1109:
        numberPrimaryColour = Color.white;
        break;
      case 1435:
        numberPrimaryColour = Color.black;
        break;
      case 1437:
        numberPrimaryColour = Color.white;
        break;
      case 1512:
        numberPrimaryColour = Color.black;
        break;
      case 1513:
        numberPrimaryColour = Color.white;
        break;
      case 1657:
        numberPrimaryColour = Color.white;
        break;
      case 1751:
        numberPrimaryColour = Color.blue;
        break;
      default:
        numberPrimaryColour = originalColour;
        break;
    }
    return numberPrimaryColour;
  }

  public static Color GetHomeShortsNumberSecondaryColour(Color originalColour, short clubDataID)
  {
    return FixtureKitHelper.GetHomeShortsNumberPrimaryColour(originalColour, clubDataID);
  }

  public Color GetHomeSockColour(Color originalColour, short clubDataID)
  {
    if (this.isClubFixture && App.instance.IsCreateClubSave && (int) clubDataID == (int) Game.CurrentUserClubData.WikiId)
      return Helpers.HexToColour(Game.CurrentUserClubData.HomeShortsColour2);
    Color homeSockColour;
    switch (clubDataID)
    {
      case 385:
        homeSockColour = Color.white;
        break;
      case 386:
        homeSockColour = FixtureKitHelper.darkRed;
        break;
      case 389:
        homeSockColour = Color.blue;
        break;
      case 390:
        homeSockColour = Color.red;
        break;
      case 391:
        homeSockColour = Color.red;
        break;
      case 392:
        homeSockColour = Color.yellow;
        break;
      case 393:
        homeSockColour = Color.white;
        break;
      case 395:
        homeSockColour = Color.black;
        break;
      case 398:
        homeSockColour = Color.blue;
        break;
      case 399:
        homeSockColour = Color.red;
        break;
      case 400:
        homeSockColour = Color.white;
        break;
      case 401:
        homeSockColour = Color.blue;
        break;
      case 402:
        homeSockColour = Color.white;
        break;
      case 403:
        homeSockColour = Color.blue;
        break;
      case 404:
        homeSockColour = Color.white;
        break;
      case 406:
        homeSockColour = Color.blue;
        break;
      case 411:
        homeSockColour = Color.red;
        break;
      case 414:
        homeSockColour = FixtureKitHelper.werderCyan;
        break;
      case 417:
        homeSockColour = Color.white;
        break;
      case 418:
        homeSockColour = FixtureKitHelper.bochumBlue;
        break;
      case 419:
        homeSockColour = FixtureKitHelper.brightGreen;
        break;
      case 481:
        homeSockColour = Color.red;
        break;
      case 483:
        homeSockColour = Color.black;
        break;
      case 750:
        homeSockColour = Color.red;
        break;
      case 792:
        homeSockColour = Color.red;
        break;
      case 793:
        homeSockColour = Color.blue;
        break;
      case 1109:
        homeSockColour = FixtureKitHelper.pauliBrown;
        break;
      case 1435:
        homeSockColour = Color.white;
        break;
      case 1437:
        homeSockColour = Color.white;
        break;
      case 1512:
        homeSockColour = Color.red;
        break;
      case 1513:
        homeSockColour = Color.red;
        break;
      case 1657:
        homeSockColour = Color.red;
        break;
      case 1751:
        homeSockColour = Color.white;
        break;
      default:
        homeSockColour = originalColour;
        break;
    }
    return homeSockColour;
  }

  public Color GetAwayShortsColour(Color originalColour, short clubDataID, bool usingHomeKit)
  {
    if (!this.isClubFixture || !App.instance.IsCreateClubSave || (int) clubDataID != (int) Game.CurrentUserClubData.WikiId)
      return originalColour;
    return !usingHomeKit ? Helpers.HexToColour(Game.CurrentUserClubData.AwayShortsColour1) : Helpers.HexToColour(Game.CurrentUserClubData.HomeShortsColour1);
  }

  public Color GetAwaySockColour(Color originalColour, short clubDataID, bool usingHomeKit)
  {
    if (!this.isClubFixture || !App.instance.IsCreateClubSave || (int) clubDataID != (int) Game.CurrentUserClubData.WikiId)
      return originalColour;
    return !usingHomeKit ? Helpers.HexToColour(Game.CurrentUserClubData.AwayShortsColour2) : Helpers.HexToColour(Game.CurrentUserClubData.HomeShortsColour2);
  }

  public class KitData
  {
    public string colour1;
    public string colour2;
    public ClubKitStyle style;
    public LicencedKitData.KitData customKitData;
    public int premiumKitId;

    public void SetInternationalKit(InternationalTeam team, bool isHomeKit)
    {
      this.colour1 = isHomeKit ? team.HomeColour1 : team.AwayColour1;
      this.colour2 = isHomeKit ? team.HomeColour2 : team.AwayColour2;
      this.style = Club.GetKitStyle(isHomeKit ? (short) team.KitID : (short) team.AwayKitID);
    }

    public void SetClubKit(Club club, bool isHomeKit)
    {
      this.colour1 = isHomeKit ? club.HomeColour1 : club.AwayColour1;
      this.colour2 = isHomeKit ? club.HomeColour2 : club.AwayColour2;
      this.style = Club.GetKitStyle(isHomeKit ? club.KitID : club.AwayKitID);
    }

    public void SetLicencedKit(LicencedKitData.KitData licencedKit)
    {
      this.customKitData = licencedKit;
      this.colour1 = licencedKit.shirtPrimaryHex;
      this.colour2 = licencedKit.shirtSecondaryHex;
      this.style = licencedKit.shirtPattern;
    }

    public void SetPremiumKit(LicencedKitData.KitData premiumKit, int kitId)
    {
      this.customKitData = premiumKit;
      this.colour1 = premiumKit.shirtPrimaryHex;
      this.colour2 = premiumKit.shirtSecondaryHex;
      this.style = premiumKit.shirtPattern;
      this.premiumKitId = kitId;
    }
  }
}
