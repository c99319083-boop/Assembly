// Decompiled with JetBrains decompiler
// Type: Helpers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
public class Helpers : MonoBehaviour
{
  public static string GetPreferredFootString(int foot)
  {
    switch (foot)
    {
      case 1:
        return Translation.GetText("left");
      case 2:
        return Translation.GetText("either");
      default:
        return Translation.GetText("right");
    }
  }

  public static BasicPosition GetPlayerBasicPosition(int position)
  {
    if ((position & 1) != 0)
      return BasicPosition.Keeper;
    if ((position & 126) != 0)
      return BasicPosition.Defender;
    return (position & 8176) != 0 ? BasicPosition.Midfielder : BasicPosition.Forward;
  }

  public static string GetBasicPositionAnalyticString(int position)
  {
    string positionAnalyticString;
    switch (Helpers.GetPlayerBasicPosition(position))
    {
      case BasicPosition.Keeper:
        positionAnalyticString = "GK";
        break;
      case BasicPosition.Defender:
        positionAnalyticString = "D";
        break;
      case BasicPosition.Midfielder:
        positionAnalyticString = "M";
        break;
      case BasicPosition.Forward:
        positionAnalyticString = "F";
        break;
      default:
        positionAnalyticString = "";
        break;
    }
    return positionAnalyticString;
  }

  public static int GetPlayerBasicPositionMask(int position)
  {
    if ((position & 1) != 0)
      return 1;
    if ((position & 126) != 0)
      return 14;
    return (position & 8176) != 0 ? 8176 : 57344 /*0xE000*/;
  }

  public static string GetPositionLetterString(PlayerPosition position)
  {
    string positionLetterString;
    switch (Helpers.GetPlayerBasicPosition((int) position))
    {
      case BasicPosition.Keeper:
        positionLetterString = Translation.GetText("pos-GK");
        break;
      case BasicPosition.Defender:
        positionLetterString = Translation.GetText("pos-D");
        break;
      case BasicPosition.Midfielder:
        positionLetterString = Translation.GetText("pos-M");
        break;
      case BasicPosition.Forward:
        positionLetterString = Translation.GetText("pos-F");
        break;
      default:
        positionLetterString = "";
        break;
    }
    return positionLetterString;
  }

  public static string GetPlayerPositionString(int position, bool acronym = false)
  {
    int num1 = position;
    int num2 = 0;
    List<string> source1 = new List<string>();
    List<string> source2 = new List<string>();
    string str1 = "";
    List<string> source3 = new List<string>();
    int num3;
    if ((num1 & 1) > 0)
    {
      source1.Add(Translation.GetText("pos-GK"));
      source2.Add(Translation.GetText("pos-Goalkeeper"));
      source3.Add("");
      num3 = num2 + 1;
    }
    else
    {
      if ((num1 & 14) > 0)
      {
        string str2 = "";
        string text = Translation.GetText("pos-D");
        string str3 = Translation.GetText("pos-Defender");
        if ((num1 & 8) > 0)
        {
          str2 += Translation.GetText("pos-R");
          str3 = $"{str3} {Translation.GetText("pos-Right")}";
        }
        if ((num1 & 2) > 0)
        {
          str2 += Translation.GetText("pos-L");
          str3 = $"{str3} {Translation.GetText("pos-Left")}";
        }
        if ((num1 & 4) > 0)
        {
          str2 += Translation.GetText("pos-C");
          str3 = $"{str3} {Translation.GetText("pos-Centre")}";
        }
        source1.Add(text);
        source3.Add(str2);
        source2.Add(str3.Trim());
        ++num2;
      }
      if ((num1 & 112 /*0x70*/) > 0)
      {
        string str4 = "";
        string text = Translation.GetText("pos-DM");
        string str5 = Translation.GetText("pos-DefensiveMidfielder");
        if ((num1 & 64 /*0x40*/) > 0)
        {
          str4 += Translation.GetText("pos-R");
          str5 = $"{str5} {Translation.GetText("pos-Right")}";
        }
        if ((num1 & 16 /*0x10*/) > 0)
        {
          str4 += Translation.GetText("pos-L");
          str5 = $"{str5} {Translation.GetText("pos-Left")}";
        }
        if ((num1 & 32 /*0x20*/) > 0)
        {
          str4 += Translation.GetText("pos-C");
          str5 = $"{str5} {Translation.GetText("pos-Centre")}";
        }
        source1.Add(text);
        source3.Add(str4);
        source2.Add(str5.Trim());
        ++num2;
      }
      if ((num1 & 896) > 0)
      {
        string str6 = "";
        string text = Translation.GetText("pos-M");
        string str7 = Translation.GetText("pos-Midfielder");
        if ((num1 & 512 /*0x0200*/) > 0)
        {
          str6 += Translation.GetText("pos-R");
          str7 = $"{str7} {Translation.GetText("pos-Right")}";
        }
        if ((num1 & 128 /*0x80*/) > 0)
        {
          str6 += Translation.GetText("pos-L");
          str7 = $"{str7} {Translation.GetText("pos-Left")}";
        }
        if ((num1 & 256 /*0x0100*/) > 0)
        {
          str6 += Translation.GetText("pos-C");
          str7 = $"{str7} {Translation.GetText("pos-Centre")}";
        }
        source1.Add(text);
        source3.Add(str6);
        source2.Add(str7.Trim());
        ++num2;
      }
      if ((num1 & 7168) > 0)
      {
        string str8 = "";
        string text = Translation.GetText("pos-AM");
        string str9 = Translation.GetText("pos-AttackingMidfielder");
        if ((num1 & 4096 /*0x1000*/) > 0)
        {
          str8 += Translation.GetText("pos-R");
          str9 = $"{str9} {Translation.GetText("pos-Right")}";
        }
        if ((num1 & 1024 /*0x0400*/) > 0)
        {
          str8 += Translation.GetText("pos-L");
          str9 = $"{str9} {Translation.GetText("pos-Left")}";
        }
        if ((num1 & 2048 /*0x0800*/) > 0)
        {
          str8 += Translation.GetText("pos-C");
          str9 = $"{str9} {Translation.GetText("pos-Centre")}";
        }
        source1.Add(text);
        source3.Add(str8);
        source2.Add(str9.Trim());
        ++num2;
      }
      if ((num1 & 57344 /*0xE000*/) > 0)
      {
        string str10 = "";
        string text = Translation.GetText("pos-F");
        string str11 = Translation.GetText("pos-Forward");
        if ((num1 & 32768 /*0x8000*/) > 0)
        {
          str10 += Translation.GetText("pos-R");
          str11 = $"{str11} {Translation.GetText("pos-Right")}";
        }
        if ((num1 & 8192 /*0x2000*/) > 0)
        {
          str10 += Translation.GetText("pos-L");
          str11 = $"{str11} {Translation.GetText("pos-Left")}";
        }
        if ((num1 & 16384 /*0x4000*/) > 0)
        {
          str10 += Translation.GetText("pos-C");
          str11 = $"{str11} {Translation.GetText("pos-Centre")}";
        }
        source1.Add(text);
        source3.Add(str10);
        source2.Add(str11.Trim());
        num3 = num2 + 1;
      }
    }
    int index1 = 0;
    bool flag = false;
    while (index1 + 1 < source1.Count)
    {
      if (source3[index1] != "" && source3[index1 + 1] != "")
      {
        if (source3[index1] == source3[index1 + 1])
        {
          flag = true;
          List<string> stringList1 = source1;
          int index2 = index1;
          stringList1[index2] = $"{stringList1[index2]},{source1[index1 + 1].Trim()}";
          List<string> stringList2 = source2;
          int index3 = index1;
          stringList2[index3] = $"{stringList2[index3]}, {source2[index1 + 1].Trim()}";
        }
        else
          flag = false;
      }
      if (flag)
      {
        source1.Splice<string>(index1 + 1, 1);
        source3.Splice<string>(index1 + 1, 1);
        source2.Splice<string>(index1 + 1, 1);
      }
      else
        ++index1;
    }
    string str12 = "";
    for (int index4 = 0; index4 < source1.Count; ++index4)
    {
      if (acronym)
      {
        if (index4 > 0)
          str1 += ",";
        str1 += source2[index4];
      }
      if (index4 > 0)
        str12 += ",";
      str12 += source1[index4];
      if (source3[index4] != "")
        str12 = $"{str12}({source3[index4]})";
    }
    return str12.Replace("(", "").Replace(")", "");
  }

  public static string GetPlayerDescriptionString(int desc)
  {
    switch (desc)
    {
      case 0:
        return Translation.GetText("any");
      case 1:
        return Translation.GetText("playerdesc-keeper");
      case 2:
        return Translation.GetText("playerdesc-modernkeeper");
      case 10:
        return Translation.GetText("playerdesc-stopper");
      case 11:
        return Translation.GetText("playerdesc-generalDef");
      case 12:
        return Translation.GetText("playerdesc-ballPlayingDef");
      case 13:
        return Translation.GetText("playerdesc-fullback");
      case 14:
        return Translation.GetText("playerdesc-wingback");
      case 20:
        return Translation.GetText("playerdesc-ballWinningMid");
      case 21:
        return Translation.GetText("playerdesc-deepLyingPlaymaker");
      case 22:
        return Translation.GetText("playerdesc-boxToBoxMid");
      case 23:
        return Translation.GetText("playerdesc-generalMid");
      case 24:
        return Translation.GetText("playerdesc-playmaker");
      case 25:
        return Translation.GetText("playerdesc-wideMid");
      case 27:
        return Translation.GetText("playerdesc-winger");
      case 28:
        return Translation.GetText("playerdesc-advancedPlaymaker");
      case 29:
        return Translation.GetText("playerdesc-supportStriker");
      case 40:
        return Translation.GetText("playerdesc-targetMan");
      case 41:
        return Translation.GetText("playerdesc-finisher");
      case 42:
        return Translation.GetText("playerdesc-wideFwd");
      case 43:
        return Translation.GetText("playerdesc-deepLyingFwd");
      case 44:
        return Translation.GetText("playerdesc-generalFwd");
      default:
        return "";
    }
  }

