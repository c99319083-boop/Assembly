// Decompiled with JetBrains decompiler
// Type: GBug.LogListRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace GBug;

public class LogListRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text message;
  [SerializeField]
  private Image logIcon;
  private Log log;

  public void Populate(Log log, Sprite sprite)
  {
    this.log = log;
    this.message.SetText(log.LogString);
    this.logIcon.sprite = sprite;
  }

  public LogType GetLogType() => this.log.Type;
}
