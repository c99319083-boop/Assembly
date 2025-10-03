// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.StrategiesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class StrategiesScreen : MonoBehaviour
{
  [SerializeField]
  private StrategyOption customStrategy;
  [SerializeField]
  private StrategyOption playChannels;
  [SerializeField]
  private StrategyOption fromTheBack;
  [SerializeField]
  private StrategyOption highPress;
  [SerializeField]
  private StrategyOption holdTheBall;
  [SerializeField]
  private StrategyOption counterAttack;
  [SerializeField]
  private StrategyOption parkTheBus;
  [SerializeField]
  private StrategyOption allOutAttack;
  private TacticsStrategy selectedPreset;

  private void OnEnable()
  {
    cTactics.Instructions inst = TacticsController.Instance.GetTacticsReference().inst;
    TacticsPresetController.InitPresetInstructions(inst);
    this.selectedPreset = TacticsPresetController.CalculateSelectedPreset(inst);
    this.DrawStrategyOption(this.customStrategy, TacticsStrategy.Custom);
    this.DrawStrategyOption(this.playChannels, TacticsStrategy.PlayTheChannels);
    this.DrawStrategyOption(this.fromTheBack, TacticsStrategy.FromTheBack);
    this.DrawStrategyOption(this.highPress, TacticsStrategy.HighPress);
    this.DrawStrategyOption(this.holdTheBall, TacticsStrategy.HoldTheBall);
    this.DrawStrategyOption(this.counterAttack, TacticsStrategy.CounterAttack);
    this.DrawStrategyOption(this.parkTheBus, TacticsStrategy.ParkTheBus);
    this.DrawStrategyOption(this.allOutAttack, TacticsStrategy.AllOutAttack);
  }

  private void DrawStrategyOption(StrategyOption strategyOption, TacticsStrategy strategy)
  {
    strategyOption.Populate(strategy, this.selectedPreset == strategy);
  }
}
