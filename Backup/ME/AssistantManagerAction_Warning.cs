// Decompiled with JetBrains decompiler
// Type: ME.AssistantManagerAction_Warning
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace ME;

public class AssistantManagerAction_Warning : AssistantManagerAction
{
  public string Message = "";

  public AssistantManagerAction_Warning(
    int actionWeight,
    float time,
    string message,
    ShoutContent content,
    AssManTeam.Mood m)
  {
    this.ActionWeight = actionWeight;
    this.TimeSuggested = time;
    this.Message = message;
    this.warningContent = content;
    this.ShoutMood = m;
  }

  public override ActionType GetActionType() => ActionType.Warning;

  public override string GetMessageToDisplay() => this.Message;

  public override string GetMessageKey() => this.warningContent.ToPreComputeString();

  public override string GetConfirmButtonText() => "Dismiss";

  public override bool IsAdvice() => true;
}
