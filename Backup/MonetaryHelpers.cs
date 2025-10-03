// Decompiled with JetBrains decompiler
// Type: MonetaryHelpers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class MonetaryHelpers
{
  public static void SetCurrency(string country)
  {
    if (PlayerPrefs.HasKey("prefcurrency"))
      return;
    short num;
    switch (country)
    {
      case "AT":
      case "BE":
      case "BG":
      case "CY":
      case "CZ":
      case "DE":
      case "EE":
      case "ES":
      case "FI":
      case "FR":
      case "GR":
      case "HR":
      case "HU":
      case "IE":
      case "IT":
      case "LT":
      case "LU":
      case "LV":
      case "MT":
      case "NL":
      case "PL":
      case "PT":
      case "RO":
      case "SE":
      case "SI":
      case "SK":
        App.CurrencyConversionRate = Constants.CONST_CURRENCY_CONVERSION[(short) 2];
        App.CurrencySymbol = Constants.AvailableCurrencies[(short) 2];
        num = (short) 2;
        break;
      case "GB":
        App.CurrencyConversionRate = Constants.CONST_CURRENCY_CONVERSION[(short) 1];
        App.CurrencySymbol = Constants.AvailableCurrencies[(short) 1];
        num = (short) 1;
        break;
      default:
        App.CurrencyConversionRate = Constants.CONST_CURRENCY_CONVERSION[(short) 3];
        App.CurrencySymbol = Constants.AvailableCurrencies[(short) 3];
        num = (short) 3;
        break;
    }
    PlayerPrefs.SetInt("prefcurrency", (int) num);
  }

  public static void SetCurrency(short SelectedCurrency)
  {
    App.CurrencyConversionRate = Constants.CONST_CURRENCY_CONVERSION[SelectedCurrency];
    App.CurrencySymbol = Constants.AvailableCurrencies[SelectedCurrency];
    PlayerPrefs.SetInt("prefcurrency", (int) SelectedCurrency);
  }

  public static string GetValueTextPrecise(double value)
  {
    int num = value < 0.0 ? 1 : 0;
    value = Math.Abs(value);
    value *= App.CurrencyConversionRate;
    string valueTextPrecise = App.CurrencySymbol + MonetaryHelpers.GetValueString(value);
    if (num != 0)
      valueTextPrecise = "- " + valueTextPrecise;
    return valueTextPrecise;
  }

  public static string GetValueString(double value)
  {
    string empty = string.Empty;
    string text1 = Translation.GetText("million");
    string str1 = "bn";
    string text2 = Translation.GetText("thousand");
    string valueString;
    if (value >= 1000000000.0)
      valueString = (value / 1000000000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + str1;
    else if (value >= 10000000.0)
      valueString = value < 1000000000.0 ? (value / 1000000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text1 : (value / 1000000000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + str1;
    else if (value >= 1000000.0)
      valueString = (value / 1000000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text1;
    else if (value >= 500000.0)
    {
      if (value >= 1000000.0)
      {
        valueString = (value / 1000000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text1;
      }
      else
      {
        string str2 = (value / 1000.0).ToString().TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/');
        int length = str2.IndexOfAny(new char[3]
        {
          '.',
          ',',
          '/'
        });
        valueString = length <= 0 ? str2 + text2 : str2.Substring(0, length) + text2;
      }
    }
    else if (value >= 100000.0)
    {
      string str3 = (value / 1000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/');
      int length = str3.IndexOfAny(new char[3]
      {
        '.',
        ',',
        '/'
      });
      valueString = length <= 0 ? str3 + text2 : str3.Substring(0, length) + text2;
    }
    else if (value >= 10000.0)
    {
      value = (double) MonetaryHelpers.toNearest(value, 500.0);
      valueString = (value / 1000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text2;
    }
    else if (value >= 1000.0)
    {
      value = (double) MonetaryHelpers.toNearest(value, 100.0);
      valueString = (value / 1000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text2;
    }
    else
      valueString = value.ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/');
    return valueString;
  }

  public static string GetTransferText(Transfer transfer)
  {
    return transfer.IsUndisclosed && (int) transfer.ClubBidFromId != (int) Game.instance.CurrentManagedClubId && (int) transfer.ClubBidToId != (int) Game.instance.CurrentManagedClubId ? Translation.GetText("abbr-undisclosed") : MonetaryHelpers.GetValueText((double) transfer.Amount);
  }

  public static string GetValueText(double value, bool userConversion = false)
  {
    int num = value < 0.0 ? 1 : 0;
    value = Math.Abs(value);
    if (userConversion)
      value *= App.CurrencyConversionRate;
    string currencySymbol = App.CurrencySymbol;
    string text1 = Translation.GetText("million");
    string text2 = Translation.GetText("thousand");
    string str1 = "bn";
    string str2;
    if (value >= 1000000000.0)
      str2 = (value / 1000000000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + str1;
    else if (value >= 10000000.0)
    {
      value = (double) MonetaryHelpers.toNearest(value, 500000.0);
      str2 = value < 1000000000.0 ? (value / 1000000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text1 : (value / 1000000000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + str1;
    }
    else if (value >= 1000000.0)
    {
      value = (double) MonetaryHelpers.toNearest(value, 250000.0);
      str2 = (value / 1000000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text1;
    }
    else if (value >= 500000.0)
    {
      value = (double) MonetaryHelpers.toNearest(value, 50000.0);
      str2 = value < 1000000.0 ? (value / 1000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text2 : (value / 1000000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text1;
    }
    else if (value >= 100000.0)
    {
      value = (double) MonetaryHelpers.toNearest(value, 10000.0);
      str2 = (value / 1000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text2;
    }
    else if (value >= 10000.0)
    {
      value = (double) MonetaryHelpers.toNearest(value, 500.0);
      str2 = (value / 1000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text2;
    }
    else if (value >= 1000.0)
    {
      value = (double) MonetaryHelpers.toNearest(value, 100.0);
      str2 = (value / 1000.0).ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/') + text2;
    }
    else
      str2 = value.ToString("F").TrimEnd('0').TrimEnd('.').TrimEnd(',').TrimEnd('/');
    string str3 = str2;
    string valueText = currencySymbol + str3;
    if (num != 0)
      valueText = "- " + valueText;
    return valueText;
  }

  public static string GetLongValueText(double value, bool userConversion = false)
  {
    string currencySymbol = App.CurrencySymbol;
    if (userConversion)
      value *= App.CurrencyConversionRate;
    string str = $"{value:n0}";
    return currencySymbol + str;
  }

  public static double IncrementMonetaryValue(double value, bool round)
  {
    double num1 = value >= 50.0 ? (value >= 100.0 ? (value >= 500.0 ? (value >= 1000.0 ? (value >= 5000.0 ? (value >= 10000.0 ? (value >= 50000.0 ? (value >= 100000.0 ? (value >= 500000.0 ? (value >= 1000000.0 ? (value >= 5000000.0 ? (value >= 10000000.0 ? 1000000.0 : 500000.0) : 250000.0) : 50000.0) : 25000.0) : 5000.0) : 2500.0) : 500.0) : 250.0) : 50.0) : 25.0) : 5.0) : 2.0;
    double num2 = value + num1;
    double num3 = num2;
    if (round)
      num3 = Math.Round(num2 / num1) * num1;
    return num3;
  }

  public static double DecrementMonetaryValue(double value, bool round)
  {
    double num1 = value > 50.0 ? (value > 100.0 ? (value > 500.0 ? (value > 1000.0 ? (value > 5000.0 ? (value > 10000.0 ? (value > 50000.0 ? (value > 100000.0 ? (value > 500000.0 ? (value > 1000000.0 ? (value > 5000000.0 ? (value > 10000000.0 ? -1000000.0 : -500000.0) : -250000.0) : -50000.0) : -25000.0) : -5000.0) : -2500.0) : -500.0) : -250.0) : -50.0) : -25.0) : -5.0) : -2.0;
    double num2 = value + num1;
    double num3 = num2;
    if (round)
      num3 = Math.Round(num2 / num1) * num1;
    return num3;
  }

  public static int RoundMonetaryValue(double num)
  {
    if (num < 250.0)
      return MonetaryHelpers.toNearest(num, 10.0);
    if (num < 1000.0)
      return MonetaryHelpers.toNearest(num, 25.0);
    if (num < 5000.0)
      return MonetaryHelpers.toNearest(num, 50.0);
    if (num < 10000.0)
      return MonetaryHelpers.toNearest(num, 100.0);
    if (num < 50000.0)
      return MonetaryHelpers.toNearest(num, 500.0);
    if (num < 100000.0)
      return MonetaryHelpers.toNearest(num, 1000.0);
    if (num < 5000000.0)
      return MonetaryHelpers.toNearest(num, 5000.0);
    if (num < 1000000.0)
      return MonetaryHelpers.toNearest(num, 10000.0);
    if (num < 5000000.0)
      return MonetaryHelpers.toNearest(num, 50000.0);
    if (num < 10000000.0)
      return MonetaryHelpers.toNearest(num, 100000.0);
    return num < 50000000.0 ? MonetaryHelpers.toNearest(num, 500000.0) : MonetaryHelpers.toNearest(num, 1000000.0);
  }

  public static int toNearest(double num, double nearest)
  {
    return (int) (Math.Round(num / nearest) * nearest);
  }

  public static int toNearestUp(double num, double nearest)
  {
    return (int) (Math.Ceiling(num / nearest) * nearest);
  }
}
