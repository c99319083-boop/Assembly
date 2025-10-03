// Decompiled with JetBrains decompiler
// Type: AssistantManager_MiscPlayerWarnings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using System.Collections.Generic;

#nullable disable
public class AssistantManager_MiscPlayerWarnings
{
  public void PerformMatchAnalysis()
  {
    this.PerformCardCheck();
    this.PerformInjuryCheck();
  }

  public void PerformCardCheck()
  {
    if ((double) SeController.instance.match.time < 3600.0 || !TacticsController.Instance.SubsLeft())
      return;
    TeamEventData eventData = MatchEventManager.Instance.GetEventData(SeController.instance.match.managedTeam);
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[SeController.instance.match.managedTeam].players)
    {
      if (eventData.GetYellowCards(player.Key) > 0 && eventData.GetWarnings(player.Key) > 0)
        AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(5, SeController.instance.match.time, AssistantManagerText.GetCardWarningText(Game.playerData(player.Value.attributes.id).GetSurname(true)), ShoutContent.Card, AssManTeam.Mood.Advice));
    }
  }

  public void PerformInjuryCheck()
  {
    if (!TacticsController.Instance.SubsLeft())
      return;
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[SeController.instance.match.managedTeam].players)
    {
      if (player.Value.isInjured)
        AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(500, SeController.instance.match.time, AssistantManagerText.GetInjuryWarningText(Game.playerData(player.Value.attributes.id).GetSurname(true)), ShoutContent.Injury, AssManTeam.Mood.Angry));
    }
  }

  public void PerformInitialCheck()
  {
    SeController.instance.InitOppositionTacticsForAnalysis();
    cTactics.Instructions inst = TacticsOpposition.Instance.OppTactics.inst;
    string name = FormationData.Formations[(int) inst.formationid].Name;
    int defence = 0;
    int attack = 0;
    if (inst.mentality.value == (byte) 1)
      defence += 2;
    else if (inst.mentality.value == (byte) 2)
      ++defence;
    else if (inst.mentality.value != (byte) 3)
    {
      if (inst.mentality.value == (byte) 4)
        ++attack;
      else if (inst.mentality.value == (byte) 5)
        attack += 2;
    }
    if (inst.attforwards.value == (byte) 3)
      ++attack;
    if (inst.backline.value == (byte) 3)
      defence += 2;
    else if (inst.backline.value == (byte) 1)
      ++defence;
    if (inst.tacklingstyle.value == (byte) 5)
      attack += 2;
    else if (inst.tacklingstyle.value == (byte) 4)
      ++attack;
    if (inst.pressingid.value == (byte) 2)
      ++defence;
    if (inst.attmidfielders.value == (byte) 3)
      ++attack;
    AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(10, 0.0f, AssistantManagerText.GetPreMatchFormationComment(name, attack, defence), ShoutContent.PreMatchFormationCheck, AssManTeam.Mood.Neutral));
  }
}
