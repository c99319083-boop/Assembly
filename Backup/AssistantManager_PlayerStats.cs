// Decompiled with JetBrains decompiler
// Type: AssistantManager_PlayerStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System.Collections.Generic;

#nullable disable
public class AssistantManager_PlayerStats
{
  private float passSuccessWarningPoint = 50f;
  private int minimumNumberOfPasses = 5;
  private float ratingsDifferenceForWarning = 15f;
  private float averageChallengeWin;
  private float challengeWarningThreshold = 15f;

  public void PerformCheck() => this.PerformRatingsCheck();

  private void PerformRatingsCheck()
  {
    Dictionary<cPlayer, float> dictionary = new Dictionary<cPlayer, float>();
    float num1 = 0.0f;
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[SeController.instance.match.managedTeam].players)
    {
      if (player.Key != 1)
      {
        float displayRating = (float) Game.playerData(player.Value.attributes.id).DisplayRating;
        num1 += displayRating;
        dictionary.Add(player.Value, displayRating);
      }
    }
    float num2 = num1 / (float) dictionary.Count;
    float num3 = 0.0f;
    cPlayer cPlayer = (cPlayer) null;
    foreach (KeyValuePair<cPlayer, float> keyValuePair in dictionary)
    {
      if ((double) keyValuePair.Value < (double) num2 - (double) this.ratingsDifferenceForWarning)
      {
        float num4 = num2 - keyValuePair.Value;
        if ((double) num4 > (double) num3)
        {
          num3 = num4;
          cPlayer = keyValuePair.Key;
        }
      }
    }
    if (cPlayer == null)
      return;
    AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(50, SeController.instance.match.time, AssistantManagerText.GetRatingsText(Game.playerData(cPlayer.attributes.id).GetSurname(true)), ShoutContent.Rating, AssManTeam.Mood.Advice));
  }

  private void PerformChallengesCheck()
  {
    Dictionary<cPlayer, float> dictionary = new Dictionary<cPlayer, float>();
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[SeController.instance.match.managedTeam].players)
    {
      if (player.Key != 1)
      {
        int challengesWonData = MatchEventManager.Instance.GetChallengesWonData(SeController.instance.match.managedTeam, player.Key);
        int challengesLostData = MatchEventManager.Instance.GetChallengesLostData(SeController.instance.match.managedTeam, player.Key);
        int num1 = challengesWonData + challengesLostData;
        if (num1 > 0)
        {
          float num2 = (float) ((double) challengesWonData / (double) num1 * 100.0);
          dictionary.Add(player.Value, num2);
          this.averageChallengeWin += num2;
        }
      }
    }
    if ((double) this.averageChallengeWin <= 0.0)
      return;
    this.averageChallengeWin /= (float) dictionary.Count;
    foreach (KeyValuePair<cPlayer, float> keyValuePair in dictionary)
      ;
  }
}
