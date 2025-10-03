// Decompiled with JetBrains decompiler
// Type: ME.AssistantManagerAction_SwapPlayerFautige
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace ME;

public class AssistantManagerAction_SwapPlayerFautige : AssistantManagerAction
{
  private int PlayerToSwapOut = -1;
  private int PlayerToSwapWith = -1;
  private bool suggestedPlayerToSwapWith;
  private List<int> swapIds;

  public AssistantManagerAction_SwapPlayerFautige(
    int weight,
    float timeSuggested,
    int player,
    int toSwapWith = -1,
    List<int> swapIDs = null)
  {
    this.PlayerToSwapOut = player;
    this.TimeSuggested = timeSuggested;
    this.ActionWeight = weight;
    if (toSwapWith == -1)
      return;
    this.PlayerToSwapWith = toSwapWith;
    this.suggestedPlayerToSwapWith = true;
    this.swapIds = swapIDs;
  }

  public override string GetMessageKey()
  {
    StringBuilderHelper.StartBuilder(this.PlayerToSwapWith.ToString());
    StringBuilderHelper.AppendToBuilder(" ");
    StringBuilderHelper.AppendToBuilder(this.GetActionType().ToString());
    return StringBuilderHelper.FinishBuilder();
  }

  public override string GetMessageToDisplay()
  {
    return !this.suggestedPlayerToSwapWith ? Game.playerData(this.PlayerToSwapOut).Name + " is tired, you might want to swap them out." : $"{Game.playerData(this.PlayerToSwapOut).Name} is tired, you might want to swap them out with {Game.playerData(this.PlayerToSwapWith).Name}.";
  }

  public override ActionType GetActionType() => ActionType.SwapPlayerFautige;

  public override string GetConfirmButtonText()
  {
    return this.suggestedPlayerToSwapWith ? "Swap Players" : "Open Tactics";
  }
}
