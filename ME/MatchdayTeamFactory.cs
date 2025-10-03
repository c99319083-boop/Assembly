// Decompiled with JetBrains decompiler
// Type: ME.MatchdayTeamFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System;

#nullable disable
namespace ME;

public abstract class MatchdayTeamFactory
{
  protected abstract void SetTeamInfo(FixtureInformation.TeamData teamInfo);

  protected abstract bool IsUserTeam();

  protected abstract void SetPlayer(PlayerData player);

  protected abstract byte GetPlayerFitness();

  protected abstract byte GetPlayerMorale();

  protected abstract PlayerTeamCohesion GetPlayerTeamCohesion();

  protected abstract byte GetPlayerSquadNumber();

  public FixtureInformation.TeamData Create(Team tm, Fixture fixture)
  {
    FixtureInformation.TeamData teamInfo = new FixtureInformation.TeamData();
    int teamId = (int) tm.teamID;
    teamInfo.players = new ME.Data.PlayerData[tm.lineup.Length + 1];
    this.SetTeamInfo(teamInfo);
    for (int index1 = 0; index1 < tm.lineup.Length; ++index1)
    {
      int num1 = tm.lineup[index1];
      PlayerData playerData = Game.playerData(tm.lineup[index1]);
      this.SetPlayer(playerData);
      teamInfo.players[index1 + 1] = new ME.Data.PlayerData();
      ME.Data.PlayerData player = teamInfo.players[index1 + 1];
      player.id = num1;
      player.foreName = playerData.Forename;
      player.surName = playerData.GetSurname();
      player.shortName = playerData.ShortName;
      player.kitName = playerData.GetSurname();
      player.pos = playerData.Position;
      player.preferredPosition = playerData.PreferredPosition;
      player.injType = 0;
      player.foot = new string[3]{ "r", "l", "b" }[(int) playerData.Foot];
      player.rating = (int) playerData.CacheRating;
      player.fitness.value = (float) this.GetPlayerFitness();
      if (teamInfo.isAI && fixture.competitiontype == eCompetitionType.Friendly)
        player.fitness.value -= 10f;
      player.skinColour = (int) playerData.SkinColour;
      player.hairStyle = (int) playerData.HairStyle;
      player.hairColour = (int) playerData.HairColour;
      player.facialHair = (int) playerData.FacialHair;
      player.longSleeves = (double) UnityEngine.Random.value > 0.800000011920929;
      int height = (int) playerData.Height;
      if (height > 0)
        player.height = (float) height / 100f;
      int weight = (int) playerData.Weight;
      if (weight > 0)
        player.weight = (float) weight;
      player.number = (int) this.GetPlayerSquadNumber();
      if (App.instance.matchdayBoost != null && App.instance.matchdayBoost.GetSelectedPreMatchBoostPlayers().Contains(num1))
      {
        float num2 = App.instance.matchdayBoost.GetSelectedPreMatchBoostAmount() / 2f;
        player.rating += (int) ((double) player.rating * ((double) num2 / 100.0));
        player.rating = Math.Min(player.rating, 99);
      }
      PlayerAttributes attributesForMatchEngine = Attribs.GetAttributesForMatchEngine(playerData);
      if (Game.debugForceResults != Game.DebugForceResults.OFF && fixture.IsForClub(teamId))
      {
        switch (Game.debugForceResults)
        {
          case Game.DebugForceResults.WIN:
            for (int index2 = 0; index2 < attributesForMatchEngine.attrs.Length; ++index2)
              attributesForMatchEngine.attrs[index2] = !this.IsUserTeam() ? 7.5 : 15.0;
            break;
          case Game.DebugForceResults.LOSE:
            for (int index3 = 0; index3 < attributesForMatchEngine.attrs.Length; ++index3)
              attributesForMatchEngine.attrs[index3] = !this.IsUserTeam() ? 15.0 : 7.5;
            break;
        }
      }
      float num3 = (float) this.GetPlayerMorale();
      if (Game.instance.Random.GetRand(0, 10) < 3)
        num3 = (float) (10 - Game.instance.Random.GetRand() % (11 - (int) playerData.Morale));
      float num4 = (float) ((double) num3 / 10.0 * 0.25 + 0.75);
      player.aggression.value = (float) Math.Min(attributesForMatchEngine.attrs[0], 20.0);
      player.composure.value = (float) Math.Min(attributesForMatchEngine.attrs[1] * (double) num4, 20.0);
      player.concentration.value = (float) Math.Min(attributesForMatchEngine.attrs[2] * (double) num4, 20.0);
      player.pace.value = (float) Math.Min(attributesForMatchEngine.attrs[4], 20.0);
      player.strength.value = (float) Math.Min(attributesForMatchEngine.attrs[5], 20.0);
      player.aerialAbility.value = (float) Math.Min(attributesForMatchEngine.attrs[6], 20.0);
      player.leadership.value = (float) Math.Min(attributesForMatchEngine.attrs[8] * (double) num4, 20.0);
      player.positioning.value = attributesForMatchEngine.isKeeper ? (float) Math.Min(attributesForMatchEngine.attrs[15] * (double) num4, 20.0) : (float) Math.Min(attributesForMatchEngine.attrs[12] * (double) num4, 20.0);
      player.commandOfArea.value = attributesForMatchEngine.isKeeper ? (float) Math.Min(attributesForMatchEngine.attrs[10] * (double) num4, 20.0) : 0.0f;
      player.distribution.value = attributesForMatchEngine.isKeeper ? (float) Math.Min(attributesForMatchEngine.attrs[11] * (double) num4, 20.0) : 0.0f;
      player.handling.value = attributesForMatchEngine.isKeeper ? (float) Math.Min(attributesForMatchEngine.attrs[12] * (double) num4, 20.0) : 0.0f;
      player.oneOnOnes.value = attributesForMatchEngine.isKeeper ? (float) Math.Min(attributesForMatchEngine.attrs[13] * (double) num4, 20.0) : 0.0f;
      player.shotStopping.value = attributesForMatchEngine.isKeeper ? (float) Math.Min(attributesForMatchEngine.attrs[14] * (double) num4, 20.0) : 0.0f;
      player.savingPenalties.value = attributesForMatchEngine.isKeeper ? (float) Math.Min(attributesForMatchEngine.attrs[16 /*0x10*/] * (double) num4, 20.0) : 0.0f;
      player.flair.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[7] * (double) num4, 20.0);
      player.marking.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[10] * (double) num4, 20.0);
      player.tackling.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[11] * (double) num4, 20.0);
      player.creativity.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[13] * (double) num4, 20.0);
      player.movement.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[14] * (double) num4, 20.0);
      player.finishing.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[15] * (double) num4, 20.0);
      player.dribbling.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[16 /*0x10*/] * (double) num4, 20.0);
      player.longshots.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[17] * (double) num4, 20.0);
      player.crossing.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[18] * (double) num4, 20.0);
      player.control.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[19] * (double) num4, 20.0);
      player.longPassing.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[20] * (double) num4, 20.0);
      player.passing.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[21] * (double) num4, 20.0);
      player.corners.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[22] * (double) num4, 20.0);
      player.freekicks.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[23] * (double) num4, 20.0);
      player.penalties.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[24] * (double) num4, 20.0);
      if (tm.workrate == (byte) 2)
      {
        player.stamina.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[25] * (double) num4, 20.0);
        player.workRate.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[27] * (double) num4, 20.0);
      }
      else if (tm.workrate == (byte) 1)
      {
        player.stamina.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[25] * (double) num4 * 1.0499999523162842, 20.0);
        player.workRate.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[27] * (double) num4 * 0.949999988079071, 20.0);
      }
      else if (tm.workrate == (byte) 3)
      {
        player.stamina.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[25] * (double) num4 * 0.949999988079071, 20.0);
        player.workRate.value = attributesForMatchEngine.isKeeper ? 0.0f : (float) Math.Min(attributesForMatchEngine.attrs[27] * (double) num4 * 1.0499999523162842, 20.0);
      }
      if (App.instance.matchdayBoost != null && App.instance.matchdayBoost.GetSelectedPreMatchBoostPlayers().Contains(num1))
      {
        float multiplier = (float) (1.0 + (double) App.instance.matchdayBoost.GetSelectedPreMatchBoostAmount() / 100.0);
        player.MultiplyAllAttributes(multiplier, 20f);
      }
      float num5 = (float) (Game.instance.Random.GetRand() % 20) + 80f;
      if (!UI.GetInstance().instantMatchMode)
      {
        PlayerTeamCohesion playerTeamCohesion = this.GetPlayerTeamCohesion();
        if (playerTeamCohesion != null)
          num5 = (float) playerTeamCohesion.Total;
      }
      float multiplier1 = (float) ((double) num5 / 100.0 * 0.30000001192092896 + 0.699999988079071);
      player.MultiplyAllAttributes(multiplier1, 20f);
    }
    teamInfo.formationID = (int) tm.formationid;
    teamInfo.inst = new cTactics.Instructions();
    teamInfo.inst.attackingstyle.value = tm.attackingstyle;
    teamInfo.inst.captain.value = tm.captain;
    teamInfo.inst.captainid = tm.lineup[(int) tm.captain];
    teamInfo.inst.cornertakerleft.value = tm.cornertakerleft;
    teamInfo.inst.cornertakerleftid = tm.lineup[(int) tm.cornertakerleft];
    teamInfo.inst.cornertakerright.value = tm.cornertakerright;
    teamInfo.inst.cornertakerrightid = tm.lineup[(int) tm.cornertakerright];
    teamInfo.inst.counterattack = tm.counterattack;
    teamInfo.inst.deadballtakerleft.value = tm.deadballtakerleft;
    teamInfo.inst.deadballtakerleftid = tm.lineup[(int) tm.deadballtakerleft];
    teamInfo.inst.deadballtakerright.value = tm.deadballtakerright;
    teamInfo.inst.deadballtakerrightid = tm.lineup[(int) tm.deadballtakerright];
    teamInfo.inst.formationid = tm.formationid;
    teamInfo.inst.menbehindball = tm.menbehindball;
    teamInfo.inst.mentality.value = tm.mentality;
    teamInfo.inst.passingstyleid.value = tm.passingstyleid;
    teamInfo.inst.penaltytaker.value = tm.penaltytaker;
    teamInfo.inst.penaltytakerid = tm.lineup[(int) tm.penaltytaker];
    teamInfo.inst.playoffside = tm.playoffside;
    teamInfo.inst.pressingid.value = tm.pressingid;
    teamInfo.inst.tacklingstyle.value = tm.tacklingstyle;
    teamInfo.inst.tempoid.value = tm.tempoid;
    teamInfo.inst.tightmarking = tm.tightmarking;
    teamInfo.inst.useplaymaker = tm.useplaymaker;
    teamInfo.inst.usetargetman = tm.usetargetman;
    teamInfo.inst.width.value = tm.width;
    teamInfo.inst.creativity.value = tm.creativity;
    teamInfo.inst.backline.value = tm.backline;
    teamInfo.inst.attforwards.value = tm.attforwards;
    teamInfo.inst.attmidfielders.value = tm.attmidfielders;
    teamInfo.inst.attwingers.value = tm.attwingers;
    teamInfo.inst.attbuildupplay.value = tm.attbuildUpPlay;
    teamInfo.inst.timewasting.value = tm.timeWasting;
    teamInfo.inst.sweeperKeeper = tm.sweeperKeeper;
    teamInfo.inst.workrateid.value = tm.workrate;
    teamInfo.inst.formationFluidityid.value = tm.formationFluidity;
    teamInfo.inst.plyrinst = new int[tm.plyrinst.Length];
    for (int index = 0; index < tm.plyrinst.Length; ++index)
      teamInfo.inst.plyrinst[index] = tm.plyrinst[index];
    teamInfo.inst.playerRoles = new cTactics.TacticsRole[11];
    for (int index = 0; index < tm.playerRoles.Length; ++index)
      teamInfo.inst.playerRoles[index] = new cTactics.TacticsRole(tm.playerRoles[index]);
    return teamInfo;
  }
}