  public static bool StringInputIsValid(string name)
  {
    return !Regex.IsMatch(name, "(?:\\uD83D(?:\\uDD73\\uFE0F?|\\uDC41(?:(?:\\uFE0F(?:\\u200D\\uD83D\\uDDE8\\uFE0F?)?|\\u200D\\uD83D\\uDDE8\\uFE0F?))?|[\\uDDE8\\uDDEF]\\uFE0F?|\\uDC4B(?:\\uD83C[\\uDFFB-\\uDFFF])?|\\uDD90(?:(?:\\uD83C[\\uDFFB-\\uDFFF]|\\uFE0F))?|[\\uDD96\\uDC4C\\uDC48\\uDC49\\uDC46\\uDD95\\uDC47\\uDC4D\\uDC4E\\uDC4A\\uDC4F\\uDE4C\\uDC50\\uDE4F\\uDC85\\uDCAA\\uDC42\\uDC43\\uDC76\\uDC66\\uDC67](?:\\uD83C[\\uDFFB-\\uDFFF])?|\\uDC71(?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2640\\u2642]\\uFE0F?))?)|\\u200D(?:[\\u2640\\u2642]\\uFE0F?)))?|\\uDC68(?:(?:\\uD83C(?:\\uDFFB(?:\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83D\\uDC68\\uD83C[\\uDFFC-\\uDFFF]|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?))?|\\uDFFC(?:\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83D\\uDC68\\uD83C[\\uDFFB\\uDFFD-\\uDFFF]|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?))?|\\uDFFD(?:\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83D\\uDC68\\uD83C[\\uDFFB\\uDFFC\\uDFFE\\uDFFF]|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?))?|\\uDFFE(?:\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83D\\uDC68\\uD83C[\\uDFFB-\\uDFFD\\uDFFF]|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?))?|\\uDFFF(?:\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83D\\uDC68\\uD83C[\\uDFFB-\\uDFFE]|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?))?)|\\u200D(?:\\uD83E[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD]|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D(?:\\uDC69\\u200D\\uD83D(?:\\uDC66(?:\\u200D\\uD83D\\uDC66)?|\\uDC67(?:\\u200D\\uD83D[\\uDC66\\uDC67])?)|\\uDC68\\u200D\\uD83D(?:\\uDC66(?:\\u200D\\uD83D\\uDC66)?|\\uDC67(?:\\u200D\\uD83D[\\uDC66\\uDC67])?)|\\uDC66(?:\\u200D\\uD83D\\uDC66)?|\\uDC67(?:\\u200D\\uD83D[\\uDC66\\uDC67])?|[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92])|\\u2708\\uFE0F?|\\u2764(?:\\uFE0F\\u200D\\uD83D(?:\\uDC8B\\u200D\\uD83D\\uDC68|\\uDC68)|\\u200D\\uD83D(?:\\uDC8B\\u200D\\uD83D\\uDC68|\\uDC68)))))?|\\uDC69(?:(?:\\uD83C(?:\\uDFFB(?:\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83D(?:\\uDC69\\uD83C[\\uDFFC-\\uDFFF]|\\uDC68\\uD83C[\\uDFFC-\\uDFFF])|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?))?|\\uDFFC(?:\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83D(?:\\uDC69\\uD83C[\\uDFFB\\uDFFD-\\uDFFF]|\\uDC68\\uD83C[\\uDFFB\\uDFFD-\\uDFFF])|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?))?|\\uDFFD(?:\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83D(?:\\uDC69\\uD83C[\\uDFFB\\uDFFC\\uDFFE\\uDFFF]|\\uDC68\\uD83C[\\uDFFB\\uDFFC\\uDFFE\\uDFFF])|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?))?|\\uDFFE(?:\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83D(?:\\uDC69\\uD83C[\\uDFFB-\\uDFFD\\uDFFF]|\\uDC68\\uD83C[\\uDFFB-\\uDFFD\\uDFFF])|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?))?|\\uDFFF(?:\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83D(?:\\uDC69\\uD83C[\\uDFFB-\\uDFFE]|\\uDC68\\uD83C[\\uDFFB-\\uDFFE])|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?))?)|\\u200D(?:\\uD83E[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD]|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D(?:\\uDC69\\u200D\\uD83D(?:\\uDC66(?:\\u200D\\uD83D\\uDC66)?|\\uDC67(?:\\u200D\\uD83D[\\uDC66\\uDC67])?)|\\uDC66(?:\\u200D\\uD83D\\uDC66)?|\\uDC67(?:\\u200D\\uD83D[\\uDC66\\uDC67])?|[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92])|\\u2708\\uFE0F?|\\u2764(?:\\uFE0F\\u200D\\uD83D(?:\\uDC8B\\u200D\\uD83D[\\uDC68\\uDC69]|[\\uDC68\\uDC69])|\\u200D\\uD83D(?:\\uDC8B\\u200D\\uD83D[\\uDC68\\uDC69]|[\\uDC68\\uDC69])))))?|[\\uDC74\\uDC75](?:\\uD83C[\\uDFFB-\\uDFFF])?|[\\uDE4D\\uDE4E\\uDE45\\uDE46\\uDC81\\uDE4B\\uDE47\\uDC6E](?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|\\uDD75(?:(?:\\uFE0F(?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?|\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|[\\uDC82\\uDC77](?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|\\uDC78(?:\\uD83C[\\uDFFB-\\uDFFF])?|\\uDC73(?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|[\\uDC72\\uDC70\\uDC7C](?:\\uD83C[\\uDFFB-\\uDFFF])?|[\\uDC86\\uDC87\\uDEB6](?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|[\\uDC83\\uDD7A](?:\\uD83C[\\uDFFB-\\uDFFF])?|\\uDD74(?:(?:\\uD83C[\\uDFFB-\\uDFFF]|\\uFE0F))?|\\uDC6F(?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?|[\\uDEA3\\uDEB4\\uDEB5](?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|[\\uDEC0\\uDECC\\uDC6D\\uDC6B\\uDC6C](?:\\uD83C[\\uDFFB-\\uDFFF])?|\\uDDE3\\uFE0F?|\\uDC15(?:\\u200D\\uD83E\\uDDBA)?|[\\uDC3F\\uDD4A\\uDD77\\uDD78\\uDDFA\\uDEE3\\uDEE4\\uDEE2\\uDEF3\\uDEE5\\uDEE9\\uDEF0\\uDECE\\uDD70\\uDD79\\uDDBC\\uDD76\\uDECD\\uDDA5\\uDDA8\\uDDB1\\uDDB2\\uDCFD\\uDD6F\\uDDDE\\uDDF3\\uDD8B\\uDD8A\\uDD8C\\uDD8D\\uDDC2\\uDDD2\\uDDD3\\uDD87\\uDDC3\\uDDC4\\uDDD1\\uDDDD\\uDEE0\\uDDE1\\uDEE1\\uDDDC\\uDECF\\uDECB\\uDD49]\\uFE0F?|[\\uDE00\\uDE03\\uDE04\\uDE01\\uDE06\\uDE05\\uDE02\\uDE42\\uDE43\\uDE09\\uDE0A\\uDE07\\uDE0D\\uDE18\\uDE17\\uDE1A\\uDE19\\uDE0B\\uDE1B-\\uDE1D\\uDE10\\uDE11\\uDE36\\uDE0F\\uDE12\\uDE44\\uDE2C\\uDE0C\\uDE14\\uDE2A\\uDE34\\uDE37\\uDE35\\uDE0E\\uDE15\\uDE1F\\uDE41\\uDE2E\\uDE2F\\uDE32\\uDE33\\uDE26-\\uDE28\\uDE30\\uDE25\\uDE22\\uDE2D\\uDE31\\uDE16\\uDE23\\uDE1E\\uDE13\\uDE29\\uDE2B\\uDE24\\uDE21\\uDE20\\uDE08\\uDC7F\\uDC80\\uDCA9\\uDC79-\\uDC7B\\uDC7D\\uDC7E\\uDE3A\\uDE38\\uDE39\\uDE3B-\\uDE3D\\uDE40\\uDE3F\\uDE3E\\uDE48-\\uDE4A\\uDC8B\\uDC8C\\uDC98\\uDC9D\\uDC96\\uDC97\\uDC93\\uDC9E\\uDC95\\uDC9F\\uDC94\\uDC9B\\uDC9A\\uDC99\\uDC9C\\uDDA4\\uDCAF\\uDCA2\\uDCA5\\uDCAB\\uDCA6\\uDCA8\\uDCA3\\uDCAC\\uDCAD\\uDCA4\\uDC40\\uDC45\\uDC44\\uDC8F\\uDC91\\uDC6A\\uDC64\\uDC65\\uDC63\\uDC35\\uDC12\\uDC36\\uDC29\\uDC3A\\uDC31\\uDC08\\uDC2F\\uDC05\\uDC06\\uDC34\\uDC0E\\uDC2E\\uDC02-\\uDC04\\uDC37\\uDC16\\uDC17\\uDC3D\\uDC0F\\uDC11\\uDC10\\uDC2A\\uDC2B\\uDC18\\uDC2D\\uDC01\\uDC00\\uDC39\\uDC30\\uDC07\\uDC3B\\uDC28\\uDC3C\\uDC3E\\uDC14\\uDC13\\uDC23-\\uDC27\\uDC38\\uDC0A\\uDC22\\uDC0D\\uDC32\\uDC09\\uDC33\\uDC0B\\uDC2C\\uDC1F-\\uDC21\\uDC19\\uDC1A\\uDC0C\\uDC1B-\\uDC1E\\uDC90\\uDCAE\\uDD2A\\uDDFE\\uDDFB\\uDC92\\uDDFC\\uDDFD\\uDD4C\\uDED5\\uDD4D\\uDD4B\\uDC88\\uDE82-\\uDE8A\\uDE9D\\uDE9E\\uDE8B-\\uDE8E\\uDE90-\\uDE9C\\uDEF5\\uDEFA\\uDEB2\\uDEF4\\uDEF9\\uDE8F\\uDEA8\\uDEA5\\uDEA6\\uDED1\\uDEA7\\uDEF6\\uDEA4\\uDEA2\\uDEEB\\uDEEC\\uDCBA\\uDE81\\uDE9F-\\uDEA1\\uDE80\\uDEF8\\uDD5B\\uDD67\\uDD50\\uDD5C\\uDD51\\uDD5D\\uDD52\\uDD5E\\uDD53\\uDD5F\\uDD54\\uDD60\\uDD55\\uDD61\\uDD56\\uDD62\\uDD57\\uDD63\\uDD58\\uDD64\\uDD59\\uDD65\\uDD5A\\uDD66\\uDD25\\uDCA7\\uDEF7\\uDD2E\\uDC53-\\uDC62\\uDC51\\uDC52\\uDCFF\\uDC84\\uDC8D\\uDC8E\\uDD07-\\uDD0A\\uDCE2\\uDCE3\\uDCEF\\uDD14\\uDD15\\uDCFB\\uDCF1\\uDCF2\\uDCDE-\\uDCE0\\uDD0B\\uDD0C\\uDCBB\\uDCBD-\\uDCC0\\uDCFA\\uDCF7-\\uDCF9\\uDCFC\\uDD0D\\uDD0E\\uDCA1\\uDD26\\uDCD4-\\uDCDA\\uDCD3\\uDCD2\\uDCC3\\uDCDC\\uDCC4\\uDCF0\\uDCD1\\uDD16\\uDCB0\\uDCB4-\\uDCB8\\uDCB3\\uDCB9\\uDCB1\\uDCB2\\uDCE7-\\uDCE9\\uDCE4-\\uDCE6\\uDCEB\\uDCEA\\uDCEC-\\uDCEE\\uDCDD\\uDCBC\\uDCC1\\uDCC2\\uDCC5-\\uDCD0\\uDD12\\uDD13\\uDD0F-\\uDD11\\uDD28\\uDD2B\\uDD27\\uDD29\\uDD17\\uDD2C\\uDD2D\\uDCE1\\uDC89\\uDC8A\\uDEAA\\uDEBD\\uDEBF\\uDEC1\\uDED2\\uDEAC\\uDDFF\\uDEAE\\uDEB0\\uDEB9-\\uDEBC\\uDEBE\\uDEC2-\\uDEC5\\uDEB8\\uDEAB\\uDEB3\\uDEAD\\uDEAF\\uDEB1\\uDEB7\\uDCF5\\uDD1E\\uDD03\\uDD04\\uDD19-\\uDD1D\\uDED0\\uDD4E\\uDD2F\\uDD00-\\uDD02\\uDD3C\\uDD3D\\uDD05\\uDD06\\uDCF6\\uDCF3\\uDCF4\\uDD31\\uDCDB\\uDD30\\uDD1F-\\uDD24\\uDD34\\uDFE0-\\uDFE2\\uDD35\\uDFE3-\\uDFE5\\uDFE7-\\uDFE9\\uDFE6\\uDFEA\\uDFEB\\uDD36-\\uDD3B\\uDCA0\\uDD18\\uDD33\\uDD32\\uDEA9])|\\uD83E(?:[\\uDD1A\\uDD0F\\uDD1E\\uDD1F\\uDD18\\uDD19\\uDD1B\\uDD1C\\uDD32\\uDD33\\uDDB5\\uDDB6\\uDDBB\\uDDD2](?:\\uD83C[\\uDFFB-\\uDFFF])?|\\uDDD1(?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83E\\uDDD1\\uD83C[\\uDFFB-\\uDFFF]|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?))?)|\\u200D(?:\\uD83E(?:\\uDD1D\\u200D\\uD83E\\uDDD1|[\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDDAF\\uDDBC\\uDDBD])|\\u2695\\uFE0F?|\\uD83C[\\uDF93\\uDFEB\\uDF3E\\uDF73\\uDFED\\uDFA4\\uDFA8]|\\u2696\\uFE0F?|\\uD83D[\\uDD27\\uDCBC\\uDD2C\\uDCBB\\uDE80\\uDE92]|\\u2708\\uFE0F?)))?|[\\uDDD4\\uDDD3](?:\\uD83C[\\uDFFB-\\uDFFF])?|[\\uDDCF\\uDD26\\uDD37](?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|[\\uDD34\\uDDD5\\uDD35\\uDD30\\uDD31\\uDD36](?:\\uD83C[\\uDFFB-\\uDFFF])?|[\\uDDB8\\uDDB9\\uDDD9-\\uDDDD](?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|[\\uDDDE\\uDDDF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?|[\\uDDCD\\uDDCE\\uDDD6\\uDDD7\\uDD38](?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|\\uDD3C(?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?|[\\uDD3D\\uDD3E\\uDD39\\uDDD8](?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|[\\uDD23\\uDD70\\uDD29\\uDD2A\\uDD11\\uDD17\\uDD2D\\uDD2B\\uDD14\\uDD10\\uDD28\\uDD25\\uDD24\\uDD12\\uDD15\\uDD22\\uDD2E\\uDD27\\uDD75\\uDD76\\uDD74\\uDD2F\\uDD20\\uDD73\\uDD13\\uDDD0\\uDD7A\\uDD71\\uDD2C\\uDD21\\uDD16\\uDDE1\\uDD0E\\uDD0D\\uDD1D\\uDDBE\\uDDBF\\uDDE0\\uDDB7\\uDDB4\\uDD3A\\uDDB0\\uDDB1\\uDDB3\\uDDB2\\uDD8D\\uDDA7\\uDDAE\\uDD8A\\uDD9D\\uDD81\\uDD84\\uDD93\\uDD8C\\uDD99\\uDD92\\uDD8F\\uDD9B\\uDD94\\uDD87\\uDDA5\\uDDA6\\uDDA8\\uDD98\\uDDA1\\uDD83\\uDD85\\uDD86\\uDDA2\\uDD89\\uDDA9\\uDD9A\\uDD9C\\uDD8E\\uDD95\\uDD96\\uDD88\\uDD8B\\uDD97\\uDD82\\uDD9F\\uDDA0\\uDD40\\uDD6D\\uDD5D\\uDD65\\uDD51\\uDD54\\uDD55\\uDD52\\uDD6C\\uDD66\\uDDC4\\uDDC5\\uDD5C\\uDD50\\uDD56\\uDD68\\uDD6F\\uDD5E\\uDDC7\\uDDC0\\uDD69\\uDD53\\uDD6A\\uDD59\\uDDC6\\uDD5A\\uDD58\\uDD63\\uDD57\\uDDC8\\uDDC2\\uDD6B\\uDD6E\\uDD5F-\\uDD61\\uDD80\\uDD9E\\uDD90\\uDD91\\uDDAA\\uDDC1\\uDD67\\uDD5B\\uDD42\\uDD43\\uDD64\\uDDC3\\uDDC9\\uDDCA\\uDD62\\uDD44\\uDDED\\uDDF1\\uDDBD\\uDDBC\\uDE82\\uDDF3\\uDE90\\uDDE8\\uDDE7\\uDD47-\\uDD49\\uDD4E\\uDD4F\\uDD4D\\uDD4A\\uDD4B\\uDD45\\uDD3F\\uDD4C\\uDE80\\uDE81\\uDDFF\\uDDE9\\uDDF8\\uDDF5\\uDDF6\\uDD7D\\uDD7C\\uDDBA\\uDDE3-\\uDDE6\\uDD7B\\uDE71-\\uDE73\\uDD7E\\uDD7F\\uDE70\\uDDE2\\uDE95\\uDD41\\uDDEE\\uDE94\\uDDFE\\uDE93\\uDDAF\\uDDF0\\uDDF2\\uDDEA-\\uDDEC\\uDE78-\\uDE7A\\uDE91\\uDE92\\uDDF4\\uDDF7\\uDDF9-\\uDDFD\\uDDEF])|[\\u263A\\u2639\\u2620\\u2763\\u2764]\\uFE0F?|\\u270B(?:\\uD83C[\\uDFFB-\\uDFFF])?|[\\u270C\\u261D](?:(?:\\uD83C[\\uDFFB-\\uDFFF]|\\uFE0F))?|\\u270A(?:\\uD83C[\\uDFFB-\\uDFFF])?|\\u270D(?:(?:\\uD83C[\\uDFFB-\\uDFFF]|\\uFE0F))?|\\uD83C(?:\\uDF85(?:\\uD83C[\\uDFFB-\\uDFFF])?|\\uDFC3(?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|[\\uDFC7\\uDFC2](?:\\uD83C[\\uDFFB-\\uDFFF])?|\\uDFCC(?:(?:\\uFE0F(?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?|\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|[\\uDFC4\\uDFCA](?:(?:\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|\\uDFCB(?:(?:\\uFE0F(?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?|\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|[\\uDFF5\\uDF36\\uDF7D\\uDFD4-\\uDFD6\\uDFDC-\\uDFDF\\uDFDB\\uDFD7\\uDFD8\\uDFDA\\uDFD9\\uDFCE\\uDFCD\\uDF21\\uDF24-\\uDF2C\\uDF97\\uDF9F\\uDF96\\uDF99-\\uDF9B\\uDF9E\\uDFF7\\uDD70\\uDD71\\uDD7E\\uDD7F\\uDE02\\uDE37]\\uFE0F?|\\uDFF4(?:(?:\\u200D\\u2620\\uFE0F?|\\uDB40\\uDC67\\uDB40\\uDC62\\uDB40(?:\\uDC65\\uDB40\\uDC6E\\uDB40\\uDC67\\uDB40\\uDC7F|\\uDC73\\uDB40\\uDC63\\uDB40\\uDC74\\uDB40\\uDC7F|\\uDC77\\uDB40\\uDC6C\\uDB40\\uDC73\\uDB40\\uDC7F)))?|\\uDFF3(?:(?:\\uFE0F(?:\\u200D\\uD83C\\uDF08)?|\\u200D\\uD83C\\uDF08))?|\\uDDE6\\uD83C[\\uDDE8-\\uDDEC\\uDDEE\\uDDF1\\uDDF2\\uDDF4\\uDDF6-\\uDDFA\\uDDFC\\uDDFD\\uDDFF]|\\uDDE7\\uD83C[\\uDDE6\\uDDE7\\uDDE9-\\uDDEF\\uDDF1-\\uDDF4\\uDDF6-\\uDDF9\\uDDFB\\uDDFC\\uDDFE\\uDDFF]|\\uDDE8\\uD83C[\\uDDE6\\uDDE8\\uDDE9\\uDDEB-\\uDDEE\\uDDF0-\\uDDF5\\uDDF7\\uDDFA-\\uDDFF]|\\uDDE9\\uD83C[\\uDDEA\\uDDEC\\uDDEF\\uDDF0\\uDDF2\\uDDF4\\uDDFF]|\\uDDEA\\uD83C[\\uDDE6\\uDDE8\\uDDEA\\uDDEC\\uDDED\\uDDF7-\\uDDFA]|\\uDDEB\\uD83C[\\uDDEE-\\uDDF0\\uDDF2\\uDDF4\\uDDF7]|\\uDDEC\\uD83C[\\uDDE6\\uDDE7\\uDDE9-\\uDDEE\\uDDF1-\\uDDF3\\uDDF5-\\uDDFA\\uDDFC\\uDDFE]|\\uDDED\\uD83C[\\uDDF0\\uDDF2\\uDDF3\\uDDF7\\uDDF9\\uDDFA]|\\uDDEE\\uD83C[\\uDDE8-\\uDDEA\\uDDF1-\\uDDF4\\uDDF6-\\uDDF9]|\\uDDEF\\uD83C[\\uDDEA\\uDDF2\\uDDF4\\uDDF5]|\\uDDF0\\uD83C[\\uDDEA\\uDDEC-\\uDDEE\\uDDF2\\uDDF3\\uDDF5\\uDDF7\\uDDFC\\uDDFE\\uDDFF]|\\uDDF1\\uD83C[\\uDDE6-\\uDDE8\\uDDEE\\uDDF0\\uDDF7-\\uDDFB\\uDDFE]|\\uDDF2\\uD83C[\\uDDE6\\uDDE8-\\uDDED\\uDDF0-\\uDDFF]|\\uDDF3\\uD83C[\\uDDE6\\uDDE8\\uDDEA-\\uDDEC\\uDDEE\\uDDF1\\uDDF4\\uDDF5\\uDDF7\\uDDFA\\uDDFF]|\\uDDF4\\uD83C\\uDDF2|\\uDDF5\\uD83C[\\uDDE6\\uDDEA-\\uDDED\\uDDF0-\\uDDF3\\uDDF7-\\uDDF9\\uDDFC\\uDDFE]|\\uDDF6\\uD83C\\uDDE6|\\uDDF7\\uD83C[\\uDDEA\\uDDF4\\uDDF8\\uDDFA\\uDDFC]|\\uDDF8\\uD83C[\\uDDE6-\\uDDEA\\uDDEC-\\uDDF4\\uDDF7-\\uDDF9\\uDDFB\\uDDFD-\\uDDFF]|\\uDDF9\\uD83C[\\uDDE6\\uDDE8\\uDDE9\\uDDEB-\\uDDED\\uDDEF-\\uDDF4\\uDDF7\\uDDF9\\uDDFB\\uDDFC\\uDDFF]|\\uDDFA\\uD83C[\\uDDE6\\uDDEC\\uDDF2\\uDDF3\\uDDF8\\uDDFE\\uDDFF]|\\uDDFB\\uD83C[\\uDDE6\\uDDE8\\uDDEA\\uDDEC\\uDDEE\\uDDF3\\uDDFA]|\\uDDFC\\uD83C[\\uDDEB\\uDDF8]|\\uDDFD\\uD83C\\uDDF0|\\uDDFE\\uD83C[\\uDDEA\\uDDF9]|\\uDDFF\\uD83C[\\uDDE6\\uDDF2\\uDDFC]|[\\uDFFB-\\uDFFF\\uDF38-\\uDF3C\\uDF37\\uDF31-\\uDF35\\uDF3E-\\uDF43\\uDF47-\\uDF53\\uDF45\\uDF46\\uDF3D\\uDF44\\uDF30\\uDF5E\\uDF56\\uDF57\\uDF54\\uDF5F\\uDF55\\uDF2D-\\uDF2F\\uDF73\\uDF72\\uDF7F\\uDF71\\uDF58-\\uDF5D\\uDF60\\uDF62-\\uDF65\\uDF61\\uDF66-\\uDF6A\\uDF82\\uDF70\\uDF6B-\\uDF6F\\uDF7C\\uDF75\\uDF76\\uDF7E\\uDF77-\\uDF7B\\uDF74\\uDFFA\\uDF0D-\\uDF10\\uDF0B\\uDFE0-\\uDFE6\\uDFE8-\\uDFED\\uDFEF\\uDFF0\\uDF01\\uDF03-\\uDF07\\uDF09\\uDFA0-\\uDFA2\\uDFAA\\uDF11-\\uDF20\\uDF0C\\uDF00\\uDF08\\uDF02\\uDF0A\\uDF83\\uDF84\\uDF86-\\uDF8B\\uDF8D-\\uDF91\\uDF80\\uDF81\\uDFAB\\uDFC6\\uDFC5\\uDFC0\\uDFD0\\uDFC8\\uDFC9\\uDFBE\\uDFB3\\uDFCF\\uDFD1-\\uDFD3\\uDFF8\\uDFA3\\uDFBD\\uDFBF\\uDFAF\\uDFB1\\uDFAE\\uDFB0\\uDFB2\\uDCCF\\uDC04\\uDFB4\\uDFAD\\uDFA8\\uDF92\\uDFA9\\uDF93\\uDFBC\\uDFB5\\uDFB6\\uDFA4\\uDFA7\\uDFB7-\\uDFBB\\uDFA5\\uDFAC\\uDFEE\\uDFF9\\uDFE7\\uDFA6\\uDD8E\\uDD91-\\uDD9A\\uDE01\\uDE36\\uDE2F\\uDE50\\uDE39\\uDE1A\\uDE32\\uDE51\\uDE38\\uDE34\\uDE33\\uDE3A\\uDE35\\uDFC1\\uDF8C])|\\u26F7\\uFE0F?|\\u26F9(?:(?:\\uFE0F(?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?|\\uD83C(?:[\\uDFFB-\\uDFFF](?:\\u200D(?:[\\u2642\\u2640]\\uFE0F?))?)|\\u200D(?:[\\u2642\\u2640]\\uFE0F?)))?|[\\u2618\\u26F0\\u26E9\\u2668\\u26F4\\u2708\\u23F1\\u23F2\\u2600\\u2601\\u26C8\\u2602\\u26F1\\u2744\\u2603\\u2604\\u26F8\\u2660\\u2665\\u2666\\u2663\\u265F\\u26D1\\u260E\\u2328\\u2709\\u270F\\u2712\\u2702\\u26CF\\u2692\\u2694\\u2699\\u2696\\u26D3\\u2697\\u26B0\\u26B1\\u26A0\\u2622\\u2623\\u2B06\\u2197\\u27A1\\u2198\\u2B07\\u2199\\u2B05\\u2196\\u2195\\u2194\\u21A9\\u21AA\\u2934\\u2935\\u269B\\u2721\\u2638\\u262F\\u271D\\u2626\\u262A\\u262E\\u25B6\\u23ED\\u23EF\\u25C0\\u23EE\\u23F8-\\u23FA\\u23CF\\u2640\\u2642\\u2695\\u267E\\u267B\\u269C\\u2611\\u2714\\u2716\\u303D\\u2733\\u2734\\u2747\\u203C\\u2049\\u3030\\u00A9\\u00AE\\u2122]\\uFE0F?|[\\u0023\\u002A\\u0030-\\u0039](?:\\uFE0F\\u20E3|\\u20E3)|[\\u2139\\u24C2\\u3297\\u3299\\u25FC\\u25FB\\u25AA\\u25AB]\\uFE0F?|[\\u2615\\u26EA\\u26F2\\u26FA\\u26FD\\u2693\\u26F5\\u231B\\u23F3\\u231A\\u23F0\\u2B50\\u26C5\\u2614\\u26A1\\u26C4\\u2728\\u26BD\\u26BE\\u26F3\\u267F\\u26D4\\u2648-\\u2653\\u26CE\\u23E9-\\u23EC\\u2B55\\u2705\\u274C\\u274E\\u2795-\\u2797\\u27B0\\u27BF\\u2753-\\u2755\\u2757\\u26AB\\u26AA\\u2B1B\\u2B1C\\u25FE\\u25FD])");
  }

