// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.InstructionsRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public abstract class InstructionsRow : MonoBehaviour
{
  [SerializeField]
  protected TMP_Dropdown dropdown;

  public void Cleanup()
  {
    this.dropdown.options.Clear();
    this.dropdown.onValueChanged.RemoveAllListeners();
  }

  public virtual void Populate(Dictionary<byte, string> options, int startingIndex)
  {
    this.dropdown.ClearOptions();
    foreach (KeyValuePair<byte, string> option in options)
      this.dropdown.options.Add(new TMP_Dropdown.OptionData(Translation.GetText(option.Value)));
    this.dropdown.value = startingIndex;
    this.dropdown.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = this.dropdown.options[startingIndex].text;
    this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnValueChanged));
  }

  protected void OnValueChanged(int index)
  {
    this.UpdateTacticsValue((byte) this.GetTacticsValue(index));
    this.OptionChanged();
  }

  protected abstract void OptionChanged();

  protected abstract void UpdateTacticsValue(byte value);

  protected abstract int GetTacticsValue(int value);
}
