// Decompiled with JetBrains decompiler
// Type: ContractLengthSearch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ContractLengthSearch
{
  private static int[] sliderToMonthMap = new int[5]
  {
    6,
    12,
    18,
    24,
    int.MaxValue
  };
  public const int OptionsMinValue = 0;
  public const int OptionsMaxValue = 4;

  public static ContractSearchEnquiry GetSearchEnquiryEnumValue(int value)
  {
    int length = Enum.GetNames(typeof (ContractSearchEnquiry)).Length;
    return value > length ? (ContractSearchEnquiry) (length - 1) : (ContractSearchEnquiry) (value - 1);
  }

  public static string GetContractSearchStringFromSliderVal(int value)
  {
    if (value == 4)
      return Translation.GetText("any");
    return Translation.TemplateReplace(Translation.GetText("contract-expiry-x-months"), new Dictionary<string, string>()
    {
      {
        "x",
        ContractLengthSearch.GetMonthsFromSliderValue(value).ToString()
      }
    });
  }

  public static string GetContractSearchStringFromMonths(int value)
  {
    if (value == int.MaxValue)
      return Translation.GetText("any");
    return Translation.TemplateReplace(Translation.GetText("contract-expiry-x-months"), new Dictionary<string, string>()
    {
      {
        "x",
        value.ToString()
      }
    });
  }

  public static int GetMonthsFromSliderValue(int value)
  {
    return value > ContractLengthSearch.sliderToMonthMap.Length ? int.MaxValue : ContractLengthSearch.sliderToMonthMap[value];
  }
}