  public static bool IsValidEmail(string inputText)
  {
    return Regex.IsMatch(inputText, "([a-zA-Z0-9]{1,20})[@]([a-zA-Z0-9]{2,30})[.]([a-zA-Z0-9]{2,10})");
  }

  public static float GetFinanceStarRating(int rating)
  {
    if (rating >= 50000 && rating < 150000)
      return 1.5f;
    if (rating >= 150000 && rating < 250000)
      return 2f;
    if (rating >= 250000 && rating < 500000)
      return 2.5f;
    if (rating >= 500000 && rating < 1500000)
      return 3f;
    if (rating >= 1000000 && rating < 2000000)
      return 3.5f;
    if (rating >= 2000000 && rating < 3000000)
      return 4f;
    if (rating >= 3000000 && rating < 4000000)
      return 4.5f;
    if (rating >= 4000000 && rating < 5000000)
      return 5f;
    if (rating >= 5000000 && rating < 6000000)
      return 5.5f;
    if (rating >= 6000000 && rating < 8000000)
      return 6f;
    if (rating >= 8000000 && rating < 10000000)
      return 6.5f;
    if (rating >= 10000000 && rating < 20000000)
      return 7f;
    if (rating >= 20000000 && rating < 30000000)
      return 7.5f;
    if (rating >= 30000000 && rating < 40000000)
      return 8f;
    if (rating >= 40000000 && rating < 50000000)
      return 8.5f;
    if (rating >= 50000000 && rating < 55000000)
      return 9f;
    if (rating >= 55000000 && rating < 60000000)
      return 9.5f;
    return rating >= 60000000 ? 10f : 1f;
  }

