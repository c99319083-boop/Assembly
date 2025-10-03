// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.LoanReturnLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class LoanReturnLogRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string EndDate { get; set; }

  public int PlayerId { get; set; }

  public string Player { get; set; }

  public int FromClubId { get; set; }

  public string FromClub { get; set; }

  public int ToClubId { get; set; }

  public string ToClub { get; set; }
}
