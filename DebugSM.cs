// Decompiled with JetBrains decompiler
// Type: DebugSM
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Diagnostics;

#nullable disable
public class DebugSM
{
  public static void LogError(string message) => DebugSM.Fail(message);

  [Conditional("DEV_BUILD")]
  public static void LogWarning(string message)
  {
  }

  [Conditional("DEV_BUILD")]
  public static void Log(string message)
  {
  }

  public static void Fail(string message)
  {
  }

  [Conditional("DEV_BUILD")]
  public static void LogConsole(string message)
  {
  }
}
