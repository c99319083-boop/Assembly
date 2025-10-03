// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.StrategyOption
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class StrategyOption : MonoBehaviour
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private Toggle toggle;
  private TacticsPreset tactic;

  private void Awake()
  {
    this.toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnSelectStrategy));
  }

  public void Populate(TacticsStrategy strategy, bool selected = false)
  {
    this.tactic = TacticsPresetController.GetTacticsPreset(strategy);
    this.title.text = Translation.GetText(this.tactic.PresetNameKey);
    this.description.text = Translation.GetText(this.tactic.PresetDescKey);
    this.toggle.isOn = selected;
  }

  private void OnSelectStrategy(bool enabled)
  {
    if (!enabled)
      return;
    if (TacticsController.IsMatchTactics)
      TacticsPresetController.ApplyInstructions(this.tactic, ref TacticsController.GetInstance().ModifiedMatchTactics);
    else
      TacticsPresetController.ApplyInstructions(this.tactic, ref TacticsController.GetInstance().MainSceneTactics);
  }
}
