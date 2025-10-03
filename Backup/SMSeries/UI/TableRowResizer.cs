// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TableRowResizer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

[RequireComponent(typeof (LayoutElement))]
public class TableRowResizer : MonoBehaviour
{
  [SerializeField]
  [Range(0.1f, 2f)]
  private float preferredHeightModifier = 1f;
  [SerializeField]
  [Range(0.1f, 2f)]
  private float preferredWidthModifier = 1f;

  private void Awake()
  {
    LayoutElement component = this.GetComponent<LayoutElement>();
    component.preferredHeight *= this.preferredHeightModifier;
    component.preferredWidth *= this.preferredWidthModifier;
  }
}
