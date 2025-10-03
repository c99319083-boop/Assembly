// Decompiled with JetBrains decompiler
// Type: TacticsPreset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;

#nullable disable
public class TacticsPreset
{
  public byte Mentality;
  public byte Tempo;
  public byte Width;
  public byte formationFluidity;
  public byte PassingStyle;
  public byte AttackingStyle;
  public byte Forwards;
  public byte WidePlay;
  public byte Pressing;
  public byte TacklingStyle;
  public byte BackLine;
  public byte workRate;
  public byte creativity;
  public byte buildUpPlay;
  public byte timeWasting;
  public bool CounterAttack;
  public bool sweeperKeeper;
  public string PresetNameKey = "";
  public string PresetDescKey = "";

  public void UpdateFromJSON(PresetFromJSON preset)
  {
    this.Mentality = preset.Mentality;
    this.Tempo = preset.Tempo;
    this.Width = preset.Width;
    this.formationFluidity = preset.Creativity;
    this.PassingStyle = preset.Passing;
    this.AttackingStyle = preset.AttackStyle;
    this.Forwards = preset.Forwards;
    this.WidePlay = preset.Wingers;
    this.Pressing = preset.Pressing;
    this.TacklingStyle = preset.Tackling;
    this.BackLine = preset.Backline;
  }

  public override string ToString()
  {
    return StringBuilderHelper.MultiArgumentBuilder(((int) this.Mentality).ToString(), this.Tempo.ToString(), this.Width.ToString(), this.formationFluidity.ToString(), this.PassingStyle.ToString(), this.AttackingStyle.ToString(), this.Forwards.ToString(), this.WidePlay.ToString(), this.Pressing.ToString(), this.TacklingStyle.ToString(), this.BackLine.ToString());
  }

  public TacticsPreset(cTactics.Instructions cloneFrom)
  {
    this.Mentality = cloneFrom.mentality.value;
    this.Tempo = cloneFrom.tempoid.value;
    this.Width = cloneFrom.width.value;
    this.formationFluidity = cloneFrom.formationFluidityid.value;
    this.PassingStyle = cloneFrom.passingstyleid.value;
    this.AttackingStyle = cloneFrom.attackingstyle.value;
    this.Forwards = cloneFrom.attforwards.value;
    this.WidePlay = cloneFrom.attwingers.value;
    this.Pressing = cloneFrom.pressingid.value;
    this.TacklingStyle = cloneFrom.tacklingstyle.value;
    this.BackLine = cloneFrom.backline.value;
    this.buildUpPlay = cloneFrom.attbuildupplay.value;
    this.creativity = cloneFrom.creativity.value;
    this.workRate = cloneFrom.workrateid.value;
    this.CounterAttack = cloneFrom.counterattack;
    this.sweeperKeeper = cloneFrom.sweeperKeeper;
    this.timeWasting = cloneFrom.timewasting.value;
    this.PresetNameKey = "strat-custom";
    this.PresetDescKey = "strat-custom-desc";
  }

  public void SetPlayChannels()
  {
    this.Mentality = (byte) 3;
    this.Tempo = (byte) 2;
    this.Forwards = (byte) 1;
    this.Pressing = (byte) 3;
    this.TacklingStyle = (byte) 3;
    this.BackLine = (byte) 2;
    this.AttackingStyle = (byte) 2;
    this.PassingStyle = (byte) 3;
    this.Width = (byte) 3;
    this.WidePlay = (byte) 2;
    this.formationFluidity = (byte) 1;
    this.PresetNameKey = "strat-playchannels";
    this.PresetDescKey = "strat-playchannels-descrip-1";
  }