  public static double calculateClubStarRatingNumber(int clubRating)
  {
    if (clubRating >= 32 /*0x20*/ && clubRating < 35)
      return 1.5;
    if (clubRating >= 35 && clubRating < 38)
      return 2.0;
    if (clubRating >= 38 && clubRating < 41)
      return 2.5;
    if (clubRating >= 41 && clubRating < 44)
      return 3.0;
    if (clubRating >= 44 && clubRating < 47)
      return 3.5;
    if (clubRating >= 47 && clubRating < 50)
      return 4.0;
    if (clubRating >= 50 && clubRating < 54)
      return 4.5;
    if (clubRating >= 54 && clubRating < 58)
      return 5.0;
    if (clubRating >= 58 && clubRating < 62)
      return 5.5;
    if (clubRating >= 62 && clubRating < 66)
      return 6.0;
    if (clubRating >= 66 && clubRating < 70)
      return 6.5;
    if (clubRating >= 70 && clubRating < 74)
      return 7.0;
    if (clubRating >= 74 && clubRating < 78)
      return 7.5;
    if (clubRating >= 78 && clubRating < 82)
      return 8.0;
    if (clubRating >= 82 && clubRating < 86)
      return 8.5;
    if (clubRating >= 86 && clubRating < 90)
      return 9.0;
    if (clubRating >= 90 && clubRating < 94)
      return 9.5;
    return clubRating >= 94 ? 10.0 : 1.0;
  }

