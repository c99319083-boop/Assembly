// Decompiled with JetBrains decompiler
// Type: EasyAlphabetArabic.EasyArabicCore
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.UI;

#nullable disable
namespace EasyAlphabetArabic;

public static class EasyArabicCore
{
  private static EasyArabicCore.numCase NumCase = EasyArabicCore.numCase.LATIN;
  private static Dictionary<string, string> startEndTags = new Dictionary<string, string>((IEqualityComparer<string>) StringComparer.OrdinalIgnoreCase)
  {
    {
      "<i>",
      "</i>"
    },
    {
      "<b>",
      "</b>"
    },
    {
      "<size=",
      "</size>"
    },
    {
      "<color=",
      "</color>"
    }
  };

  public static string CorrectString(string text, int numsFormat = 0)
  {
    EasyArabicCore.NumCase = (EasyArabicCore.numCase) numsFormat;
    if (EasyArabicCore.NumCase < EasyArabicCore.numCase.LATIN || EasyArabicCore.NumCase > EasyArabicCore.numCase.PERSIAN)
      EasyArabicCore.NumCase = EasyArabicCore.numCase.LATIN;
    return EasyArabicCore.CorrectText(EasyArabicCore.ExtractStrings(text));
  }

  public static string CorrectWithLineWrapping(string text, UnityEngine.UI.Text textComponent, int numsFormat = 0)
  {
    int num = 1000;
    List<string> stringList1 = new List<string>();
    textComponent.Rebuild(CanvasUpdate.PreRender);
    EasyArabicCore.NumCase = (EasyArabicCore.numCase) numsFormat;
    if (EasyArabicCore.NumCase < EasyArabicCore.numCase.LATIN || EasyArabicCore.NumCase > EasyArabicCore.numCase.PERSIAN)
      EasyArabicCore.NumCase = EasyArabicCore.numCase.LATIN;
    for (int index = 0; index < textComponent.cachedTextGenerator.lines.Count; ++index)
    {
      int startCharIdx = textComponent.cachedTextGenerator.lines[index].startCharIdx;
      int length = (index != textComponent.cachedTextGenerator.lines.Count - 1 ? textComponent.cachedTextGenerator.lines[index + 1].startCharIdx : textComponent.text.Length) - startCharIdx;
      string inputStr = textComponent.text.Substring(startCharIdx, length);
      stringList1.Add(EasyArabicCore.CorrectText(EasyArabicCore.ExtractStrings(inputStr)));
    }
    for (int index = 0; index < stringList1.Count; ++index)
    {
      int length = stringList1[index].Length;
      if (stringList1.Count > 1 && index + 1 < stringList1.Count)
      {
        List<string> stringList2 = new List<string>((IEnumerable<string>) stringList1[index + 1].Split());
        stringList2.Reverse();
        using (List<string>.Enumerator enumerator = stringList2.GetEnumerator())
        {
          if (enumerator.MoveNext())
          {
            string current = enumerator.Current;
            if (current.Length + length <= num)
            {
              stringList1[index] = stringList1[index].Insert(0, current);
              stringList1[index + 1] = stringList1[index + 1].Remove(stringList1[index + 1].IndexOf(current), current.Length).Trim();
              num = stringList1[index].Length;
              if (stringList1[index + 1].Length == 0)
              {
                stringList1[index] = stringList1[index].Insert(stringList1[index].LastIndexOf(current) + current.Length, " ");
                stringList1.Remove(stringList1[index + 1]);
              }
            }
          }
        }
        stringList2.Clear();
      }
    }
    string str = "";
    for (int index = 0; index < stringList1.Count; ++index)
    {
      str += stringList1[index].Trim();
      if (index != stringList1.Count - 1)
        str += "\n";
    }
    stringList1.Clear();
    return str;
  }

  public static string CorrectTextMeshPro(string text, int numsFormat = 0)
  {
    EasyArabicCore.NumCase = (EasyArabicCore.numCase) numsFormat;
    if (EasyArabicCore.NumCase < EasyArabicCore.numCase.LATIN || EasyArabicCore.NumCase > EasyArabicCore.numCase.PERSIAN)
      EasyArabicCore.NumCase = EasyArabicCore.numCase.LATIN;
    return EasyArabicCore.CorrectText(EasyArabicCore.ExtractStrings(text), true);
  }

  public static bool IsRTL(string txt)
  {
    foreach (char ch in txt)
    {
      if (ch >= 'ﹰ' && ch <= '\uFEFF' || ch >= '\u0600' && ch <= 'ۿ')
        return true;
    }
    return false;
  }

