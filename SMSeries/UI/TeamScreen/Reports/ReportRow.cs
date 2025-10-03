// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Reports.ReportRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TeamScreen.Reports;

public abstract class ReportRow : MonoBehaviour
{
  [SerializeField]
  protected PlayerCard playerCard;
  protected int playerID;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickReportRow));
  }

  private void OnClickReportRow()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.playerID);
  }
}