  public static string TemplateReplace(
    string originalString,
    Dictionary<string, string> replacements)
  {
    foreach (KeyValuePair<string, string> replacement in replacements)
      originalString = originalString.Replace($"{{{replacement.Key}}}", replacement.Value);
    return originalString;
  }

  public static List<int> CreateRangedList(int count) => Enumerable.Range(0, count).ToList<int>();

  public static List<byte> CreateRangedList(byte count)
  {
    List<byte> rangedList = new List<byte>();
    for (byte index = 0; (int) index < (int) count; ++index)
      rangedList.Add(index);
    return rangedList;
  }

  public static List<byte> CreateShuffledRangedList(byte count)
  {
    List<byte> list = new List<byte>();
    for (byte index = 0; (int) index < (int) count; ++index)
      list.Add(index);
    list.Shuffle<byte>();
    return list;
  }

  public static string GetLocale()
  {
    string locale = "en-EN";
    if ((UnityEngine.Object) App.instance != (UnityEngine.Object) null)
      locale = App.instance.CustomerLang.Replace("_", "-");
    if (locale == "en-EN")
      locale = "en-GB";
    return locale;
  }

  public static byte[] GetPenScore(int rand0to100, bool awayWon)
  {
    byte[] penScore = new byte[2]{ (byte) 5, (byte) 4 };
    if (rand0to100 < 2)
      penScore = new byte[2]{ (byte) 3, (byte) 0 };
    else if (rand0to100 < 9)
      penScore = new byte[2]{ (byte) 3, (byte) 1 };
    else if (rand0to100 < 20)
      penScore = new byte[2]{ (byte) 4, (byte) 1 };
    else if (rand0to100 < 34)
      penScore = new byte[2]{ (byte) 4, (byte) 2 };
    else if (rand0to100 < 47)
      penScore = new byte[2]{ (byte) 4, (byte) 3 };
    else if (rand0to100 < 66)
      penScore = new byte[2]{ (byte) 5, (byte) 3 };
    else if (rand0to100 < 89)
      penScore = new byte[2]{ (byte) 5, (byte) 4 };
    else if (rand0to100 < 100)
      penScore = new byte[2]{ (byte) 6, (byte) 5 };
    if (awayWon)
    {
      if ((int) penScore[0] > (int) penScore[1])
      {
        byte num = penScore[1];
        penScore[1] = penScore[0];
        penScore[0] = num;
      }
    }
    else if ((int) penScore[1] > (int) penScore[0])
    {
      byte num = penScore[1];
      penScore[1] = penScore[0];
      penScore[0] = num;
    }
    return penScore;
  }

  public static string GetFixtureDetailsString(Fixture fix)
  {
    string fixtureDetailsString = "";
    if (fix != (Fixture) null)
    {
      switch (fix.competitiontype)
      {
        case eCompetitionType.League:
          fixtureDetailsString = $"League - {Game.instance.g_LeagueData[(eLeagueDataId) fix.CompetitionID].Name} - ";
          break;
        case eCompetitionType.Cup:
          fixtureDetailsString = "Cup - ";
          break;
        case eCompetitionType.Friendly:
          fixtureDetailsString = "Friendly - ";
          break;
        case eCompetitionType.PreSeasonComp:
          fixtureDetailsString = "Pre-season Competition - ";
          break;
      }
      string str;
      if (fix.IsPlayed)
        str = $"{fixtureDetailsString}{Club.GetName(fix.HomeTeamID)} {fix.homeScore.ToString()}-{fix.awayScore.ToString()} {Club.GetName(fix.AwayTeamID)}";
      else
        str = $"{fixtureDetailsString}{Club.GetName(fix.HomeTeamID)} v {Club.GetName(fix.AwayTeamID)} (Unplayed)";
      fixtureDetailsString = $"{str} - {fix.Time.ToString()}";
    }
    return fixtureDetailsString;
  }

  public static string GetCompetitionTypeName(eCompetitionType compType)
  {
    string competitionTypeName;
    switch (compType)
    {
      case eCompetitionType.League:
        competitionTypeName = Translation.GetText("league");
        break;
      case eCompetitionType.Cup:
        competitionTypeName = Translation.GetText("cup");
        break;
      case eCompetitionType.Continental:
        competitionTypeName = Translation.GetText("continental");
        break;
      case eCompetitionType.Friendly:
        competitionTypeName = Translation.GetText("friendly");
        break;
      default:
        competitionTypeName = "UNKNOWN";
        break;
    }
    return competitionTypeName;
  }

  public static void SortGroupTables(CupGroup group)
  {
    int numClubs = group.NumClubs;
    for (int index1 = 0; index1 < numClubs; ++index1)
    {
      for (int index2 = 0; index2 < numClubs - 1; ++index2)
      {
        if (Helpers.sortLeagueTableHelper(group, index2 + 1, index2))
        {
          List<byte> clubIndex1 = group.ClubIndex;
          int index3 = index2 + 1;
          List<byte> clubIndex2 = group.ClubIndex;
          int num1 = index2;
          byte num2 = group.ClubIndex[index2];
          byte num3 = group.ClubIndex[index2 + 1];
          byte num4;
          clubIndex1[index3] = num4 = num2;
          int index4 = num1;
          int num5;
          num4 = (byte) (num5 = (int) num3);
          clubIndex2[index4] = (byte) num5;
        }
      }
    }
  }

  private static bool sortLeagueTableHelper(CupGroup league, int a, int b)
  {
    int index1 = (int) league.ClubIndex[a];
    int index2 = (int) league.ClubIndex[b];
    int num1 = (int) league.GamesWon[index1] * 3 + (int) league.GamesDrawn[index1];
    int num2 = (int) league.GamesWon[index2] * 3 + (int) league.GamesDrawn[index2];
    if (num1 != num2)
      return num2 - num1 < 0;
    int num3 = (int) league.GoalsFor[index1] - (int) league.GoalsAgainst[index1];
    int num4 = (int) league.GoalsFor[index2] - (int) league.GoalsAgainst[index2];
    if (num3 != num4)
      return num4 - num3 < 0;
    if ((int) league.GoalsFor[index1] != (int) league.GoalsFor[index2])
      return (int) league.GoalsFor[index2] - (int) league.GoalsFor[index1] < 0;
    return Club.GetName(league.TeamIDs[index1]).CompareTo(Club.GetName(league.TeamIDs[index2])) >= 0;
  }

  public static string GetCompetitionName(eCompetitionType compType, CompetitionID compId)
  {
    switch (compType)
    {
      case eCompetitionType.InternationalFriendly:
      case eCompetitionType.Friendly:
        return Translation.GetText("friendly");
      case eCompetitionType.International:
        return Competition.GetName(compId);
      case eCompetitionType.League:
        if (compId == CompetitionID.None)
          compId = (CompetitionID) Club.GetLeagueDataId(Game.instance.CurrentManagedClubId);
        return LeagueData.GetName((eLeagueDataId) compId);
      case eCompetitionType.Cup:
        return CupData.GetName((int) compId);
      case eCompetitionType.Continental:
        if (compId == CompetitionID.None)
          compId = Competition.GetCompetitionForClub(Game.instance.CurrentManagedClubId);
        return Competition.GetName(compId);
      case eCompetitionType.WorldCup:
        return Translation.GetText("world-cup-name");
      case eCompetitionType.PromotionPlayoff:
        return $"{LeagueData.GetName((eLeagueDataId) compId)} {Translation.GetText("promotion-playoff")}";
      case eCompetitionType.RelegationPlayoff:
        return $"{LeagueData.GetName((eLeagueDataId) compId)} {Translation.GetText("relegation-playoff")}";
      case eCompetitionType.PreSeasonComp:
        return Translation.GetText("pre-season-comp");
      default:
        return string.Empty;
    }
  }

  public static DateTime GetDateFromWeekNum(
    int weekendNum,
    CountryAssociationID assocID,
    bool UseMidweek,
    DayOfWeek dayOfWeek = DayOfWeek.Wednesday)
  {
    DateTime dateFromWeekNum = Game.instance.g_association[assocID].GetSeasonStartDate(Game.instance.g_season.SeasonID).AddDays(21.0).AddHours(15.0);
    if (UseMidweek)
    {
      do
      {
        dateFromWeekNum = dateFromWeekNum.AddDays(1.0);
      }
      while (dateFromWeekNum.DayOfWeek != dayOfWeek);
      dateFromWeekNum = new DateTime(dateFromWeekNum.Year, dateFromWeekNum.Month, dateFromWeekNum.Day, 20, 0, 0);
    }
    if (weekendNum >= 1)
    {
      for (int index = 1; index < weekendNum; ++index)
        dateFromWeekNum = dateFromWeekNum.AddDays(7.0);
    }
    else
    {
      for (int index = weekendNum; index < 1; ++index)
        dateFromWeekNum = dateFromWeekNum.AddDays(-7.0);
    }
    return dateFromWeekNum;
  }

