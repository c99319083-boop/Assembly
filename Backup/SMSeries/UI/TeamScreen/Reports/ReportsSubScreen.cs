// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Reports.ReportsSubScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Reports;

public abstract class ReportsSubScreen : MonoBehaviour
{
  [SerializeField]
  [Range(0.01f, 0.25f)]
  protected float rowDisplayInterval = 0.05f;
  protected SquadReportData squadReportData;

  public void CacheReport(SquadReportData squadReportData)
  {
    this.squadReportData = squadReportData;
  }
}
