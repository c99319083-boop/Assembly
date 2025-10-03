// Decompiled with JetBrains decompiler
// Type: AttributesFunctions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class AttributesFunctions
{
  public static int GetAttributeType(int attr, bool isKeeper)
  {
    return (isKeeper ? Attribs.keeperAttributeTypes : Attribs.outfieldAttributeTypes)[attr];
  }

  public static int[] GetTechnicalAttributesDisplayOrder(bool isKeeper)
  {
    return isKeeper ? new int[7]
    {
      10,
      11,
      12,
      13,
      14,
      15,
      16 /*0x10*/
    } : new int[15]
    {
      10,
      11,
      12,
      14,
      15,
      16 /*0x10*/,
      17,
      18,
      19,
      20,
      21,
      24,
      23,
      22,
      13
    };
  }

  public static int[] GetPhysicalAttributesDisplayOrder(bool isKeeper)
  {
    return isKeeper ? new int[3]{ 6, 4, 5 } : new int[5]
    {
      6,
      4,
      25,
      5,
      27
    };
  }

  public static int[] GetMentalAttributesDisplayOrder(bool isKeeper)
  {
    return isKeeper ? new int[4]{ 0, 1, 2, 8 } : new int[5]
    {
      0,
      1,
      2,
      7,
      8
    };
  }

  public static string GetHiddenAttributeDisplayString() => "??";

  public static string GetAttributeName(int attr, bool isKeeper)
  {
    if (isKeeper)
    {
      switch (attr)
      {
        case 0:
          return Translation.GetText("attr-aggression");
        case 1:
          return Translation.GetText("attr-composure");
        case 2:
          return Translation.GetText("attr-concentration");
        case 4:
          return Translation.GetText("attr-pace");
        case 5:
          return Translation.GetText("attr-strength");
        case 6:
          return Translation.GetText("attr-aerialAbility");
        case 8:
          return Translation.GetText("attr-leadership");
        case 11:
          return Translation.GetText("attr-distribution");
        case 12:
          return Translation.GetText("attr-handling");
        case 13:
          return Translation.GetText("attr-oneOnOnes");
        case 14:
          return Translation.GetText("attr-shotStopping");
        case 15:
          return Translation.GetText("attr-positioning");
        case 16 /*0x10*/:
          return Translation.GetText("attr-savingPenalties");
        default:
          return Translation.GetText("attr-commandOfArea");
      }
    }
    else
    {
      switch (attr)
      {
        case 0:
          return Translation.GetText("attr-aggression");
        case 1:
          return Translation.GetText("attr-composure");
        case 2:
          return Translation.GetText("attr-concentration");
        case 4:
          return Translation.GetText("attr-pace");
        case 5:
          return Translation.GetText("attr-strength");
        case 6:
          return Translation.GetText("attr-aerialAbility");
        case 7:
          return Translation.GetText("attr-flair");
        case 8:
          return Translation.GetText("attr-leadership");
        case 11:
          return Translation.GetText("attr-tackling");
        case 12:
          return Translation.GetText("attr-positioning");
        case 13:
          return Translation.GetText("attr-creativity");
        case 14:
          return Translation.GetText("attr-movement");
        case 15:
          return Translation.GetText("attr-finishing");
        case 16 /*0x10*/:
          return Translation.GetText("attr-dribbling");
        case 17:
          return Translation.GetText("attr-longshots");
        case 18:
          return Translation.GetText("attr-crossing");
        case 19:
          return Translation.GetText("attr-control");
        case 20:
          return Translation.GetText("attr-longPassing");
        case 21:
          return Translation.GetText("attr-passing");
        case 22:
          return Translation.GetText("attr-corners");
        case 23:
          return Translation.GetText("attr-freekicks");
        case 24:
          return Translation.GetText("attr-penalties");
        case 25:
          return Translation.GetText("attr-stamina");
        case 27:
          return Translation.GetText("attr-workrate");
        default:
          return Translation.GetText("attr-marking");
      }
    }
  }

  public static string GetAttributeName(GroupedGKAttributes attr)
  {
    switch (attr)
    {
      case GroupedGKAttributes.Defense:
        return Translation.GetText("defending");
      case GroupedGKAttributes.Saving:
        return Translation.GetText("attr-shotStopping");
      case GroupedGKAttributes.Passing:
        return Translation.GetText("attr-passing");
      case GroupedGKAttributes.OneOnOne:
        return Translation.GetText("attr-oneOnOnes");
      case GroupedGKAttributes.Aerial:
        return Translation.GetText("attr-aerialAbility");
      default:
        return Translation.GetText("attacking");
    }
  }

  public static string GetAttributeName(GroupedOutfieldAttributes attr)
  {
    switch (attr)
    {
      case GroupedOutfieldAttributes.Defense:
        return Translation.GetText("defending");
      case GroupedOutfieldAttributes.Tackling:
        return Translation.GetText("attr-tackling");
      case GroupedOutfieldAttributes.Shooting:
        return Translation.GetText("shooting");
      case GroupedOutfieldAttributes.Passing:
        return Translation.GetText("attr-passing");
      case GroupedOutfieldAttributes.Dribbling:
        return Translation.GetText("attr-dribbling");
      case GroupedOutfieldAttributes.Strength:
        return Translation.GetText("attr-strength");
      case GroupedOutfieldAttributes.Pace:
        return Translation.GetText("attr-pace");
      default:
        return Translation.GetText("attacking");
    }
  }

  public static string GetAttributeShortName(GroupedGKAttributes attr)
  {
    return AttributesFunctions.GetAttributeName(attr);
  }

  public static string GetAttributeShortName(GroupedOutfieldAttributes attr)
  {
    return AttributesFunctions.GetAttributeName(attr);
  }
}
