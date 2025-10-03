// Decompiled with JetBrains decompiler
// Type: ME.AssistantManagerAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace ME;

public class AssistantManagerAction
{
  public int ActionWeight = -1;
  public float TimeSuggested;
  private Action primaryAction;
  private Action secondaryAction;
  private bool hasPrimaryAction;
  private bool hasSecondaryAction;
  private string primaryActionText = "";
  private string secondaryActionText = "";
  public ShoutContent warningContent;
  public AssManTeam.Mood ShoutMood;

  public virtual string GetMessageToDisplay() => "";

  public virtual string GetMessageKey() => "";

  public virtual ActionType GetActionType() => ActionType.None;

  public virtual string GetConfirmButtonText() => "Make Change";

  public bool HasPrimaryAction() => this.hasPrimaryAction;

  public bool HasSecondaryAction() => this.hasSecondaryAction;

  public void PerformPrimaryAction()
  {
    Action primaryAction = this.primaryAction;
    if (primaryAction == null)
      return;
    primaryAction();
  }

  public void PerformSecondaryAction()
  {
    Action secondaryAction = this.secondaryAction;
    if (secondaryAction == null)
      return;
    secondaryAction();
  }

  public string GetPrimaryActionText() => this.primaryActionText;

  public string GetSecondaryActionText() => this.secondaryActionText;

  public void SetPrimaryAction(string text, Action toPerform)
  {
    this.primaryAction = toPerform;
    this.primaryActionText = text;
    this.hasPrimaryAction = true;
  }

  public void SetSecondaryAction(string text, Action toPerform)
  {
    this.secondaryAction = toPerform;
    this.secondaryActionText = text;
    this.hasSecondaryAction = true;
  }

  public virtual bool IsAdvice() => false;
}
