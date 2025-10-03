// Decompiled with JetBrains decompiler
// Type: StringBuilderHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Text;

#nullable disable
public static class StringBuilderHelper
{
  private static Stack<StringBuilder> UnusedStringBuilders = new Stack<StringBuilder>();
  private static Stack<StringBuilder> builderStack = new Stack<StringBuilder>();
  private static Dictionary<string, StringBuilder> MultiFrameBuilders;
  public const string DASH = "-";
  public const string OPEN_BRACKET = "(";
  public const string CLOSE_BRACKET = ")";
  public const string OPEN_BRACE = "{";
  public const string CLOSE_BRACE = "}";
  public const string SPACE = " ";
  public const string COMMA = ",";
  public const string SLASH = "/";
  public const string COLON = ":";

  private static bool DoWeHaveFreeStringBuilders()
  {
    return StringBuilderHelper.UnusedStringBuilders.Count > 0;
  }

  private static StringBuilder GetStringBuilder()
  {
    return StringBuilderHelper.UnusedStringBuilders.Count > 0 ? StringBuilderHelper.UnusedStringBuilders.Pop() : new StringBuilder();
  }

  private static StringBuilder builder => StringBuilderHelper.builderStack.Peek();

  public static string MultiArgumentBuilder(params string[] arguments)
  {
    if (arguments == null || arguments.Length == 0)
      return string.Empty;
    StringBuilderHelper.StartBuilder(arguments[0]);
    for (int index = 1; index < arguments.Length; ++index)
      StringBuilderHelper.AppendToBuilder(arguments[index]);
    return StringBuilderHelper.FinishBuilder();
  }

  public static void StartBuilder(string text)
  {
    StringBuilderHelper.builderStack.Push(StringBuilderHelper.GetStringBuilder());
    StringBuilderHelper.AppendToBuilder(text);
  }

  public static string EfficiantReplace(
    string originalString,
    Dictionary<string, string> replacements)
  {
    StringBuilder stringBuilder = StringBuilderHelper.GetStringBuilder();
    for (int index = 0; index < originalString.Length; ++index)
    {
      int num = (int) originalString[index];
    }
    stringBuilder.ToString();
    return "";
  }

  public static void AppendToBuilder(string text)
  {
    if (StringBuilderHelper.builder != null)
      StringBuilderHelper.builder.Append(text);
    else
      Debug.LogError((object) "Trying to peek when there's no string builder to grab, check the call stack and make sure you're calling start builder before appending text.");
  }

  public static string FinishBuilder()
  {
    StringBuilder stringBuilder = StringBuilderHelper.builderStack.Pop();
    string str = stringBuilder.ToString();
    stringBuilder.Clear();
    StringBuilderHelper.UnusedStringBuilders.Push(stringBuilder);
    return str;
  }

  public static void StartMultiFrameBuilder(string key, string text)
  {
    if (StringBuilderHelper.MultiFrameBuilders == null)
      StringBuilderHelper.MultiFrameBuilders = new Dictionary<string, StringBuilder>();
    if (StringBuilderHelper.MultiFrameBuilders.ContainsKey(key))
      StringBuilderHelper.MultiFrameBuilders[key].Clear();
    else
      StringBuilderHelper.MultiFrameBuilders.Add(key, StringBuilderHelper.GetStringBuilder());
    StringBuilderHelper.AppendMultiFrameBuilder(key, text);
  }

  public static void AppendMultiFrameBuilder(string key, string text)
  {
    if (!StringBuilderHelper.MultiFrameBuilders.ContainsKey(key))
      return;
    StringBuilderHelper.MultiFrameBuilders[key].Append(text);
  }

  public static void ReplaceMultiFrameBuilder(string key, string toReplace, string toReplaceWith)
  {
    if (!StringBuilderHelper.MultiFrameBuilders.ContainsKey(key))
      return;
    StringBuilderHelper.MultiFrameBuilders[key].Replace(toReplace, toReplaceWith);
  }

  public static string FinishMultiFrameBuilder(string key)
  {
    if (!StringBuilderHelper.MultiFrameBuilders.ContainsKey(key))
      return string.Empty;
    string str = StringBuilderHelper.MultiFrameBuilders[key].ToString();
    StringBuilderHelper.MultiFrameBuilders[key].Clear();
    StringBuilderHelper.UnusedStringBuilders.Push(StringBuilderHelper.MultiFrameBuilders[key]);
    StringBuilderHelper.MultiFrameBuilders.Remove(key);
    return str;
  }
}