  public void SetFromTheBack()
  {
    this.Width = (byte) 3;
    this.Mentality = (byte) 3;
    this.Tempo = (byte) 2;
    this.TacklingStyle = (byte) 3;
    this.BackLine = (byte) 2;
    this.PassingStyle = (byte) 1;
    this.Forwards = (byte) 2;
    this.WidePlay = (byte) 4;
    this.AttackingStyle = (byte) 5;
    this.formationFluidity = (byte) 3;
    this.buildUpPlay = (byte) 1;
    this.PresetNameKey = "strat-fromback";
    this.PresetDescKey = "strat-fromback-descrip";
  }

  public void SetHighPress()
  {
    this.PassingStyle = (byte) 2;
    this.AttackingStyle = (byte) 1;
    this.Forwards = (byte) 1;
    this.WidePlay = (byte) 1;
    this.TacklingStyle = (byte) 3;
    this.Tempo = (byte) 2;
    this.BackLine = (byte) 3;
    this.Width = (byte) 2;
    this.Mentality = (byte) 3;
    this.Pressing = (byte) 3;
    this.workRate = (byte) 3;
    this.buildUpPlay = (byte) 3;
    this.sweeperKeeper = true;
    this.PresetNameKey = "strat-highpress";
    this.PresetDescKey = "strat-highpress-descrip";
  }

  public void SetHoldBall()
  {
    this.Mentality = (byte) 1;
    this.AttackingStyle = (byte) 1;
    this.Forwards = (byte) 2;
    this.WidePlay = (byte) 4;
    this.Tempo = (byte) 1;
    this.formationFluidity = (byte) 1;
    this.TacklingStyle = (byte) 3;
    this.Pressing = (byte) 1;
    this.Width = (byte) 1;
    this.BackLine = (byte) 1;
    this.creativity = (byte) 1;
    this.buildUpPlay = (byte) 1;
    this.PresetNameKey = "strat-holdball";
    this.PresetDescKey = "strat-holdball-descrip";
  }

  public void SetCounterAttack()
  {
    this.Mentality = (byte) 2;
    this.BackLine = (byte) 1;
    this.Width = (byte) 1;
    this.PassingStyle = (byte) 3;
    this.AttackingStyle = (byte) 1;
    this.Tempo = (byte) 3;
    this.formationFluidity = (byte) 3;
    this.Forwards = (byte) 3;
    this.WidePlay = (byte) 3;
    this.Pressing = (byte) 1;
    this.TacklingStyle = (byte) 3;
    this.BackLine = (byte) 1;
    this.buildUpPlay = (byte) 3;
    this.CounterAttack = true;
    this.PresetNameKey = "strat-counter";
    this.PresetDescKey = "strat-counter-descrip";
  }

  public void SetParkTheBus()
  {
    this.Width = (byte) 1;
    this.Tempo = (byte) 3;
    this.WidePlay = (byte) 3;
    this.Forwards = (byte) 3;
    this.BackLine = (byte) 1;
    this.TacklingStyle = (byte) 5;
    this.Mentality = (byte) 1;
    this.Pressing = (byte) 1;
    this.formationFluidity = (byte) 2;
    this.PassingStyle = (byte) 4;
    this.creativity = (byte) 1;
    this.buildUpPlay = (byte) 1;
    this.timeWasting = (byte) 2;
    this.PresetNameKey = "strat-bus";
    this.PresetDescKey = "strat-bus-descrip";
  }

  public void SetAllOutAttack()
  {
    this.Mentality = (byte) 5;
    this.Tempo = (byte) 3;
    this.formationFluidity = (byte) 3;
    this.PassingStyle = (byte) 3;
    this.AttackingStyle = (byte) 2;
    this.Forwards = (byte) 3;
    this.WidePlay = (byte) 3;
    this.Pressing = (byte) 3;
    this.BackLine = (byte) 3;
    this.TacklingStyle = (byte) 4;
    this.creativity = (byte) 3;
    this.buildUpPlay = (byte) 3;
    this.sweeperKeeper = true;
    this.timeWasting = (byte) 1;
    this.Width = (byte) 3;
    this.PresetNameKey = "strat-allattack";
    this.PresetDescKey = "strat-allattack-descrip";
  }
}