  public static string ObjectStringify(int[,] obj)
  {
    int length1 = obj.GetLength(0);
    int length2 = obj.GetLength(1);
    string str1 = "[ ";
    for (int index1 = 0; index1 < length1; ++index1)
    {
      if (index1 > 0)
        str1 += ", ";
      string str2 = $"{str1}{index1.ToString()}: [ ";
      for (int index2 = 0; index2 < length2; ++index2)
      {
        if (index2 > 0)
          str2 += ", ";
        str2 = $"{str2}{index2.ToString()}: {obj[index1, index2].ToString()}";
      }
      str1 = str2 + " ]";
    }
    return str1 + " ]";
  }

  public static T[,] Initialize2DArray<T>(int length, int length2) where T : new()
  {
    T[,] objArray = new T[length, length2];
    for (int index1 = 0; index1 < length; ++index1)
    {
      for (int index2 = 0; index2 < length2; ++index2)
        objArray[index1, index2] = new T();
    }
    return objArray;
  }

  public static int GetManagerLevelCashReward(int newManagerLevel, int clubReputation)
  {
    return (int) Math.Round((double) (newManagerLevel * 10000) * ((double) (5 * clubReputation) * ((double) clubReputation / 20.0)));
  }

  public static string GetLinkText(string text, Helpers.LinkTextType dataType, int dataID)
  {
    return Helpers.GetLinkText(text, dataType, dataID.ToString());
  }

  public static string GetLinkText(string text, Helpers.LinkTextType dataType, string data) => text;

  public static char GetCupGroupLetter(int groupNum) => "ABCDEFGHIJKLMNOPQRSTUVWXYZ"[groupNum];

  public static string GetInternationalCupRoundText(int currentRound)
  {
    switch (currentRound)
    {
      case 0:
        return Translation.TemplateReplace(Translation.GetText("competition-round-sixteen"), new Dictionary<string, string>()
        {
          {
            "number",
            "16"
          }
        });
      case 1:
        return Translation.GetText("competition-round-Quarter");
      case 2:
        return Translation.GetText("competition-round-Semi");
      case 3:
        return Translation.GetText("knockout-page-third-place-playoff");
      case 4:
        return Translation.GetText("competition-round-Final");
      default:
        return "";
    }
  }

  public static string RemoveDiacritics(string text)
  {
    string str = text.Normalize(NormalizationForm.FormD);
    StringBuilder stringBuilder = new StringBuilder();
    foreach (char ch in str)
    {
      switch (CharUnicodeInfo.GetUnicodeCategory(ch))
      {
        case UnicodeCategory.NonSpacingMark:
        case UnicodeCategory.SpaceSeparator:
          continue;
        default:
          stringBuilder.Append(ch);
          continue;
      }
    }
    return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
  }

  public static List<short> GetAllCupClubs(Cup cup)
  {
    List<short> allCupClubs = new List<short>();
    for (int index1 = 0; index1 < cup.Turn.Count; ++index1)
    {
      for (int index2 = 0; index2 < cup.Turn[index1].Fixture.Count; ++index2)
      {
        if (!allCupClubs.Contains(cup.Turn[index1].Fixture[index2].HomeTeamID))
          allCupClubs.Add(cup.Turn[index1].Fixture[index2].HomeTeamID);
        if (!allCupClubs.Contains(cup.Turn[index1].Fixture[index2].AwayTeamID))
          allCupClubs.Add(cup.Turn[index1].Fixture[index2].AwayTeamID);
      }
    }
    return allCupClubs;
  }

  public static List<short> GetAllContinentalClubs(Competition comp)
  {
    List<short> continentalClubs = new List<short>();
    if (comp.Qualifiers.Turn.Count > 0 && comp.Qualifiers.Turn[0] != null)
    {
      foreach (Fixture fixture in comp.Qualifiers.Turn[0].Fixture)
      {
        continentalClubs.Add(fixture.HomeTeamID);
        continentalClubs.Add(fixture.AwayTeamID);
      }
    }
    if (comp.Qualifiers.Turn.Count > 2 && comp.Qualifiers.Turn[2] != null)
    {
      foreach (Fixture fixture in comp.Qualifiers.Turn[2].Fixture)
      {
        if (!continentalClubs.Contains(fixture.HomeTeamID))
          continentalClubs.Add(fixture.HomeTeamID);
        if (!continentalClubs.Contains(fixture.AwayTeamID))
          continentalClubs.Add(fixture.AwayTeamID);
      }
    }
    if (comp.Groups.Count > 0)
    {
      foreach (CupGroup group in comp.Groups)
      {
        if (!continentalClubs.Contains(group.TeamIDs[0]))
          continentalClubs.Add(group.TeamIDs[0]);
        if (!continentalClubs.Contains(group.TeamIDs[1]))
          continentalClubs.Add(group.TeamIDs[1]);
        if (!continentalClubs.Contains(group.TeamIDs[2]))
          continentalClubs.Add(group.TeamIDs[2]);
        if (!continentalClubs.Contains(group.TeamIDs[3]))
          continentalClubs.Add(group.TeamIDs[3]);
      }
    }
    if (comp.LeaguePhase.Teams.Count > 0)
    {
      foreach (short team in comp.LeaguePhase.Teams)
      {
        if (!continentalClubs.Contains(team))
          continentalClubs.Add(team);
      }
    }
    return continentalClubs;
  }

  public static HashSet<short> GetAllInternationalTeams(Competition comp)
  {
    HashSet<short> internationalTeams = new HashSet<short>();
    if (comp.Qualifiers.Turn.Count > 0 && comp.Qualifiers.Turn[0] != null)
    {
      foreach (Fixture fixture in comp.Qualifiers.Turn[0].Fixture)
      {
        internationalTeams.Add(fixture.HomeTeamID);
        internationalTeams.Add(fixture.AwayTeamID);
      }
    }
    if (comp.Qualifiers.Turn.Count > 2 && comp.Qualifiers.Turn[2] != null)
    {
      foreach (Fixture fixture in comp.Qualifiers.Turn[2].Fixture)
      {
        internationalTeams.Add(fixture.HomeTeamID);
        internationalTeams.Add(fixture.AwayTeamID);
      }
    }
    if (comp.Groups.Count > 0)
    {
      foreach (CupGroup group in comp.Groups)
      {
        internationalTeams.Add(group.TeamIDs[0]);
        internationalTeams.Add(group.TeamIDs[1]);
        internationalTeams.Add(group.TeamIDs[2]);
        internationalTeams.Add(group.TeamIDs[3]);
      }
    }
    return internationalTeams;
  }

  public static string getFormationPositionName(ME.Data.FormationPosData formationValues)
  {
    return Tactics.formationPositionNames[formationValues.pos[1], formationValues.pos[0]];
  }

  public static string GetOrdinalString(int num, bool isDate = false)
  {
    int num1 = num % 10;
    string str;
    if (Math.Floor((double) num / 10.0) % 10.0 == 1.0)
    {
      str = "th";
    }
    else
    {
      switch (num1)
      {
        case 1:
          str = "st";
          break;
        case 2:
          str = "nd";
          break;
        case 3:
          str = "rd";
          break;
        default:
          str = "th";
          break;
      }
    }
    return (UnityEngine.Object) App.GetInstance() != (UnityEngine.Object) null && App.instance.CustomerLang == "en_EN" | isDate || Translation.GetSavedLanguage() == "English" | isDate ? num.ToString() + str : Translation.GetText("ordinal-name-" + num.ToString());
  }

  public static string GetContinentName(Continent contID)
  {
    switch (contID)
    {
      case Continent.Europe:
        return Translation.GetText("continent-1");
      case Continent.SouthAmerica:
      case Continent.NorthAmerica:
        return Translation.GetText("americas");
      case Continent.Asia:
      case Continent.Australia:
        return Translation.GetText("asia-australia");
      case Continent.Africa:
        return Translation.GetText("continent-5");
      default:
        return (string) null;
    }
  }

  public static string ByteArrayToString(byte[] ba)
  {
    StringBuilder stringBuilder = new StringBuilder(ba.Length * 2);
    foreach (byte num in ba)
      stringBuilder.AppendFormat("{0:x2}", (object) num);
    return stringBuilder.ToString();
  }

  public static double GetPercentageOf(double baseValue, double inputValue)
  {
    return inputValue / baseValue * 100.0;
  }

  public static float ApplyPercentageModifier(float originalValue, float percentage)
  {
    return originalValue * (float) (1.0 + (double) percentage / 100.0);
  }

  public static string GenerateRandomString(int length)
  {
    if (length <= 0)
      throw new Exception("Expected nonce to have positive length");
    RNGCryptoServiceProvider cryptoServiceProvider = new RNGCryptoServiceProvider();
    string empty = string.Empty;
    int num = length;
    byte[] data = new byte[1];
label_11:
    while (num > 0)
    {
      List<int> intList = new List<int>(16 /*0x10*/);
      for (int index = 0; index < 16 /*0x10*/; ++index)
      {
        cryptoServiceProvider.GetBytes(data);
        intList.Add((int) data[0]);
      }
      int index1 = 0;
      while (true)
      {
        if (index1 < intList.Count && num != 0)
        {
          int index2 = intList[index1];
          if (index2 < "0123456789ABCDEFGHIJKLMNOPQRSTUVXYZabcdefghijklmnopqrstuvwxyz-._".Length)
          {
            empty += "0123456789ABCDEFGHIJKLMNOPQRSTUVXYZabcdefghijklmnopqrstuvwxyz-._"[index2].ToString();
            --num;
          }
          ++index1;
        }
        else
          goto label_11;
      }
    }
    return empty;
  }

  public static string GenerateSHA256NonceFromRawNonce(string rawNonce)
  {
    byte[] hash = new SHA256Managed().ComputeHash(Encoding.UTF8.GetBytes(rawNonce));
    string empty = string.Empty;
    for (int index = 0; index < hash.Length; ++index)
      empty += hash[index].ToString("x2");
    return empty;
  }

