// Decompiled with JetBrains decompiler
// Type: LoadingProgress
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public static class LoadingProgress
{
  public static Action<float, string> OnReport;

  public static void Report(float progress, string message = "")
  {
    Action<float, string> onReport = LoadingProgress.OnReport;
    if (onReport == null)
      return;
    onReport(progress, message);
  }
}
