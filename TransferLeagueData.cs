// Decompiled with JetBrains decompiler
// Type: TransferLeagueData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class TransferLeagueData
{
  public const short CONST_CLUB_ARSENAL = 1;
  public const short CONST_CLUB_ASTON_VILLA = 2;
  public const short CONST_CLUB_BIRMINGHAM_CITY = 4;
  public const short CONST_CLUB_BLACKBURN_ROVERS = 5;
  public const short CONST_CLUB_BRIGHTON_AND_HOVE_ALBION = 12;
  public const short CONST_CLUB_BURNLEY = 15;
  public const short CONST_CLUB_CARDIFF_CITY = 18;
  public const short CONST_CLUB_CHELSEA = 21;
  public const short CONST_CLUB_CRYSTAL_PALACE = 27;
  public const short CONST_CLUB_EVERTON = 31 /*0x1F*/;
  public const short CONST_CLUB_LEICESTER_CITY = 41;
  public const short CONST_CLUB_LIVERPOOL = 44;
  public const short CONST_CLUB_MANCHESTER_CITY = 47;
  public const short CONST_CLUB_MANCHESTER_UNITED = 49;
  public const short CONST_CLUB_NEWCASTLE_UNITED = 52;
  public const short CONST_CLUB_PORTSMOUTH = 62;
  public const short CONST_CLUB_SOUTHAMPTON = 72;
  public const short CONST_CLUB_SUNDERLAND = 76;
  public const short CONST_CLUB_SWANSEA_CITY = 77;
  public const short CONST_CLUB_TOTTENHAM_HOTSPUR = 80 /*0x50*/;
  public const short CONST_CLUB_WEST_BROMWICH_ALBION = 84;
  public const short CONST_CLUB_WEST_HAM_UNITED = 85;
  public const short CONST_CLUB_WOLVERHAMPTON_WANDERERS = 88;
  public const short CONST_CLUB_ATALANTA_BC = 96 /*0x60*/;
  public const short CONST_CLUB_ACF_FIORENTINA = 107;
  public const short CONST_CLUB_GENOA = 108;
  public const short CONST_CLUB_INTERNAZIONALE = 109;
  public const short CONST_CLUB_JUVENTUS = 110;
  public const short CONST_CLUB_SS_LAZIO = 111;
  public const short CONST_CLUB_AC_MILAN = 115;
  public const short CONST_CLUB_SSC_NAPOLI = 746;
  public const short CONST_CLUB_AS_ROMA = 123;
  public const short CONST_CLUB_SAMPDORIA = 125;
  public const short CONST_CLUB_TORINO = 128 /*0x80*/;
  public const short CONST_CLUB_ATHLETIC_CLUB = 138;
  public const short CONST_CLUB_ATLETICO_MADRID = 139;
  public const short CONST_CLUB_BARCELONA = 140;
  public const short CONST_CLUB_ESPANYOL = 148;
  public const short CONST_CLUB_REAL_BETIS = 162;
  public const short CONST_CLUB_REAL_MADRID = 163;
  public const short CONST_CLUB_REAL_SOCIEDAD = 165;
  public const short CONST_CLUB_SEVILLA = 168;
  public const short CONST_CLUB_VALENCIA_CF = 172;
  public const short CONST_CLUB_VILLARREAL_CF = 174;
  public const short CONST_CLUB_AJAX_AMSTERDAM = 180;
  public const short CONST_CLUB_FEYENOORD = 192 /*0xC0*/;
  public const short CONST_CLUB_PSV = 201;
  public const short CONST_CLUB_SL_BENFICA = 218;
  public const short CONST_CLUB_FC_PORTO = 224 /*0xE0*/;
  public const short CONST_CLUB_SPORTING_CP = 246;
  public const short CONST_CLUB_RIVER_PLATE = 282;
  public const short CONST_CLUB_BOCA_JUNIORS = 270;
  public const short CONST_CLUB_INDEPENDIENTE = 275;
  public const short CONST_CLUB_RACING_CLUB = 281;
  public const short CONST_CLUB_ROSARIO_CENTRAL = 283;
  public const short CONST_CLUB_NEWELLS_OLD_BOYS = 278;
  public const short CONST_CLUB_GIMNASIA_LA_PLATA = 600;
  public const short CONST_CLUB_CORINTHIANS = 290;
  public const short CONST_CLUB_FLAMENGO = 294;
  public const short CONST_CLUB_FLUMINENSE = 295;
  public const short CONST_CLUB_PALMERIAS = 300;
  public const short CONST_CLUB_VASCO_DA_GAMA = 307;
  public const short CONST_CLUB_CRUZEIRO = 292;
  public const short CONST_CLUB_ATLETICO_MINEIRO = 286;
  public const short CONST_CLUB_GREMIO = 602;
  public const short CONST_CLUB_SC_INTERNACIONAL = 298;
  public const short CONST_CLUB_LILLE_OSC = 432;
  public const short CONST_CLUB_OLYMPIQUE_LYON = 329;
  public const short CONST_CLUB_OLYMPIQUE_MARSEILLE = 330;
  public const short CONST_CLUB_AS_MONACO = 332;
  public const short CONST_CLUB_PARIS_SAINT_GERMAIN = 338;
  public const short CONST_CLUB_DYNAMO_KYIV = 347;
  public const short CONST_CLUB_SHAKHTAR_DONETSK = 348;
  public const short CONST_CLUB_BESIKTAS_JK = 349;
  public const short CONST_CLUB_FENERBAHCE_SK = 350;
  public const short CONST_CLUB_GALATASARAY_SK = 351;
  public const short CONST_CLUB_OLYMPIACOS = 373;
  public const short CONST_CLUB_PANATHINAIKOS = 374;
  public const short CONST_CLUB_NACIONAL = 375;
  public const short CONST_CLUB_PENAROL = 376;
  public const short CONST_CLUB_CRVENA_ZVEZDA = 380;
  public const short CONST_CLUB_FK_PARTIZAN = 381;
  public const short CONST_CLUB_BAYER_LEVERKUSEN = 390;
  public const short CONST_CLUB_BAYERN_MUNCHEN = 391;
  public const short CONST_CLUB_BORUSSIA_DORTMUND = 392;
  public const short CONST_CLUB_EINTRACHT_FRANKFURT = 395;
  public const short CONST_CLUB_RB_LEIPZIG = 1657;
  public const short CONST_CLUB_BORUSSIA_MONCHENGLADBACH = 393;
  public const short CONST_CLUB_FC_SCHALKE = 398;
  public const short CONST_CLUB_VFL_WOLFSBURG = 419;
  public const short CONST_CLUB_GLASGOW_CELTIC = 421;
  public const short CONST_CLUB_HEART_OF_MIDLOTHIAN = 424;
  public const short CONST_CLUB_HIBERNIAN = 425;
  public const short CONST_CLUB_GLASGOW_RANGERS = 429;
  public static readonly Dictionary<short, List<short>> CLUB_RIVALS = new Dictionary<short, List<short>>()
  {
    {
      (short) 47,
      new List<short>() { (short) 49 }
    },
    {
      (short) 44,
      new List<short>() { (short) 49, (short) 31 /*0x1F*/ }
    },
    {
      (short) 1,
      new List<short>() { (short) 80 /*0x50*/ }
    },
    {
      (short) 80 /*0x50*/,
      new List<short>() { (short) 1 }
    },
    {
      (short) 49,
      new List<short>() { (short) 44, (short) 47 }
    },
    {
      (short) 31 /*0x1F*/,
      new List<short>() { (short) 44 }
    },
    {
      (short) 88,
      new List<short>() { (short) 84 }
    },
    {
      (short) 12,
      new List<short>() { (short) 27 }
    },
    {
      (short) 15,
      new List<short>() { (short) 5 }
    },
    {
      (short) 27,
      new List<short>() { (short) 12 }
    },
    {
      (short) 72,
      new List<short>() { (short) 62 }
    },
    {
      (short) 2,
      new List<short>() { (short) 4 }
    },
    {
      (short) 4,
      new List<short>() { (short) 2 }
    },
    {
      (short) 18,
      new List<short>() { (short) 77 }
    },
    {
      (short) 52,
      new List<short>() { (short) 76 }
    },
    {
      (short) 140,
      new List<short>() { (short) 163, (short) 148 }
    },
    {
      (short) 163,
      new List<short>() { (short) 140, (short) 139 }
    },
    {
      (short) 139,
      new List<short>() { (short) 163 }
    },
    {
      (short) 168,
      new List<short>() { (short) 162 }
    },
    {
      (short) 162,
      new List<short>() { (short) 168 }
    },
    {
      (short) 148,
      new List<short>() { (short) 140 }
    },
    {
      (short) 165,
      new List<short>() { (short) 138 }
    },
    {
      (short) 138,
      new List<short>() { (short) 165 }
    },
    {
      (short) 270,
      new List<short>() { (short) 282 }
    },
    {
      (short) 282,
      new List<short>() { (short) 270 }
    },
    {
      (short) 275,
      new List<short>() { (short) 281, (short) 600 }
    },
    {
      (short) 281,
      new List<short>() { (short) 275 }
    },
    {
      (short) 283,
      new List<short>() { (short) 278 }
    },
    {
      (short) 278,
      new List<short>() { (short) 283 }
    },
    {
      (short) 600,
      new List<short>() { (short) 275 }
    },
    {
      (short) 300,
      new List<short>() { (short) 290 }
    },
    {
      (short) 290,
      new List<short>() { (short) 300 }
    },
    {
      (short) 295,
      new List<short>() { (short) 294 }
    },
    {
      (short) 294,
      new List<short>() { (short) 295, (short) 307 }
    },
    {
      (short) 307,
      new List<short>() { (short) 294 }
    },
    {
      (short) 292,
      new List<short>() { (short) 286 }
    },
    {
      (short) 286,
      new List<short>() { (short) 292 }
    },
    {
      (short) 602,
      new List<short>() { (short) 298 }
    },
    {
      (short) 298,
      new List<short>() { (short) 602 }
    },
    {
      (short) 110,
      new List<short>() { (short) 128 /*0x80*/ }
    },
    {
      (short) 111,
      new List<short>() { (short) 123 }
    },
    {
      (short) 123,
      new List<short>() { (short) 111 }
    },
    {
      (short) 109,
      new List<short>() { (short) 115 }
    },
    {
      (short) 115,
      new List<short>() { (short) 109 }
    },
    {
      (short) 108,
      new List<short>() { (short) 125 }
    },
    {
      (short) 125,
      new List<short>() { (short) 108 }
    },
    {
      (short) 338,
      new List<short>() { (short) 330 }
    },
    {
      (short) 330,
      new List<short>() { (short) 338 }
    },
    {
      (short) 373,
      new List<short>() { (short) 374 }
    },
    {
      (short) 374,
      new List<short>() { (short) 373 }
    },
    {
      (short) 375,
      new List<short>() { (short) 376 }
    },
    {
      (short) 376,
      new List<short>() { (short) 375 }
    },
    {
      (short) 380,
      new List<short>() { (short) 381 }
    },
    {
      (short) 381,
      new List<short>() { (short) 380 }
    },
    {
      (short) 350,
      new List<short>() { (short) 351 }
    },
    {
      (short) 351,
      new List<short>() { (short) 350 }
    },
    {
      (short) 180,
      new List<short>() { (short) 192 /*0xC0*/ }
    },
    {
      (short) 192 /*0xC0*/,
      new List<short>() { (short) 180 }
    },
    {
      (short) 218,
      new List<short>() { (short) 224 /*0xE0*/, (short) 246 }
    },
    {
      (short) 224 /*0xE0*/,
      new List<short>() { (short) 218 }
    },
    {
      (short) 246,
      new List<short>() { (short) 218 }
    },
    {
      (short) 392,
      new List<short>() { (short) 398 }
    },
    {
      (short) 398,
      new List<short>() { (short) 392 }
    },
    {
      (short) 429,
      new List<short>() { (short) 421 }
    },
    {
      (short) 421,
      new List<short>() { (short) 429 }
    },
    {
      (short) 424,
      new List<short>() { (short) 425 }
    },
    {
      (short) 425,
      new List<short>() { (short) 424 }
    }
  };
}
