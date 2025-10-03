// Decompiled with JetBrains decompiler
// Type: KitLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public static class KitLoader
{
  public const int PreOrderKitId = -1;
  private static readonly List<string> PremiumKitIds = new List<string>()
  {
    "PreRegReward",
    "sm_kit_xmas_santa",
    "sm_kit_xmas_elf",
    "sm_kit_sm26_away",
    "sm_kit_sm26_home",
    "sm_kit_inv_home",
    "sm_kit_inv_away",
    "sm_kit_generic_1"
  };
  private static List<LicencedKitData.KitData> PremiumHomeKitData;
  private static List<LicencedKitData.KitData> PremiumAwayKitData;

  public static short GetPremiumKitIndex(string val)
  {
    return KitLoader.PremiumKitIds.Contains(val) ? (short) (KitLoader.PremiumKitIds.IndexOf(val) * -1 - 1) : (short) 0;
  }

  public static LicencedKitData.KitData GetPlaceholderKitData(string id, bool home)
  {
    return KitLoader.GetPlaceholderCustomKit(id, home) ?? new LicencedKitData.KitData(Color.white, Color.black, Color.magenta, Color.cyan, Color.yellow, Color.red);
  }

  public static LicencedKitData.KitData GetPlaceholderKitData(
    string id,
    bool home,
    out bool foundKit)
  {
    LicencedKitData.KitData placeholderKitData = KitLoader.GetPlaceholderCustomKit(id, home);
    if (placeholderKitData == null)
    {
      foundKit = false;
      placeholderKitData = new LicencedKitData.KitData(Color.white, Color.black, Color.magenta, Color.cyan, Color.yellow, Color.red);
    }
    else
      foundKit = true;
    return placeholderKitData;
  }

  public static bool IsPremiumKit(int premiumKitIndex) => premiumKitIndex < 0;

  private static TextAsset GetPathForPremiumKits() => Resources.Load<TextAsset>("PremiumKits");

  private static void GeneratePremiumKits()
  {
    TextAsset pathForPremiumKits = KitLoader.GetPathForPremiumKits();
    if ((UnityEngine.Object) pathForPremiumKits == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "NO DATA FOR WORLD CUP 22");
    }
    else
    {
      KitLoader.PremiumAwayKitData = new List<LicencedKitData.KitData>();
      KitLoader.PremiumHomeKitData = new List<LicencedKitData.KitData>();
      string[] strArray1 = pathForPremiumKits.text.Split("\n"[0], StringSplitOptions.None);
      bool flag = true;
      for (int index = 1; index < strArray1.Length; ++index)
      {
        if (index > KitLoader.PremiumKitIds.Count + 1)
          flag = false;
        if (index != KitLoader.PremiumKitIds.Count + 1)
        {
          string[] strArray2 = strArray1[index].Split(',', StringSplitOptions.None);
          float outlineThickness1 = 0.0f;
          float outlineThickness2 = 0.0f;
          float outlineThickness3 = 0.0f;
          LicencedKitData.KitTextData numberTextData = new LicencedKitData.KitTextData(KitLoader.ColorFromHex(strArray2[5]), KitLoader.ColorFromHex(strArray2[5]), false, outlineThickness1);
          LicencedKitData.KitTextData nameTextData = new LicencedKitData.KitTextData(KitLoader.ColorFromHex(strArray2[5]), KitLoader.ColorFromHex(strArray2[5]), KitLoader.ParseBool(strArray2[5]), outlineThickness2);
          LicencedKitData.KitTextData shortsNumberTextData = new LicencedKitData.KitTextData(KitLoader.ColorFromHex(strArray2[7]), KitLoader.ColorFromHex(strArray2[7]), KitLoader.ParseBool(strArray2[7]), outlineThickness3);
          LicencedKitData.KitData kitData = new LicencedKitData.KitData(strArray2[2], strArray2[3], KitLoader.ParsePattern(strArray2[4]), strArray2[6], strArray2[7], nameTextData, numberTextData, shortsNumberTextData, "", "");
          if (flag)
            KitLoader.PremiumHomeKitData.Add(kitData);
          else
            KitLoader.PremiumAwayKitData.Add(kitData);
        }
      }
    }
  }

  public static LicencedKitData.KitData GetPlaceholderCustomKit(string id, bool homeKit)
  {
    if (KitLoader.PremiumAwayKitData == null)
      KitLoader.GeneratePremiumKits();
    if (!KitLoader.PremiumKitIds.Contains(id))
      return (LicencedKitData.KitData) null;
    int index = KitLoader.PremiumKitIds.IndexOf(id);
    return homeKit ? KitLoader.PremiumHomeKitData[index] : KitLoader.PremiumAwayKitData[index];
  }

  private static Color ColorFromHex(string hex)
  {
    Color color = Color.white;
    ColorUtility.TryParseHtmlString(hex, out color);
    return color;
  }

  private static ClubKitStyle ParsePattern(string val)
  {
    switch (val)
    {
      case "hoops":
        return ClubKitStyle.Hoops;
      case "Stripes":
        return ClubKitStyle.Stripes;
      case "Block":
        return ClubKitStyle.Block;
      case "Hoops":
        return ClubKitStyle.Hoops;
      case "HalfHalf":
        return ClubKitStyle.HalfHalf;
      case "Sleeves":
        return ClubKitStyle.Sleeves;
      default:
        return ClubKitStyle.Block;
    }
  }

  private static bool ParseBool(string st)
  {
    switch (st)
    {
      case "FALSE":
        return false;
      case "TRUE":
        return true;
      default:
        return false;
    }
  }
}
