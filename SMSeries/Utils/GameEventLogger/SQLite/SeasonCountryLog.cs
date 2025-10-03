// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SeasonCountryLog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SeasonCountryLog
{
  public string Season { get; set; } = "";

  public string Name { get; set; } = "";

  public bool Adequate { get; set; }

  public int Count { get; set; }

  public int CountGk { get; set; }

  public int CountDef { get; set; }

  public int CountMid { get; set; }

  public int CountAtt { get; set; }
}
