// Decompiled with JetBrains decompiler
// Type: TacticsPresetController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public static class TacticsPresetController
{
  public const string PlayChannelsKey = "strat-playchannels";
  public const string FromBackKey = "strat-fromback";
  public const string HighPressKey = "strat-highpress";
  public const string HoldBallKey = "strat-holdball";
  public const string CounterAttackKey = "strat-counter";
  public const string ParkBusKey = "strat-bus";
  public const string AllOutAttackKey = "strat-allattack";
  public const string CustomKey = "strat-custom";
  public const string PlayChannelsDescKey = "strat-playchannels-descrip-1";
  public const string FromBackDescKey = "strat-fromback-descrip";
  public const string HighPressDescKey = "strat-highpress-descrip";
  public const string HoldBallDescKey = "strat-holdball-descrip";
  public const string CounterAttackDescKey = "strat-counter-descrip";
  public const string ParkBusDescKey = "strat-bus-descrip";
  public const string AllOutAttackDescKey = "strat-allattack-descrip";
  public const string CustomDescKey = "strat-custom-desc";
  public const string PresetFileName = "PresetTacticInstructions";
  public static TacticsPreset PlayTheChannels;
  public static TacticsPreset FromTheBack;
  public static TacticsPreset HighPress;
  public static TacticsPreset HoldTheBall;
  public static TacticsPreset CounterAttack;
  public static TacticsPreset ParkTheBus;
  public static TacticsPreset AllOutAttack;
  public static TacticsPreset Starting;
  private static TacticsPreset LastSelected;
  private static bool HasBeenSet;
  private static Dictionary<string, PresetFromJSON> loadedPresets;

  public static void InitPresetInstructions(cTactics.Instructions toClone)
  {
    TacticsPresetController.PlayTheChannels = new TacticsPreset(toClone);
    TacticsPresetController.PlayTheChannels.SetPlayChannels();
    TacticsPresetController.FromTheBack = new TacticsPreset(toClone);
    TacticsPresetController.FromTheBack.SetFromTheBack();
    TacticsPresetController.HighPress = new TacticsPreset(toClone);
    TacticsPresetController.HighPress.SetHighPress();
    TacticsPresetController.HoldTheBall = new TacticsPreset(toClone);
    TacticsPresetController.HoldTheBall.SetHoldBall();
    TacticsPresetController.CounterAttack = new TacticsPreset(toClone);
    TacticsPresetController.CounterAttack.SetCounterAttack();
    TacticsPresetController.ParkTheBus = new TacticsPreset(toClone);
    TacticsPresetController.ParkTheBus.SetParkTheBus();
    TacticsPresetController.AllOutAttack = new TacticsPreset(toClone);
    TacticsPresetController.AllOutAttack.SetAllOutAttack();
    TacticsPresetController.Starting = new TacticsPreset(toClone);
    TacticsPresetController.HasBeenSet = false;
    TextAsset textAsset = (TextAsset) null;
    if ((Object) textAsset != (Object) null)
    {
      TacticsPresetController.UpdateFromJson(textAsset.ToString());
    }
    else
    {
      if (TacticsPresetController.loadedPresets == null)
        return;
      foreach (KeyValuePair<string, PresetFromJSON> loadedPreset in TacticsPresetController.loadedPresets)
        TacticsPresetController.UpdateFromJson(loadedPreset.Value);
    }
  }

  public static TacticsPreset GetTacticsPreset(TacticsStrategy strategy)
  {
    TacticsPreset tacticsPreset;
    switch (strategy)
    {
      case TacticsStrategy.Custom:
        tacticsPreset = TacticsPresetController.Starting;
        break;
      case TacticsStrategy.PlayTheChannels:
        tacticsPreset = TacticsPresetController.PlayTheChannels;
        break;
      case TacticsStrategy.FromTheBack:
        tacticsPreset = TacticsPresetController.FromTheBack;
        break;
      case TacticsStrategy.HighPress:
        tacticsPreset = TacticsPresetController.HighPress;
        break;
      case TacticsStrategy.HoldTheBall:
        tacticsPreset = TacticsPresetController.HoldTheBall;
        break;
      case TacticsStrategy.CounterAttack:
        tacticsPreset = TacticsPresetController.CounterAttack;
        break;
      case TacticsStrategy.ParkTheBus:
        tacticsPreset = TacticsPresetController.ParkTheBus;
        break;
      case TacticsStrategy.AllOutAttack:
        tacticsPreset = TacticsPresetController.AllOutAttack;
        break;
      default:
        tacticsPreset = (TacticsPreset) null;
        break;
    }
    return tacticsPreset;
  }

  public static TacticsStrategy CalculateSelectedPreset(cTactics.Instructions instructions)
  {
    if (TacticsPresetController.IsPresetInstructions(instructions, TacticsPresetController.PlayTheChannels))
      return TacticsStrategy.PlayTheChannels;
    if (TacticsPresetController.IsPresetInstructions(instructions, TacticsPresetController.FromTheBack))
      return TacticsStrategy.FromTheBack;
    if (TacticsPresetController.IsPresetInstructions(instructions, TacticsPresetController.HighPress))
      return TacticsStrategy.HighPress;
    if (TacticsPresetController.IsPresetInstructions(instructions, TacticsPresetController.HoldTheBall))
      return TacticsStrategy.HoldTheBall;
    if (TacticsPresetController.IsPresetInstructions(instructions, TacticsPresetController.CounterAttack))
      return TacticsStrategy.CounterAttack;
    if (TacticsPresetController.IsPresetInstructions(instructions, TacticsPresetController.ParkTheBus))
      return TacticsStrategy.ParkTheBus;
    return TacticsPresetController.IsPresetInstructions(instructions, TacticsPresetController.AllOutAttack) ? TacticsStrategy.AllOutAttack : TacticsStrategy.Custom;
  }

  private static bool IsPresetInstructions(cTactics.Instructions instructions, TacticsPreset preset)
  {
    return (int) instructions.mentality.value == (int) preset.Mentality && (int) instructions.tempoid.value == (int) preset.Tempo && (int) instructions.width.value == (int) preset.Width && (int) instructions.formationFluidityid.value == (int) preset.formationFluidity && (int) instructions.passingstyleid.value == (int) preset.PassingStyle && (int) instructions.attackingstyle.value == (int) preset.AttackingStyle && (int) instructions.attforwards.value == (int) preset.Forwards && (int) instructions.attwingers.value == (int) preset.WidePlay && (int) instructions.pressingid.value == (int) preset.Pressing && (int) instructions.tacklingstyle.value == (int) preset.TacklingStyle && (int) instructions.backline.value == (int) preset.BackLine;
  }

  public static void ApplyInstructions(TacticsPreset toApply, ref cTactics tactics)
  {
    if (!TacticsPresetController.HasBeenSet)
      TacticsPresetController.InitPresetInstructions(tactics.inst);
    tactics.inst.mentality.ModifyValue(toApply.Mentality);
    tactics.inst.tempoid.ModifyValue(toApply.Tempo);
    tactics.inst.width.ModifyValue(toApply.Width);
    tactics.inst.formationFluidityid.ModifyValue(toApply.formationFluidity);
    tactics.inst.passingstyleid.ModifyValue(toApply.PassingStyle);
    tactics.inst.attackingstyle.ModifyValue(toApply.AttackingStyle);
    tactics.inst.attforwards.ModifyValue(toApply.Forwards);
    tactics.inst.attwingers.ModifyValue(toApply.WidePlay);
    tactics.inst.pressingid.ModifyValue(toApply.Pressing);
    tactics.inst.tacklingstyle.ModifyValue(toApply.TacklingStyle);
    tactics.inst.backline.ModifyValue(toApply.BackLine);
    tactics.inst.counterattack = toApply.CounterAttack;
    tactics.inst.sweeperKeeper = toApply.sweeperKeeper;
    tactics.inst.workrateid.ModifyValue(toApply.workRate);
    tactics.inst.creativity.ModifyValue(toApply.creativity);
    tactics.inst.attbuildupplay.ModifyValue(toApply.buildUpPlay);
    tactics.inst.timewasting.ModifyValue(toApply.timeWasting);
    TacticsController.Instance.hasFormationBeenAltered = false;
    TacticsController.Instance.hasLineupBeenChanged = false;
    TacticsController.Instance.haveInstructionsBeenChanged = false;
    TacticsController.Instance.havePositionsBeenChanged = false;
    if (TacticsController.IsMatchTactics)
      SeController.instance.ApplyTacticsChanges();
    TacticsPresetController.LastSelected = toApply;
  }

  public static void UpdateCustomPreset()
  {
    TacticsPresetController.Starting = new TacticsPreset(TacticsController.GetInstance().GetPlayerIDTactics().inst);
  }

  private static void UpdateSavedPresets(PresetFromJSON toUpdate)
  {
    if (TacticsPresetController.loadedPresets == null)
      TacticsPresetController.loadedPresets = new Dictionary<string, PresetFromJSON>();
    if (toUpdate == null)
      return;
    if (!TacticsPresetController.loadedPresets.ContainsKey(toUpdate.TranslationKey))
      TacticsPresetController.loadedPresets.Add(toUpdate.TranslationKey, toUpdate);
    else
      TacticsPresetController.loadedPresets[toUpdate.TranslationKey] = toUpdate;
  }

  private static void UpdateFromJson(PresetFromJSON toUpdateWith)
  {
    if (TacticsPresetController.loadedPresets != null)
      TacticsPresetController.loadedPresets = new Dictionary<string, PresetFromJSON>();
    TacticsPresetController.UpdateSavedPresets(toUpdateWith);
    if (toUpdateWith.TranslationKey == "Play the channels")
      TacticsPresetController.PlayTheChannels.UpdateFromJSON(toUpdateWith);
    else if (toUpdateWith.TranslationKey == "From the back")
      TacticsPresetController.FromTheBack.UpdateFromJSON(toUpdateWith);
    else if (toUpdateWith.TranslationKey == "High press")
      TacticsPresetController.HighPress.UpdateFromJSON(toUpdateWith);
    else if (toUpdateWith.TranslationKey == "Hold the ball")
      TacticsPresetController.HoldTheBall.UpdateFromJSON(toUpdateWith);
    else if (toUpdateWith.TranslationKey == "Counter attack")
      TacticsPresetController.CounterAttack.UpdateFromJSON(toUpdateWith);
    else if (toUpdateWith.TranslationKey == "Park the bus")
    {
      TacticsPresetController.ParkTheBus.UpdateFromJSON(toUpdateWith);
    }
    else
    {
      if (!(toUpdateWith.TranslationKey == "All out attack"))
        return;
      TacticsPresetController.AllOutAttack.UpdateFromJSON(toUpdateWith);
    }
  }

  public static void UpdateFromJson(string json)
  {
    List<PresetFromJSON> presetFromJsonList = JsonConvert.DeserializeObject<List<PresetFromJSON>>(json);
    for (int index = 0; index < presetFromJsonList.Count; ++index)
      TacticsPresetController.UpdateFromJson(presetFromJsonList[index]);
  }
}
