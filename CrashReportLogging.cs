// Decompiled with JetBrains decompiler
// Type: CrashReportLogging
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class CrashReportLogging
{
  public static void Log(string logMsg)
  {
    CrashReportLogging.LogToThirdParty(logMsg);
    CrashReportLogging.LogToConsole(logMsg);
  }

  public static void LogToThirdParty(string logMsg)
  {
  }

  public static void LogToConsole(string logMsg) => UnityEngine.Debug.Log((object) logMsg);

  public static bool NullCheck(
    object objectToCheck,
    string objectName,
    string ticketNumber = "",
    string otherInfo = "")
  {
    if (objectToCheck != null)
      return false;
    CrashReportLogging.Log($"{(string.IsNullOrEmpty(ticketNumber) ? "" : ticketNumber + ": ")}{objectName} is null" + (string.IsNullOrEmpty(otherInfo) ? "" : ", " + otherInfo));
    return true;
  }
}