  private static List<string> ExtractStrings(string inputStr)
  {
    List<string> strings = new List<string>();
    for (int index1 = 0; index1 < inputStr.Length; ++index1)
    {
      if (inputStr[index1].Equals('<'))
      {
        string s = inputStr.Substring(index1, inputStr.Length - index1);
        if (EasyArabicCore.StartsWithTag(s))
        {
          string key = s.Substring(0, s.IndexOf('>') + 1);
          string str1 = key.Contains("=") ? EasyArabicCore.startEndTags[key.Substring(0, key.IndexOf("=") + 1)] : EasyArabicCore.startEndTags[key];
          int num = s.IndexOf(str1) + str1.Length - 1;
          string str2 = s.Substring(0, num + 1);
          List<char> charList = str2.Contains(str1) ? new List<char>(str2.Length) : throw new Exception("End tag not found! this maybe a user typo or line wrapping that is breaking the tags.");
          for (int index2 = 0; index2 < str2.Length; ++index2)
            charList.Add(str2[index2]);
          index1 += str2.Length - 1;
          strings.Add(new string(charList.ToArray()));
        }
        else
          strings.Add("<");
      }
      else
      {
        List<char> charList = new List<char>(inputStr.Length);
        char ch1 = ' ';
        int index3;
        for (index3 = index1; index3 < inputStr.Length; ++index3)
        {
          char ch2 = inputStr[index3];
          if (index3 + 1 < inputStr.Length)
            ch1 = inputStr[index3 + 1];
          if (ch1 == '<')
          {
            charList.Add(ch2);
            break;
          }
          charList.Add(ch2);
        }
        index1 = index3;
        strings.Add(new string(charList.ToArray()));
      }
    }
    return strings;
  }

  private static string CorrectText(List<string> inputStrings, bool TMPro = false)
  {
    string str = "";
    if (!TMPro)
      inputStrings.Reverse();
    for (int index = 0; index < inputStrings.Count; ++index)
    {
      if (EasyArabicCore.StartsWithTag(inputStrings[index]) && EasyArabicCore.EndsWithTag(inputStrings[index]))
      {
        inputStrings[index] = TMPro ? EasyArabicCore.CorrectBetweenTags(inputStrings[index], true) : EasyArabicCore.CorrectBetweenTags(inputStrings[index]);
      }
      else
      {
        inputStrings[index] = EasyArabicInternals.Correct(inputStrings[index].ToCharArray(), (int) EasyArabicCore.NumCase);
        if (!TMPro)
          inputStrings[index] = EasyArabicCore.ReverseArabic(inputStrings[index]);
      }
      str += inputStrings[index];
    }
    return str;
  }

  private static string CorrectBetweenTags(string text, bool TMPro = false)
  {
    int num = text.IndexOf('>');
    int startIndex = text.LastIndexOf("</");
    string str1 = text.Substring(0, num + 1);
    string str2 = text.Substring(startIndex, text.Length - startIndex);
    string str3 = text.Substring(str1.Length, text.Length - str1.Length - str2.Length);
    string str4;
    if (EasyArabicCore.StartsWithTag(str3) && EasyArabicCore.EndsWithTag(str3))
    {
      str4 = EasyArabicCore.CorrectBetweenTags(str3);
    }
    else
    {
      str4 = EasyArabicInternals.Correct(str3.ToCharArray(), (int) EasyArabicCore.NumCase);
      if (!TMPro)
        str4 = EasyArabicCore.ReverseArabic(str4);
    }
    string str5 = ("" + str4).Insert(0, str1);
    return str5.Insert(str5.Length, str2);
  }

  private static bool StartsWithTag(string s)
  {
    return s.StartsWith("<i>", StringComparison.OrdinalIgnoreCase) || s.StartsWith("<b>", StringComparison.OrdinalIgnoreCase) || s.StartsWith("<color=", StringComparison.OrdinalIgnoreCase) || s.StartsWith("<size=", StringComparison.OrdinalIgnoreCase);
  }

  private static bool EndsWithTag(string s)
  {
    return s.EndsWith("</i>", StringComparison.OrdinalIgnoreCase) || s.EndsWith("</b>", StringComparison.OrdinalIgnoreCase) || s.EndsWith("</color>", StringComparison.OrdinalIgnoreCase) || s.EndsWith("</size>", StringComparison.OrdinalIgnoreCase);
  }

  private static string ReverseArabic(string str)
  {
    StringBuilder stringBuilder = new StringBuilder();
    bool flag = false;
    int length1 = 0;
    int length2 = str.Length;
    while (length2 > 0)
    {
      --length2;
      if (str[length2] == '{')
        flag = false;
      else if (str[length2] == '}')
        flag = true;
      if (!flag && (str[length2] >= 'ﹰ' && str[length2] <= '\uFEFF' || str[length2] == ' '))
      {
        if (length1 > 0)
          stringBuilder.Append(str.Substring(length2 + 1, length1));
        length1 = 0;
        stringBuilder.Append(str[length2]);
      }
      else
        ++length1;
    }
    if (length1 > 0)
      stringBuilder.Append(str.Substring(0, length1));
    return stringBuilder.ToString();
  }

  private enum numCase
  {
    LATIN,
    ARABIC,
    PERSIAN,
  }
}