  public static void PopulateStatsView(
    Transform panel,
    Dictionary<int, StatContainer> statistics,
    StatsViews statView,
    int requiredRows,
    string noDataText = null)
  {
    bool flag = statistics.Count > 0;
    Transform transform1 = panel.Find("NoStats");
    if ((UnityEngine.Object) transform1 != (UnityEngine.Object) null)
    {
      transform1.gameObject.SetActive(!flag);
      if (noDataText != null)
        transform1.GetComponentInChildren<TextMeshProUGUI>().text = noDataText;
      else
        transform1.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("None").ToUpper();
    }
    switch (statView)
    {
      case StatsViews.Goals:
        Helpers.PopulateStatsPanel(panel, statistics, StatType.Goal, requiredRows, noDataText);
        break;
      case StatsViews.AvgPerform:
        Helpers.PopulateStatsPanel(panel, statistics, StatType.AveragePerformance, requiredRows, noDataText);
        break;
      case StatsViews.Assists:
        Helpers.PopulateStatsPanel(panel, statistics, StatType.Assist, requiredRows, noDataText);
        break;
      case StatsViews.MoM:
        Helpers.PopulateStatsPanel(panel, statistics, StatType.ManOfTheMatch, requiredRows, noDataText);
        break;
      case StatsViews.Yellows:
        Helpers.PopulateStatsPanel(panel, statistics, StatType.Yellows, requiredRows, noDataText);
        break;
      case StatsViews.Reds:
        Helpers.PopulateStatsPanel(panel, statistics, StatType.Reds, requiredRows, noDataText);
        break;
    }
    foreach (Transform transform2 in panel)
    {
      if (transform2.name != "NoStats")
        transform2.gameObject.SetActive(flag);
    }
  }

