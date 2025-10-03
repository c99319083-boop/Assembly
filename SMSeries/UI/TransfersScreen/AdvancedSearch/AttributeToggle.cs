// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.AttributeToggle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class AttributeToggle : MonoBehaviour
{
  public static Action<int, bool> OnAttributeSelected;
  private Toggle toggle;

  public int AttributeID { get; private set; }

  public void Populate(int attributeID)
  {
    this.AttributeID = attributeID;
    this.toggle = this.GetComponent<Toggle>();
    this.GetComponentInChildren<TMP_Text>().SetText(AttributesFunctions.GetAttributeName(attributeID, false));
    this.toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnClickToggleAttribute));
  }

  private void OnClickToggleAttribute(bool enable)
  {
    Action<int, bool> attributeSelected = AttributeToggle.OnAttributeSelected;
    if (attributeSelected == null)
      return;
    attributeSelected(this.AttributeID, enable);
  }

  public void ToggleWithoutNotify(bool enable) => this.toggle.isOn = enable;
}
