// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PromotionRelegationRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PromotionRelegationRec
{
  public string Date { get; set; }

  public string Association { get; set; }

  public string PromLeague { get; set; }

  public string RelegatedClub { get; set; }

  public string RelLeague { get; set; }

  public string PromotedClub { get; set; }
}