  public static void PopulateStatsPanel(
    Transform panel,
    Dictionary<int, StatContainer> statistics,
    StatType statType,
    int requiredRows,
    string noneText = null)
  {
    bool flag = statistics.Count > 0;
    Transform transform = panel.Find("NoStats");
    if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
    {
      transform.SetAsLastSibling();
      transform.gameObject.SetActive(!flag);
      transform.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("None").ToUpper();
      if (noneText != null)
        transform.GetComponentInChildren<TextMeshProUGUI>().text = noneText;
      else
        transform.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("None").ToUpper();
    }
    if (!flag)
      return;
    int index1 = 0;
    foreach (KeyValuePair<int, StatContainer> statistic in statistics)
    {
      int playerID = statistic.Key;
      PlayerData playerData = Game.playerData(playerID);
      short clubId = playerData.ClubId;
      Transform child = panel.GetChild(index1);
      Helpers.SetChildrenActive(true, child);
      Transform itemsContainer = child.Find("Items");
      Helpers.PopulateStatItems(statType, itemsContainer, statistic.Value);
      child.Find("PlayerName").GetComponent<TextMeshProUGUI>().text = playerData.ShortName;
      child.Find("Club").GetComponent<TextMeshProUGUI>().text = Club.GetName(clubId);
      child.Find("Country").GetComponent<Image>().sprite = CountryFlagImageController.GetInstance().GetFlagImage(playerData.CountryData().Code);
      child.GetComponent<Button>().onClick.RemoveAllListeners();
      child.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowPlayerProfileModal(playerID)));
      Image component1 = child.Find("ClubBadgeRowPanel/Image").GetComponent<Image>();
      ImageController.GetInstance().LoadImage((int) clubId, component1, ImageType.Club);
      Image component2 = child.Find("Circled/PlayerImage").GetComponent<Image>();
      ImageController.GetInstance().LoadImage(playerID, component2, ImageType.Player);
      child.gameObject.SetActive(true);
      ++index1;
    }
    for (int index2 = index1; index2 < requiredRows; ++index2)
      Helpers.SetChildrenActive(false, panel.GetChild(index2));
  }

  private static void SetChildrenActive(bool active, Transform parent)
  {
    if (!((UnityEngine.Object) parent != (UnityEngine.Object) null))
      return;
    for (int index = 0; index < parent.childCount; ++index)
      parent.GetChild(index).gameObject.SetActive(active);
  }

  private static void PopulateStatItems(
    StatType statType,
    Transform itemsContainer,
    StatContainer stats)
  {
    int totalAppearances = stats.TotalAppearances;
    switch (statType)
    {
      case StatType.Goal:
        int stat1 = stats.GetStat(statType);
        int num1 = stats.GetStat(StatType.MinutesPlayed) / stat1;
        itemsContainer.Find("Item1/Header").GetComponent<TextMeshProUGUI>().text = Translation.GetText("Squad-Apps");
        itemsContainer.Find("Item1/Amount").GetComponent<TextMeshProUGUI>().text = totalAppearances.ToString();
        itemsContainer.Find("Item2/Header").GetComponent<TextMeshProUGUI>().text = Translation.GetText("mins-per-goal");
        itemsContainer.Find("Item2/Amount").GetComponent<TextMeshProUGUI>().text = num1.ToString();
        itemsContainer.Find("Item3/Amount").GetComponent<TextMeshProUGUI>().text = stat1.ToString();
        break;
      case StatType.Assist:
        int stat2 = stats.GetStat(statType);
        int num2 = stats.GetStat(StatType.MinutesPlayed) / stat2;
        itemsContainer.Find("Item1/Header").GetComponent<TextMeshProUGUI>().text = Translation.GetText("Squad-Apps");
        itemsContainer.Find("Item1/Amount").GetComponent<TextMeshProUGUI>().text = totalAppearances.ToString();
        itemsContainer.Find("Item2/Header").GetComponent<TextMeshProUGUI>().text = Translation.GetText("mins-per-assist");
        itemsContainer.Find("Item2/Amount").GetComponent<TextMeshProUGUI>().text = num2.ToString();
        itemsContainer.Find("Item3/Amount").GetComponent<TextMeshProUGUI>().text = stat2.ToString();
        break;
      case StatType.Yellows:
      case StatType.Reds:
        itemsContainer.Find("Item1/Header").GetComponent<TextMeshProUGUI>().text = Translation.GetText("Squad-Apps");
        itemsContainer.Find("Item1/Amount").GetComponent<TextMeshProUGUI>().text = totalAppearances.ToString();
        itemsContainer.Find("Item2").gameObject.SetActive(false);
        itemsContainer.Find("Item3/Amount").GetComponent<TextMeshProUGUI>().text = stats.GetStat(statType).ToString();
        break;
      case StatType.ManOfTheMatch:
        itemsContainer.Find("Item1/Header").GetComponent<TextMeshProUGUI>().text = Translation.GetText("Squad-Apps");
        itemsContainer.Find("Item1/Amount").GetComponent<TextMeshProUGUI>().text = totalAppearances.ToString();
        itemsContainer.Find("Item2").gameObject.SetActive(false);
        itemsContainer.Find("Item3/Amount").GetComponent<TextMeshProUGUI>().text = stats.GetStat(statType).ToString();
        break;
      case StatType.AveragePerformance:
        itemsContainer.Find("Item1/Header").GetComponent<TextMeshProUGUI>().text = Translation.GetText("Squad-Apps");
        itemsContainer.Find("Item1/Amount").GetComponent<TextMeshProUGUI>().text = totalAppearances.ToString();
        itemsContainer.Find("Item2").gameObject.SetActive(false);
        itemsContainer.Find("Item3/Amount").GetComponent<TextMeshProUGUI>().text = stats.GetAveragePerformance().ToString("F2");
        break;
    }
  }

  public static void DrawClubForm(Transform formContainer, short clubID)
  {
    ChosenLeague currentLeague = LeagueList.FindCurrentLeague(Club.GetLeagueDataId(clubID));
    if (currentLeague == null)
      return;
    Helpers.DrawForm(formContainer, currentLeague.LastSixFormData(clubID));
  }

  public static void DrawForm(Transform formContainer, MatchResult[] fullForm)
  {
    for (int index = 0; index < fullForm.Length; ++index)
    {
      MatchResult matchResult = fullForm[index];
      if (matchResult != MatchResult.NotPlayed)
      {
        Transform child = formContainer.GetChild(index);
        child.gameObject.SetActive(true);
        child.GetComponent<Image>().color = matchResult == MatchResult.Won ? Helpers.HexToColour("0ac550") : (matchResult == MatchResult.Lose ? Helpers.HexToColour("b24026") : Helpers.HexToColour("0085F7"));
      }
    }
  }

  public static void LoadCompetitionImage(
    eCompetitionType competitionType,
    CompetitionID competitionID,
    Image competitionImage)
  {
    switch (competitionType)
    {
      case eCompetitionType.InternationalFriendly:
      case eCompetitionType.Friendly:
      case eCompetitionType.PreSeasonComp:
        competitionImage.sprite = UnityEngine.Resources.Load<Sprite>("icon_friendly");
        break;
      case eCompetitionType.International:
        competitionImage.Assign(ImageController.GetInstance().LoadInternationalCupImage((int) competitionID));
        break;
      case eCompetitionType.League:
      case eCompetitionType.PromotionPlayoff:
      case eCompetitionType.RelegationPlayoff:
        ImageController.GetInstance().LoadImage((int) competitionID, competitionImage, ImageType.League);
        break;
      case eCompetitionType.Cup:
        ImageController.GetInstance().LoadImage((int) competitionID, competitionImage, ImageType.Cup);
        break;
      case eCompetitionType.Continental:
        ImageController.GetInstance().LoadImage((int) competitionID, competitionImage, ImageType.ContiComp);
        break;
    }
  }

  public static string GetAndroidArchitecture()
  {
    using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.lang.System"))
      return androidJavaClass.CallStatic<string>("getProperty", (object) "os.arch");
  }

  public static void calculateStarRating(GameObject container, Club clubData)
  {
    double starRatingNumber = Helpers.calculateClubStarRatingNumber(clubData.squad.Top15AverageDisplayRating);
    for (int index = 1; index < 11; ++index)
    {
      if (starRatingNumber >= 1.0)
        container.transform.Find("Star" + index.ToString()).GetComponent<Image>().sprite = UnityEngine.Resources.Load<Sprite>("ManagerTraits/rating_full");
      else if (starRatingNumber >= 0.5)
        container.transform.Find("Star" + index.ToString()).GetComponent<Image>().sprite = UnityEngine.Resources.Load<Sprite>("ManagerTraits/rating_half");
      else
        container.transform.Find("Star" + index.ToString()).GetComponent<Image>().sprite = UnityEngine.Resources.Load<Sprite>("ManagerTraits/rating_empty");
      --starRatingNumber;
    }
  }

  public static void CalculateStarRating(GameObject container, long averageRating)
  {
    double starRatingNumber = Helpers.calculateClubStarRatingNumber((int) averageRating);
    for (int index = 1; index < 11; ++index)
    {
      container.transform.Find("Star" + index.ToString()).GetComponent<Image>().sprite = starRatingNumber >= 1.0 ? UnityEngine.Resources.Load<Sprite>("ManagerTraits/rating_full") : (starRatingNumber >= 0.5 ? UnityEngine.Resources.Load<Sprite>("ManagerTraits/rating_half") : UnityEngine.Resources.Load<Sprite>("ManagerTraits/rating_empty"));
      --starRatingNumber;
    }
  }

  [Obsolete("Use Helpers.GetFinanceStarRating to get the rating (amount of stars) and pass to the Rating prefab via the attached Rating.cs script")]
  public static void calculateFiananceStarRating(GameObject container, short clubID)
  {
    int num1 = 1;
    Club clubData = Game.clubData(clubID);
    if (!ClubList.GetAllUnPlayableClubsForAssoc(clubData.AssociationId).Contains(clubID))
      num1 = Economy.CalcStartBalance(clubData);
    double num2 = 1.0;
    if (num1 < 50000)
      num2 = 1.0;
    else if (num1 >= 50000 && num1 < 150000)
      num2 = 1.5;
    else if (num1 >= 150000 && num1 < 250000)
      num2 = 2.0;
    else if (num1 >= 250000 && num1 < 500000)
      num2 = 2.5;
    else if (num1 >= 500000 && num1 < 1500000)
      num2 = 3.0;
    else if (num1 >= 1000000 && num1 < 2000000)
      num2 = 3.5;
    else if (num1 >= 2000000 && num1 < 3000000)
      num2 = 4.0;
    else if (num1 >= 3000000 && num1 < 4000000)
      num2 = 4.5;
    else if (num1 >= 4000000 && num1 < 5000000)
      num2 = 5.0;
    else if (num1 >= 5000000 && num1 < 6000000)
      num2 = 5.5;
    else if (num1 >= 6000000 && num1 < 8000000)
      num2 = 6.0;
    else if (num1 >= 8000000 && num1 < 10000000)
      num2 = 6.5;
    else if (num1 >= 10000000 && num1 < 20000000)
      num2 = 7.0;
    else if (num1 >= 20000000 && num1 < 30000000)
      num2 = 7.5;
    else if (num1 >= 30000000 && num1 < 40000000)
      num2 = 8.0;
    else if (num1 >= 40000000 && num1 < 50000000)
      num2 = 8.5;
    else if (num1 >= 50000000 && num1 < 55000000)
      num2 = 9.0;
    else if (num1 >= 55000000 && num1 < 60000000)
      num2 = 9.5;
    else if (num1 >= 60000000)
      num2 = 10.0;
    for (int index = 1; index < 11; ++index)
    {
      container.transform.Find("Star" + index.ToString()).GetComponent<Image>().sprite = num2 >= 1.0 ? UnityEngine.Resources.Load<Sprite>("ManagerTraits/rating_full") : (num2 >= 0.5 ? UnityEngine.Resources.Load<Sprite>("ManagerTraits/rating_half") : UnityEngine.Resources.Load<Sprite>("ManagerTraits/rating_empty"));
      --num2;
    }
  }

  public static bool HasInternetConnection()
  {
    return new UnityWebRequest("http://google.com").error == null && Application.internetReachability != NetworkReachability.NotReachable;
  }

  public static Color GetDonutFillColour(float fillValue)
  {
    if ((double) fillValue < 0.4)
      return Helpers.HexToColour("9C0003");
    return (double) fillValue > 0.4 && (double) fillValue < 0.7 ? Helpers.HexToColour("9C6100") : Helpers.HexToColour("009C01");
  }

  public static Color HexToColour(string hex)
  {
    return new Color(0.003921569f * (float) byte.Parse(hex.Length >= 2 ? hex.Substring(0, 2) : "aa", NumberStyles.HexNumber), 0.003921569f * (float) byte.Parse(hex.Length >= 4 ? hex.Substring(2, 2) : "aa", NumberStyles.HexNumber), 0.003921569f * (float) byte.Parse(hex.Length >= 6 ? hex.Substring(4, 2) : "aa", NumberStyles.HexNumber), 0.003921569f * (hex.Length == 8 ? (float) byte.Parse(hex.Substring(6, 2), NumberStyles.HexNumber) : (float) byte.MaxValue));
  }

  public static Color GetPositionColour(int position)
  {
    if ((position & 1) != 0)
      return Helpers.HexToColour("2BB450FF");
    if ((position & 126) != 0)
      return Helpers.HexToColour("DE922DFF");
    if ((position & 8176) != 0)
      return Helpers.HexToColour("1F959FFF");
    return (position & 57344 /*0xE000*/) != 0 ? Helpers.HexToColour("B74ECBFF") : Color.white;
  }

  public static void SetPlayerRatingAndColour(GameObject playerHexagon, float ovr)
  {
    int num = (int) ovr;
    Transform transform1 = playerHexagon.transform.Find("HexagonOuter");
    Transform transform2 = transform1.transform.Find("Hexagon");
    Transform transform3 = transform2.transform.Find("Number");
    transform1.GetComponent<Image>().color = Helpers.GetColourForOutterPlayerRating((float) num);
    transform2.GetComponent<Image>().color = Helpers.GetColourForPlayerRating((float) num);
    transform3.GetComponent<TextMeshProUGUI>().text = num > 0 ? num.ToString() : "-";
    transform3.GetComponent<TextMeshProUGUI>().color = Helpers.GetColourForTextPlayerRating((float) num);
  }

  public static Color GetColourForOutterPlayerRating(float Value)
  {
    return (double) Value > 90.0 ? Color.white : Helpers.HexToColour("1C1825");
  }

  public static Color GetColourForPlayerRating(float Value)
  {
    if ((double) Value < 0.0)
      return (Color) Constants.RatingColours.DefaultGrey;
    if ((double) Value <= 40.0)
      return Color.red;
    if ((double) Value < 55.0)
      return (Color) Constants.RatingColours.DarkOrange;
    if ((double) Value < 65.0)
      return (Color) Constants.RatingColours.Orange;
    if ((double) Value < 75.0)
      return (Color) Constants.RatingColours.LightGreen;
    if ((double) Value < 85.0)
      return (Color) Constants.RatingColours.Green;
    if ((double) Value <= 90.0)
      return (Color) Constants.RatingColours.DarkGreen;
    return (double) Value <= 100.0 ? (Color) Constants.RatingColours.Gold : (Color) Constants.RatingColours.DefaultGrey;
  }

  public static Color GetColourForTextPlayerRating(float Value)
  {
    return (double) Value > 90.0 ? (Color) Constants.RatingColours.Gold : Color.white;
  }

  public static void ShowToast(string text) => ToastController.Instance.ShowToast(text);

  public static void ShowSaveToast(string translationKey = "saving-please-wait")
  {
    ToastController.Instance.ShowSaveToast(translationKey);
  }

  public static void ShowSaveToastDone() => ToastController.Instance.ShowSaveToastDone();

  public static void ShowSaveToastFailed() => ToastController.Instance.ShowSaveToastFailed();

  public static string GetTimeRemaining(DateTime currentDate, DateTime endDate)
  {
    double totalDays = (endDate - currentDate).TotalDays;
    float num1 = Mathf.Round((float) totalDays / 365f);
    if ((double) num1 > 1.0)
      return Translation.TemplateReplace(Translation.GetText("num-years"), new Dictionary<string, string>()
      {
        {
          "Number",
          num1.ToString()
        }
      });
    float num2 = Mathf.Round((float) totalDays / 30f);
    return Translation.TemplateReplace(Translation.GetText("num-months"), new Dictionary<string, string>()
    {
      {
        "months",
        num2.ToString()
      }
    });
  }

  public static Color GetTeamTextColour(Color colour)
  {
    return (double) colour.grayscale >= 0.7 ? Color.black : Color.white;
  }

  public static string GetLanguageNameFromLocale(string locale)
  {
    string languageNameFromLocale = "English";
    foreach (KeyValuePair<SystemLanguage, string> keyValuePair in Constants.DEFAULT_LANGUAGE)
    {
      if (keyValuePair.Value == locale)
      {
        languageNameFromLocale = keyValuePair.Key.ToString();
        break;
      }
    }
    return languageNameFromLocale;
  }

  public static void CopyToClipboard(string textToCopy)
  {
    TextEditor textEditor = new TextEditor();
    textEditor.text = textToCopy;
    textEditor.SelectAll();
    textEditor.Copy();
  }

  public static IEnumerator LerpAnchoredPositionOverTime(
    RectTransform rectTransform,
    Vector2 source,
    Vector2 target,
    float overTime)
  {
    float startTime = Time.time;
    while ((double) Time.time < (double) startTime + (double) overTime)
    {
      rectTransform.anchoredPosition = Vector2.Lerp(source, target, (Time.time - startTime) / overTime);
      yield return (object) null;
    }
  }

  public static IEnumerator ExecuteWithInterval<T>(List<T> list, Action<T> action, float interval)
  {
    WaitForSeconds delay = new WaitForSeconds(interval);
    for (int i = 0; i < list.Count; ++i)
    {
      action(list[i]);
      yield return (object) delay;
    }
  }

  public static string GetFormationButtonText(int formationId)
  {
    return formationId != 32 /*0x20*/ ? FormationData.Formations[formationId].Name : FormationData.Formations[formationId].Name + "*";
  }

  public static ManagerBadge GetManagerBadge(int managerId)
  {
    if (managerId == 0)
      return CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.CurManagerBadge;
    int num = (int) Mathf.Round((float) ManagerList.GetRating(managerId));
    return num > 5 ? (num <= 8 ? ManagerBadge.Elite : (num == 9 ? ManagerBadge.WorldClass : ManagerBadge.Legend)) : (num <= 0 ? ManagerBadge.None : ManagerBadge.Professional);
  }

  public enum LinkTextType
  {
    Player,
    Club,
    League,
    ContinentalComp,
    Web,
    ScoutReport,
  }
}
