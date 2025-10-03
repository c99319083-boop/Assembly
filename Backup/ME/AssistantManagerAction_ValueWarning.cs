// Decompiled with JetBrains decompiler
// Type: ME.AssistantManagerAction_ValueWarning
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace ME;

public class AssistantManagerAction_ValueWarning : AssistantManagerAction
{
  private float value;
  private string message = "";
  private int player = -1;
  private bool isPercentage;
  private string postNumberText = "";
  public new ShoutContent warningContent;

  public AssistantManagerAction_ValueWarning(
    float value,
    string message,
    int player,
    int weight,
    ShoutContent content,
    bool isPercentage = true,
    string postNumberMessage = "")
  {
    this.value = value;
    this.message = message;
    this.player = player;
    this.ActionWeight = weight;
    this.isPercentage = isPercentage;
    this.postNumberText = this.postNumberText;
    this.warningContent = content;
  }

  public override string GetMessageKey()
  {
    return this.player == -1 ? this.warningContent.ToPreComputeString() + (Mathf.RoundToInt(this.value / 15f) * 15).ToString() : this.warningContent.ToPreComputeString() + Game.playerData(this.player).FullName + (Mathf.RoundToInt(this.value / 15f) * 15).ToString();
  }

  public override string GetMessageToDisplay()
  {
    if (this.player == -1)
      return this.message + this.value.ToString("0.00") + this.GetSymbol() + this.postNumberText;
    return Game.playerData(this.player).FullName + this.message + this.value.ToString("0.00") + this.GetSymbol() + this.postNumberText;
  }

  public override ActionType GetActionType() => ActionType.Warning;

  public override string GetConfirmButtonText() => "Dismiss";

  private string GetSymbol() => this.isPercentage ? "%" : "";
}
