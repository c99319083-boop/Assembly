// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.InternationalManagerHiringLog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class InternationalManagerHiringLog
{
  public string Date { get; set; }

  public string TeamName { get; set; }

  public string ManagerName { get; set; }

  public int Age { get; set; }

  public string ManagerNationality { get; set; }

  public int ManagerRating { get; set; }
}
