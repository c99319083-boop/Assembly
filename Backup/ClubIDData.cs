// Decompiled with JetBrains decompiler
// Type: ClubIDData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ClubIDData
{
  public const int WOLVES = 88;
  public const int INTER_MILAN = 109;
  public const int FC_HEIDENHEIM_1846 = 1513;
  public const int FC_KÖLN = 385;
  public const int FC_UNION_BERLIN = 792;
  public const int FSV_MAINZ_05 = 399;
  public const int BAYER_LEVERKUSEN = 390;
  public const int BAYERN_MÜNCHEN = 391;
  public const int BORUSSIA_DORTMUND = 392;
  public const int BORUSSIA_MÖNCHENGLADBACH = 393;
  public const int EINTRACHT_FRANKFURT = 395;
  public const int FC_AUGSBURG = 750;
  public const int FC_ST_PAULI = 1109;
  public const int HAMBURGER_SV = 401;
  public const int RB_LEIPZIG = 1657;
  public const int SC_FREIBURG = 411;
  public const int TSG_1899_HOFFENHEIM = 793;
  public const int VFB_STUTTGART = 417;
  public const int VFL_WOLFSBURG = 419;
  public const int WERDER_BREMEN = 414;
  public const int FC_KAISERSLAUTERN = 405;
  public const int FC_MAGDEBURG = 2968;
  public const int FC_NÜRNBERG = 386;
  public const int ARMINIA_BIELEFELD = 389;
  public const int DYNAMO_DRESDEN = 394;
  public const int EINTRACHT_BRAUNSCHWEIG = 482;
  public const int FC_SCHALKE_04 = 398;
  public const int FORTUNA_DÜSSELDORF = 481;
  public const int HANNOVER_96 = 402;
  public const int HERTHA_BSC = 404;
  public const int HOLSTEIN_KIEL = 1512;
  public const int KARLSRUHER_SC = 406;
  public const int PREUSSEN_MUNSTER = 1662;
  public const int SC_PADERBORN_07 = 483;
  public const int SPVGG_GREUTHER_FÜRTH = 400;
  public const int SV_DARMSTADT_98 = 1751;
  public const int SV_ELVERSBERG = 1753;
  public const int VFL_BOCHUM = 418;
  public const int HANSA_ROSTOCK = 403;
  public const int JAHN_REGENSBURG = 1437;
  public const int SV_SANDHAUSEN = 1435;
  public const int SV_WEHEN_WIESBADEN = 1123;
  public const int VFL_OSNABRUCK = 1122;

  public static bool IsBundesligaTeam(int clubDataID)
  {
    switch (clubDataID)
    {
      case 385:
      case 386:
      case 389:
      case 390:
      case 391:
      case 392:
      case 393:
      case 394:
      case 395:
      case 398:
      case 399:
      case 400:
      case 401:
      case 402:
      case 404:
      case 405:
      case 406:
      case 411:
      case 414:
      case 417:
      case 418:
      case 419:
      case 481:
      case 482:
      case 483:
      case 750:
      case 792:
      case 793:
      case 1109:
      case 1512:
      case 1513:
      case 1657:
      case 1662:
      case 1751:
      case 1753:
      case 2968:
        return true;
      default:
        return false;
    }
  }
}
