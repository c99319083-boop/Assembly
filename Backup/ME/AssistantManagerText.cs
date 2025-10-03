// Decompiled with JetBrains decompiler
// Type: ME.AssistantManagerText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ME;

public class AssistantManagerText
{
  public static bool HasRemovedReferencesToSubs = false;
  private static string evenMatch1 = "am-evenmatch1";
  private static string evenMatch2 = "am-evenmatch2";
  private static string evenMatch3 = "am-evenmatch3";
  private static List<string> EvenlyMatchedTeams = new List<string>()
  {
    "We seem to be evenly matched with the opposing team.",
    "With how evenly matched we are, the match could go either way.",
    "Our team is similar in skill to the opposing team."
  };
  private static string playerAdv1 = "am-playeradv1";
  private static string playerAdv2 = "am-playeradv2";
  private static string playerAdv3 = "am-playeradv3";
  private static List<string> SlightPlayerAdvantage = new List<string>()
  {
    "We've got a slight advantage over the opposing team, with the right tactics we should be able to win.",
    "We seem to be slightly better than the opposing team, however don't get complacent, they could still win.",
    "We've got the edge over the opposing team in terms of skill, the right tactics should see us win."
  };
  private static string oppAdv1 = "am-oppadv1";
  private static string oppAdv2 = "am-oppadv2";
  private static string oppAdv3 = "am-oppadv3";
  private static List<string> SlightOpponentAdvantage = new List<string>()
  {
    "Our opponent has a slight advantage over us, we'll have to play smart in order to get the win.",
    "We're slightly outclassed by the opponent, we'll have to use the right tactics to come out on top.",
    "The opponent has a slight edge on us, however a win isn't impossible."
  };
  private static string playerLrgAdv1 = "am-playerlrgadv1";
  private static string playerLrgAdv2 = "am-playerlrgadv2";
  private static List<string> LargePlayerAdvantage = new List<string>()
  {
    "We're significantly better than the opposing team, this should be a walk in the park.",
    "We've got a large advantage over the opposing team, the match shouldn't pose too much trouble."
  };
  private static string oppLrgAdv1 = "am-opplrgadv1";
  private static string oppLrgAdv2 = "am-opplrgadv2";
  private static List<string> LargeOpponentAdvantage = new List<string>()
  {
    "The opposing team is significantly better than us, a win will be hard to get so maybe focus on defence and hold them to a draw.",
    "Our opponents have a large advantage over us, maybe it would be better to focus on defence and hold them to a draw."
  };
  private static string performingWellAdv1 = "am-perfwelladv1";
  private static string performingWellAdv2 = "am-perfwelladv2";
  private static List<string> PerformingWellAdvantage = new List<string>()
  {
    "We're performing well, given our advantage in terms of skill, its to be expected.",
    "We're outperforming the opposing team. With our advantage in skill its not unexpected."
  };
  private static string performingSimilarAdv1 = "am-perfsimadv1";
  private static string performingSimilarAdv2 = "am-perfsimadv2";
  private static List<string> PerformingSimilarAdvantage = new List<string>()
  {
    "We're performing at a similar level to the opposing team, with our advantage in ratings we should be performing better.",
    "We're pretty evenly matched with the opposition at the moment, however we should be performing better."
  };
  private static string performingPoorlyAdv1 = "am-perfpooradv1";
  private static string performingPoorlyAdv2 = "am-perfpooradv1";
  private static List<string> PerformingPoorlyAdvantage = new List<string>()
  {
    "We're performing poorly despite our advantage in terms of skill.",
    "Despite our advantage in skill, the opponent is outplaying us."
  };
  private static string performingWellEven1 = "am-perfwelleven1";
  private static string performingWellEven2 = "am-perfwelleven2";
  private static List<string> PerformingWellEven = new List<string>()
  {
    "Even with our even match in terms of skill, we're out performing our opponents.",
    "We're performing well against the opposition, given the even matchup this is good news."
  };
  private static string performingSimilarEven1 = "am-perfsimilareven1";
  private static string performingSimilarEven2 = "am-perfsimilareven2";
  private static List<string> PerformingSimilarEven = new List<string>()
  {
    "We're performing at a similar level to the opposing team, with the similarities in skill we might need a tactical change to get ahead.",
    "We're performing similarly to the opposition, we may need different tactics to get the edge on them."
  };
  private static string performingPoorEven1 = "am-perfpooreven1";
  private static string performingPoorEven2 = "am-perfpooreven2";
  private static List<string> PerformingPoorlyEven = new List<string>()
  {
    "Our opponent is outperforming us despite the similarities in skill, perhaps looking at their tactics and changing ours to counter them could help.",
    "We're being beaten by the opposition despite being at a similar skill level, maybe a change in tactics or players would help."
  };
  private static string performingWellDis1 = "am-perfwelldis1";
  private static string performingWellDis2 = "am-perfwelldis2";
  private static List<string> PerformingWellDisadvantage = new List<string>()
  {
    "Despite our disadvantage in terms of skill, we're outperforming the opposing team.",
    "We're performing well against the opposition despite being the underdog."
  };
  private static string performingEvenDis1 = "am-perfevendis1";
  private static string performingEvenDis2 = "am-perfevendis2";
  private static List<string> PerformingSimilarDisadvantage = new List<string>()
  {
    "Even with our disadvantage we're performing at a similar level to the opposition.",
    "We're performing at a similar level to the opposition."
  };
  private static string performingPoorlyDis1 = "am-perfpoordis1";
  private static string performingPoorlyDis2 = "am-perfpoordis2";
  private static List<string> PerformingPoorlyDisadvantage = new List<string>()
  {
    "We're performing poorly this match, this is to be expected given our disadvantage in skill.",
    "With the gulf in skill, our poor performance is to be expected. It may be worth sending on less important players to keep the better ones fit for fixtures we can win."
  };
  private static string fixtureFreindly1 = "am-fixturefren1";
  private static string fixtureFreindly2 = "am-fixturefren2";
  private static List<string> Freindly = new List<string>()
  {
    "The match is a friendly so the result doesn't matter, however it would be a good idea to see how to counter this team if we encounter them in a cup.",
    "The match is a friendly, however be careful to not tire out players for important upcoming fixtures."
  };
  private static string fixtureFinal1 = "am-fixturefinal1";
  private static List<string> Final = new List<string>()
  {
    "This is the final of the "
  };
  private static string lowAccuracy1 = "am-lowaccuracy1";
  private static string lowAccuracy2 = "am-lowaccuracy2";
  private static string lowAccuracy3 = "am-lowaccuracy3";
  private static List<string> AccuracyText = new List<string>()
  {
    "Our {area name} have a low shot accuracy, consider changing our tactics to fix this",
    "Our {area name} aren't getting enough shots on target. Perhaps a tactics change will fix this.",
    "Our {area name} are missing alot of their shots, maybe changing instructions could help."
  };
  private static string possessionPoor1 = "am-poorpos1";
  private static string possessionPoor2 = "am-poorpos2";
  private static string possessionPoor3 = "am-poorpos3";
  private static List<string> PossessionStrings = new List<string>()
  {
    " are not getting involved enough in the game.",
    " have a low overall possession.",
    " are not on the ball enough."
  };
  private static string poorTeamPossession1 = "am-poorteampos1";
  private static string poorTeamPossession2 = "am-poorteampos2";
  private static List<string> TeamPossessionStrings = new List<string>()
  {
    "We might want to change up our tactics as our overall team possession in this match is low",
    "Our overall possession is low, perhaps a tactical change would help."
  };
  private static string lowPassSuccess1 = "am-lowpasssuccess1";
  private static string lowPassSuccess2 = "am-lowpasssuccess2";
  private static string lowPassSuccess3 = "am-lowpasssuccess3";
  private static List<string> PassText = new List<string>()
  {
    " has a low pass success rate, consider changing passing style or their player role.",
    " are being intercepted alot, perhaps changing passing style or their player role will help.",
    " are not passing successfully, maybe changing formation could help."
  };
  private static string leftFlankAdv1 = "am-leftflankadv1";
  private static string leftFlankAdv2 = "am-leftflankadv2";
  private static string leftFlankAdv3 = "am-leftflankadv3";
  private static List<string> LeftFlankAdvantage = new List<string>()
  {
    "We appear to have an advantage on the left flank, perhaps attacking down that flank would help us win.",
    "Our players are stronger on the left flank, attacking on that flank would help.",
    "Our left flank is better than theirs, perhaps attacking there would give us the edge."
  };
  private static string leftFlankDis1 = "am-leftflankdis1";
  private static string leftFlankDis2 = "am-leftflankdis2";
  private static List<string> LeftFlankDisadvantage = new List<string>()
  {
    "Our opponent has the advantage on the left flank, perhaps switching to a more defensive formation would help.",
    "The players on our opponents left are better than ours, me might want the be wary of an attack down that flank."
  };
  private static string rightAdv1 = "am-rightadv1";
  private static string rightAdv2 = "am-rightadv2";
  private static string rightAdv3 = "am-rightadv3";
  private static List<string> RightFlankAdvantage = new List<string>()
  {
    "We appear to have an advantage on the left flank, perhaps attacking down that flank would help us win.",
    "Our players are stronger on the left flank, attacking on that flank would help.",
    "We've got an advantage on the right flank, attacking down it could help us score."
  };
  private static string rightDis1 = "am-rightdis1";
  private static string rightDis2 = "am-rightdis2";
  private static List<string> RightFlankDisadvantage = new List<string>()
  {
    "Our opponent has the advantage on the left flank, perhaps switching to a more defensive formation would help.",
    "The players on our opponents right are better than ours, it could give them an easier way to score."
  };
  private static string centerAdv1 = "am-centeradv1";
  private static string centerAdv2 = "am-centeradv2";
  private static string centerAdv3 = "am-centeradv3";
  private static List<string> CenterAdvantage = new List<string>()
  {
    "We appear to have an advantage in the center, perhaps attacking there would help us win.",
    "Our players are stronger in the center, attacking there would help.",
    "Our center is stronger than our opponents, playing the ball down the middle could help us score."
  };
  private static string centerDis1 = "am-centerdis1";
  private static List<string> CenterDisadvantage = new List<string>()
  {
    "Our opponent has the advantage in the center, perhaps switching to a more defensive formation would help."
  };
  private static string defenderDis1 = "am-defenderdis1";
  private static string defenderDis2 = "am-defenderdis2";
  private static string defenderDis3 = "am-defenderdis3";
  private static List<string> DefendersDisadvantage = new List<string>()
  {
    "Perhaps we should switch to a more defensive strategy to compensate for their attackers.",
    "Our defenders aren't confident with facing the opponents attackers.",
    "Our defenders are beign outplayed by the oppositions forwards."
  };
  private static string defenderAdv1 = "am-defenderadv1";
  private static string defenderAdv2 = "am-defenderadv2";
  private static List<string> DefendersAdvantage = new List<string>()
  {
    "Our defenders are confident facing the opponents attackers.",
    "Our defence is holding off the opposition well."
  };
  private static string defendersWellWinning1 = "am-defenderwellwin1";
  private static string defendersWellWinning2 = "am-defenderwellwin2";
  private static List<string> DefendersDoingWellWinning = new List<string>()
  {
    "Our defenders are doing well, if they keep this up we should win the game.",
    "Our defenders are holding off the opposition, if they keep it up we should get an easy win."
  };
  private static string defendersWellDrawing1 = "am-defenderwelldraw1";
  private static string defendersWellDrawing2 = "am-defenderwelldraw2";
  private static List<string> DefendersDoingWellDrawing = new List<string>()
  {
    "Our defenders are doing well, if they can continue to keep the opposition attackers at bay, we can get at least a draw.",
    "Even though its a draw, our defenders are performing well."
  };
  private static string defendersWellLosing1 = "am-defenderwelllose1";
  private static string defendersWellLosing2 = "am-defenderwelllose2";
  private static List<string> DefendersDoingWellLosing = new List<string>()
  {
    "Despite the score, our defenders are performing well.",
    "Our defenders are performing well, without them the score could be even worse."
  };
  private static string defendersPoorWinning1 = "am-defenderpoorwin1";
  private static string defendersPoorWinning2 = "am-defenderpoorwin2";
  private static List<string> DefendersDoingPoorlyWinning = new List<string>()
  {
    "Our defenders are performing poorly despite the score.",
    "Our defenders are performing poorly, hopefully our players up the field can compensate."
  };
  private static string defendersPoorDraw1 = "am-defenderpoordraw1";
  private static List<string> DefendersDoingPoorlyDrawing = new List<string>()
  {
    "Our defenders are performing poorly, we should consider a tactical change before the opposition pulls ahead."
  };
  private static string defendersPoorLose = "am-defenderpoorlose1";
  private static List<string> DefendersDoingPoorlyLosing = new List<string>()
  {
    "Our defenders are performing poorly, we should change our tactics to try and turn this game around."
  };
  private static string defendersLettingShotsIn1 = "am-defenderslettinginshots1";
  private static string defendersLettingShotsIn2 = "am-defenderslettinginshots2";
  private static List<string> DefendersLettingShotsIn = new List<string>()
  {
    "The opposition are getting a lot of shots on target.",
    "The opposing team have a high shot accuracy."
  };
  private static string defendersCantIntercept1 = "am-defenderscantintercept1";
  private static string defendersCantIntercept2 = "am-defenderscantintercept2";
  private static List<string> DefendersNotIntercepting = new List<string>()
  {
    "They are struggling to intercept the opposition.",
    "Our defence are not able to intercept the opposition."
  };
  private static string attackersAdv1 = "am-attackeradv1";
  private static string attackersAdv2 = "am-attackeradv2";
  private static List<string> AttackerAdvantage = new List<string>()
  {
    "Our attackers are confident in taking on the opposing defenders",
    "Our attackers are outplaying the oppositions defence."
  };
  private static string attackerDis1 = "am-attackerdis1";
  private static string attackerDis2 = "am-attackerdis2";
  private static List<string> AttackerDisadvantage = new List<string>()
  {
    "Our attackers are unsure they can break through the opponents defence.",
    "Our attackers are wary of the opponents defence, they may struggle to get past them."
  };
  private static string attackerWellWinning1 = "am-attackerwellwin1";
  private static string attackerWellWinning2 = "am-attackerwellwin2";
  private static List<string> AttackersDoingWellWinning = new List<string>()
  {
    "Our attackers are doing well, we're currently winning",
    "Our attackers are outperforming the opponents defence."
  };
  private static string attackerWellDraw1 = "am-attackerwelldraw1";
  private static string attackerWellDraw2 = "am-attackerwelldraw2";
  private static List<string> AttackersDoingWellDraw = new List<string>()
  {
    "Despite the draw our attackers are doing well, with a bit of luck they should be able to score",
    "Our attackers are performing well despite the draw, with some more time they should be able to put us ahead."
  };
  private static string attackerWellLosing = "am-attackerwelllose1";
  private static List<string> AttackersDoingWellLosing = new List<string>()
  {
    "Our attackers are performing well despite the score, they may be able to turn things around."
  };
  private static string attackersPoorLose1 = "am-attackerspoorlose1";
  private static string attackersPoorLose2 = "am-attackerspoorlose2";
  private static List<string> AttackersDoingPoorlyLosing = new List<string>()
  {
    "Our attackers are having a bad game. ",
    "Our attackers are performing poorly. "
  };
  private static string attackersPoorDraw1 = "am-attackerspoordraw1";
  private static string attackersPoorDraw2 = "am-attackerspoordraw2";
  private static List<string> AttackersDoingPoorlyDraw = new List<string>()
  {
    "Our attackers are having a bad game, if we're to turn this around we might consider changing tactics.",
    "Our attackers are performing poorly, to turn this around we may need to change tactics."
  };
  private static string attackersPoorWin1 = "am-attackerspoorwin1";
  private static string attackersPoorWin2 = "am-attackerspoorwin2";
  private static List<string> AttackersDoingPoorlyWinning = new List<string>()
  {
    "Despite the score, our attackers are having some trouble.",
    "Even though we are winning, our attackers could be performing better than they are."
  };
  private static string attackersPoorPos1 = "am-attackerspoorpos1";
  private static string attackersPoorPos2 = "am-attackerspoorpos2";
  private static List<string> AttackerPoorPossession = new List<string>()
  {
    "They're struggling to get possession of the ball in that third",
    "They're not able to get the ball in that area."
  };
  private static string attackersPoorAcc1 = "am-attackerspooracc1";
  private static string attackersPoorAcc2 = "am-attackerspooracc2";
  private static List<string> AttackerPoorAccuracy = new List<string>()
  {
    "They're not getting their shots on target.",
    "They're struggeling to take accurate shots."
  };
  private static string attackersIntercepted1 = "am-attackerintercept1";
  private static string attackersIntercepted2 = "am-attackerintercept2";
  private static List<string> AttackersIntercepted = new List<string>()
  {
    "They're being intercepted by the opposition too often.",
    "The opposition is intercepting their passes too often."
  };
  private static string halfTimeDraw1 = "am-halftimedraw1";
  private static string halfTimeDraw2 = "am-halftimedraw2";
  private static List<string> HalfTimeDrawingText = new List<string>()
  {
    "We're drawing, maybe switching our tactics up would help us pull ahead.",
    "We might want to switch up our tactics to pull ahead."
  };
  private static string halfTimeWin1 = "am-halftimewin1";
  private static string halfTimeWin2 = "am-halftimewin2";
  private static List<string> HalfTimeWinningText = new List<string>()
  {
    "We're winning, our tactics seem to be working, keep them the same or maybe switch to a more defensive playstyle.",
    "The game seems to be going well, if we continue like this a win should be easy."
  };
  private static string halfTimeLose1 = "am-halftimelose1";
  private static string halfTimeLose2 = "am-halftimelose2";
  private static List<string> HalfTimeLosingText = new List<string>()
  {
    "We're losing, perhaps switching to more aggresive tactics would help us get the win.",
    "The game is going poorly, maybe switching tactics could help."
  };
  private static string nearEndWinning1 = "am-nearendwin1";
  private static string nearEndWinning2 = "am-nearendwin2";
  private static List<string> NearEndDrawingText = new List<string>()
  {
    "We're drawing with the opposing team, There's not much time left to get the win. ",
    "We're drawing with not much time left, maybe a fresh player would help us pull ahead. "
  };
  private static string nearEndDraw1 = "am-nearenddraw1";
  private static string nearEndDraw2 = "am-nearenddraw2";
  private static List<string> NearEndWinningText = new List<string>()
  {
    "We're winning at the moment, don't let your guard down though, the match isn't over yet.",
    "We're almost there, if we don't mess up we've won."
  };
  private static string nearEndLoss1 = "am-nearendloss1";
  private static string nearEndLoss2 = "am-nearendloss2";
  private static List<string> NearEndLosingText = new List<string>()
  {
    "We're losing, perhaps switching to more aggresive tactics would help us get the win.",
    "We're currently losing, maybe sending on some fresh players could pull us up to a draw."
  };
  private static string hopelessLoss1 = "am-hopelessloss1";
  private static string hopelessLoss2 = "am-hopelessloss2";
  private static List<string> HopelessLoss = new List<string>()
  {
    "There's not much chance of a win here, maybe swap out some of our better players now so they've more time to rest before the next game.",
    "A win seems pretty unlikely at this point. Perhaps conserving player fitness or giving some other players game time would be the best course of action."
  };
  private static string easyWin1 = "am-easywin1";
  private static string easyWin2 = "am-easywin2";
  private static List<string> EasyVictory = new List<string>()
  {
    "Its almost certain that we'll win here, it may be worth subbing on some players so they can have some game time.",
    "Our victory is pretty much assured at this point."
  };
  private static List<string> PoorPerformanceText = new List<string>()
  {
    " are performing poorly in this match, maybe switch them out for the next fixture.",
    " aren't having a good game, perhaps swapping them out for the next game would be good."
  };
  private static string playerLowRating1 = "am-playerlowrating1";
  private static string playerLowRating2 = "am-playerlowrating2";
  private static List<string> RatingsText = new List<string>()
  {
    " has a large rating gap with the rest of the team. They may be the weak link in the chain.",
    " has a significantly lower rating than the rest of the team, maybe have them train more before having them in games with the rest of the team."
  };
  private static string cardWarning1 = "am-yellowcard1";
  private static string cardWarning2 = "am-yellowcard2";
  private static List<string> CardWarningText = new List<string>()
  {
    "{Player Name} has a yellow card, consider subbing them off before they get in more serious trouble.",
    "{Player Name} has been given a yellow card, it may be worth subbing them off so we don't risk playing with a man down."
  };
  private static string injury1 = "am-injury1";
  private static string injury2 = "am-injury2";
  private static List<string> InjuryWarningText = new List<string>()
  {
    " is injured, sub them asap.",
    " has been injured, if you don't subsitute them then their performance will suffer."
  };
  private static string playerTired1 = "am-playertired1";
  private static string playerTired2 = "am-playertired2";
  private static string playerTired3 = "am-playertired3";
  private static List<string> FitnessWarningText = new List<string>()
  {
    " is becoming tired.",
    " is starting to tire.",
    " isn't performing at their best, maybe giving them a break would be a good idea."
  };
  private static string playerVTired1 = "am-playervtired1";
  private static string playerVTired2 = "am-playervtired2";
  private static List<string> FitnessSubWarningText = new List<string>()
  {
    " is very tired, consider subbing them off so they can recover for the next fixture.",
    " is starting to tire, sub them off if you need them for the next game."
  };
  private static List<string> PositionComparison = new List<string>()
  {
    "Here's how our formations match up:"
  };
  private static string playerAtkAdv1 = "am-playeratkadv1";
  private static List<string> PlayerAttackersOutnumberDefence = new List<string>()
  {
    " We have enough attackers to get through the opponents defence. "
  };
  private static string playerAtkDis1 = "am-playeratkdis1";
  private static List<string> PlayerAttackersOutnumberdDefence = new List<string>()
  {
    " We may not have enough attackers for the opponents defence. "
  };
  private static string playerDefAdv1 = "am-playerdefadv1";
  private static List<string> PlayerDefenceOutnumberAttackers = new List<string>()
  {
    " Our defence should be able to handle the number of opposition attackers. "
  };
  private static string playerDefDis = "am-playerdefdis1";
  private static List<string> PlayerDefenceOutnumberdAttackers = new List<string>()
  {
    " Our defence may be overwhelmed by the number of attackers. "
  };
  private static string playerMidAdv1 = "am-playermidadv1";
  private static List<string> PlayerMidfieldOutnumberOppMidfield = new List<string>()
  {
    "Our midfielders outnumber their midfielders."
  };
  private static string playerMidDis1 = "am-playermiddis1";
  private static List<string> PlayerMidfieldOutnumberedByOppMidfield = new List<string>()
  {
    "Opposition midfielders outnumber out midfielders."
  };
  private static string midfieldWellWin1 = "am-midfieldwellwin1";
  private static string midfieldWellWin2 = "am-midfieldwellwin2";
  private static List<string> MidfieldDoingWellWin = new List<string>()
  {
    "Our midfielders are performing well, a win should be achiveable here.",
    "Our midfielders are having a good game, we should be able to win at this rate."
  };
  private static string midfieldWellDraw1 = "am-midfieldwelldraw1";
  private static string midfieldWellDraw2 = "am-midfieldwelldraw2";
  private static List<string> MidfieldDoingWellDraw = new List<string>()
  {
    "Our midfielders are performing well, with some luck we should be able to improve on this draw.",
    "Our midfield are having a good game, its not impossible that we should be able to improve on this draw."
  };
  private static string midfieldWellLose1 = "am-midfieldwelllose1";
  private static string midfieldWellLose2 = "am-midfieldwelllose2";
  private static List<string> MidfieldDoingWellLose = new List<string>()
  {
    "Despite the score, our midfielders are performing well.",
    "Even though we're losing, our midfielders are performing well."
  };
  private static List<string> MidfieldDoingPoorlyWin = new List<string>()
  {
    "Despite the score, our midfielfers are performing poorly.",
    "Even though we are winning, our midfield is performing poorly."
  };
  private static string midfieldPoorDraw1 = "am-midfieldpoordraw1";
  private static string midfieldPoorDraw2 = "am-midfieldpoordraw2";
  private static List<string> MidfieldDoingPoorlyDraw = new List<string>()
  {
    "Our midfielders should be performing better than this.",
    "Our midfielders aren't performing as well as they should be."
  };
  private static string midfieldPoorLose1 = "am-midfieldpoorlose1";
  private static string midfieldPoorLose2 = "am-midifeldpoorlose2";
  private static List<string> MidfieldDoingPoorlyLose = new List<string>()
  {
    "Our midfielders are performing poorly, perhaps a change in tactics would turn this around.",
    "Our midfielders performance is worse than expected, without addressing it we might not be able to win."
  };
  private static string midfieldBall1 = "am-midfieldball1";
  private static string midfieldBall2 = "am-midfieldball2";
  private static List<string> MidfieldersNotMovingBall = new List<string>()
  {
    "They're not able to get the ball up the pitch.",
    "They're struggling to get the ball to our attackers."
  };
  private static string midfieldPoorPos1 = "am-midfieldpoorpos1";
  private static string midfieldPoorPos2 = "am-midfieldpoorpos2";
  private static List<string> MidfieldPoorPossession = new List<string>()
  {
    "They're struggling to get possession of the ball in that third",
    "They're not able to get the ball in that area."
  };
  private static string midfieldPoorAcc1 = "am-midfieldpooracc1";
  private static string midfieldPoorAcc2 = "am-midfieldpooracc2";
  private static List<string> MidfieldPoorAccuracy = new List<string>()
  {
    "They're not getting their shots on target.",
    "They're struggeling to take accurate shots."
  };
  private static string numShots1 = "am-numshots1";
  private static string numShots2 = "am-numshots2";
  private static List<string> OnLowShots = new List<string>()
  {
    "Our attackers aren't getting enough shots.",
    "Our attackers are not getting enough opportunities to shoot."
  };
  private static string FormationComment = "am-formationcomment";
  private static string aggressive1 = "am-aggressive1";
  private static string aggressive2 = "am-aggressive2";
  private static List<string> Aggressive = new List<string>()
  {
    "They seem to be setting up for an aggressive game.",
    "They look like they're going to play an aggressive game."
  };
  private static string defensive1 = "am-defensive1";
  private static string defensive2 = "am-defensive2";
  private static List<string> Defensive = new List<string>()
  {
    "With the way they're setting up, they may be wanting to play for a draw.",
    "They look like they're going to play a defensive game."
  };

  public static void InitTranslations()
  {
    AssistantManagerText.EvenlyMatchedTeams = new List<string>();
    AssistantManagerText.SlightPlayerAdvantage = new List<string>();
    AssistantManagerText.SlightOpponentAdvantage = new List<string>();
    AssistantManagerText.LargePlayerAdvantage = new List<string>();
    AssistantManagerText.LargeOpponentAdvantage = new List<string>();
    AssistantManagerText.PerformingWellAdvantage = new List<string>();
    AssistantManagerText.PerformingWellDisadvantage = new List<string>();
    AssistantManagerText.PerformingWellEven = new List<string>();
    AssistantManagerText.PerformingSimilarAdvantage = new List<string>();
    AssistantManagerText.PerformingSimilarEven = new List<string>();
    AssistantManagerText.PerformingSimilarDisadvantage = new List<string>();
    AssistantManagerText.PerformingPoorlyAdvantage = new List<string>();
    AssistantManagerText.PerformingPoorlyDisadvantage = new List<string>();
    AssistantManagerText.PerformingPoorlyEven = new List<string>();
    AssistantManagerText.Freindly = new List<string>();
    AssistantManagerText.Final = new List<string>();
    AssistantManagerText.AccuracyText = new List<string>();
    AssistantManagerText.PossessionStrings = new List<string>();
    AssistantManagerText.TeamPossessionStrings = new List<string>();
    AssistantManagerText.PassText = new List<string>();
    AssistantManagerText.LeftFlankAdvantage = new List<string>();
    AssistantManagerText.LeftFlankDisadvantage = new List<string>();
    AssistantManagerText.RightFlankAdvantage = new List<string>();
    AssistantManagerText.RightFlankDisadvantage = new List<string>();
    AssistantManagerText.CenterAdvantage = new List<string>();
    AssistantManagerText.CenterDisadvantage = new List<string>();
    AssistantManagerText.DefendersAdvantage = new List<string>();
    AssistantManagerText.DefendersDisadvantage = new List<string>();
    AssistantManagerText.DefendersDoingPoorlyDrawing = new List<string>();
    AssistantManagerText.DefendersDoingPoorlyLosing = new List<string>();
    AssistantManagerText.DefendersDoingPoorlyWinning = new List<string>();
    AssistantManagerText.DefendersDoingWellDrawing = new List<string>();
    AssistantManagerText.DefendersDoingWellWinning = new List<string>();
    AssistantManagerText.DefendersDoingWellLosing = new List<string>();
    AssistantManagerText.DefendersLettingShotsIn = new List<string>();
    AssistantManagerText.DefendersNotIntercepting = new List<string>();
    AssistantManagerText.AttackerAdvantage = new List<string>();
    AssistantManagerText.AttackerDisadvantage = new List<string>();
    AssistantManagerText.AttackersDoingPoorlyDraw = new List<string>();
    AssistantManagerText.AttackersDoingPoorlyLosing = new List<string>();
    AssistantManagerText.AttackersDoingPoorlyWinning = new List<string>();
    AssistantManagerText.AttackersDoingWellLosing = new List<string>();
    AssistantManagerText.AttackersDoingWellWinning = new List<string>();
    AssistantManagerText.AttackersDoingWellDraw = new List<string>();
    AssistantManagerText.AttackerPoorAccuracy = new List<string>();
    AssistantManagerText.AttackerPoorPossession = new List<string>();
    AssistantManagerText.AttackersIntercepted = new List<string>();
    AssistantManagerText.HalfTimeDrawingText = new List<string>();
    AssistantManagerText.HalfTimeWinningText = new List<string>();
    AssistantManagerText.HalfTimeLosingText = new List<string>();
    AssistantManagerText.NearEndLosingText = new List<string>();
    AssistantManagerText.NearEndWinningText = new List<string>();
    AssistantManagerText.NearEndDrawingText = new List<string>();
    AssistantManagerText.HopelessLoss = new List<string>();
    AssistantManagerText.EasyVictory = new List<string>();
    AssistantManagerText.RatingsText = new List<string>();
    AssistantManagerText.CardWarningText = new List<string>();
    AssistantManagerText.InjuryWarningText = new List<string>();
    AssistantManagerText.FitnessWarningText = new List<string>();
    AssistantManagerText.FitnessSubWarningText = new List<string>();
    AssistantManagerText.PlayerAttackersOutnumberdDefence = new List<string>();
    AssistantManagerText.PlayerAttackersOutnumberDefence = new List<string>();
    AssistantManagerText.PlayerMidfieldOutnumberedByOppMidfield = new List<string>();
    AssistantManagerText.PlayerMidfieldOutnumberOppMidfield = new List<string>();
    AssistantManagerText.PlayerDefenceOutnumberAttackers = new List<string>();
    AssistantManagerText.PlayerDefenceOutnumberdAttackers = new List<string>();
    AssistantManagerText.MidfieldDoingPoorlyDraw = new List<string>();
    AssistantManagerText.MidfieldDoingPoorlyLose = new List<string>();
    AssistantManagerText.MidfieldDoingPoorlyWin = new List<string>();
    AssistantManagerText.MidfieldDoingWellDraw = new List<string>();
    AssistantManagerText.MidfieldDoingWellWin = new List<string>();
    AssistantManagerText.MidfieldDoingWellLose = new List<string>();
    AssistantManagerText.MidfieldersNotMovingBall = new List<string>();
    AssistantManagerText.OnLowShots = new List<string>();
    AssistantManagerText.Aggressive = new List<string>();
    AssistantManagerText.Defensive = new List<string>();
    AssistantManagerText.InitAttackerTranslations();
    AssistantManagerText.InitCardWarningTranslation();
    AssistantManagerText.InitDefenderTranslation();
    AssistantManagerText.InitFixtureTranslations();
    AssistantManagerText.InitFlankComparisonTranslation();
    AssistantManagerText.InitFormationCommentTranslation();
    AssistantManagerText.InitHalfTimeScoreTranslations();
    AssistantManagerText.InitMidfieldTranslations();
    AssistantManagerText.InitNearEndTranslations();
    AssistantManagerText.InitNumShotsTranslation();
    AssistantManagerText.InitPassAccuracyTranslation();
    AssistantManagerText.InitPerformanceReviewTranslations();
    AssistantManagerText.InitPoorPossessionTranslation();
    AssistantManagerText.InitRatingsTranslation();
    AssistantManagerText.InitShotAccuracyTranslations();
    AssistantManagerText.InitTeamComparisonAssistantManagerTranslations();
    AssistantManagerText.InitTiredTranslations();
    AssistantManagerText.HasRemovedReferencesToSubs = false;
  }

  public static void Cleanup()
  {
    AssistantManagerText.EvenlyMatchedTeams = (List<string>) null;
    AssistantManagerText.SlightPlayerAdvantage = (List<string>) null;
    AssistantManagerText.SlightOpponentAdvantage = (List<string>) null;
    AssistantManagerText.LargePlayerAdvantage = (List<string>) null;
    AssistantManagerText.LargeOpponentAdvantage = (List<string>) null;
    AssistantManagerText.PerformingWellAdvantage = (List<string>) null;
    AssistantManagerText.PerformingWellDisadvantage = (List<string>) null;
    AssistantManagerText.PerformingWellEven = (List<string>) null;
    AssistantManagerText.PerformingSimilarAdvantage = (List<string>) null;
    AssistantManagerText.PerformingSimilarEven = (List<string>) null;
    AssistantManagerText.PerformingSimilarDisadvantage = (List<string>) null;
    AssistantManagerText.PerformingPoorlyAdvantage = (List<string>) null;
    AssistantManagerText.PerformingPoorlyDisadvantage = (List<string>) null;
    AssistantManagerText.PerformingPoorlyEven = (List<string>) null;
    AssistantManagerText.Freindly = (List<string>) null;
    AssistantManagerText.Final = (List<string>) null;
    AssistantManagerText.AccuracyText = (List<string>) null;
    AssistantManagerText.PossessionStrings = (List<string>) null;
    AssistantManagerText.TeamPossessionStrings = (List<string>) null;
    AssistantManagerText.PassText = (List<string>) null;
    AssistantManagerText.LeftFlankAdvantage = (List<string>) null;
    AssistantManagerText.LeftFlankDisadvantage = (List<string>) null;
    AssistantManagerText.RightFlankAdvantage = (List<string>) null;
    AssistantManagerText.RightFlankDisadvantage = (List<string>) null;
    AssistantManagerText.CenterAdvantage = (List<string>) null;
    AssistantManagerText.CenterDisadvantage = (List<string>) null;
    AssistantManagerText.DefendersAdvantage = (List<string>) null;
    AssistantManagerText.DefendersDisadvantage = (List<string>) null;
    AssistantManagerText.DefendersDoingPoorlyDrawing = (List<string>) null;
    AssistantManagerText.DefendersDoingPoorlyLosing = (List<string>) null;
    AssistantManagerText.DefendersDoingPoorlyWinning = (List<string>) null;
    AssistantManagerText.DefendersDoingWellDrawing = (List<string>) null;
    AssistantManagerText.DefendersDoingWellWinning = (List<string>) null;
    AssistantManagerText.DefendersDoingWellLosing = (List<string>) null;
    AssistantManagerText.DefendersLettingShotsIn = (List<string>) null;
    AssistantManagerText.DefendersNotIntercepting = (List<string>) null;
    AssistantManagerText.AttackerAdvantage = (List<string>) null;
    AssistantManagerText.AttackerDisadvantage = (List<string>) null;
    AssistantManagerText.AttackersDoingPoorlyDraw = (List<string>) null;
    AssistantManagerText.AttackersDoingPoorlyLosing = (List<string>) null;
    AssistantManagerText.AttackersDoingPoorlyWinning = (List<string>) null;
    AssistantManagerText.AttackersDoingWellLosing = (List<string>) null;
    AssistantManagerText.AttackersDoingWellWinning = (List<string>) null;
    AssistantManagerText.AttackersDoingWellDraw = (List<string>) null;
    AssistantManagerText.AttackerPoorAccuracy = (List<string>) null;
    AssistantManagerText.AttackerPoorPossession = (List<string>) null;
    AssistantManagerText.AttackersIntercepted = (List<string>) null;
    AssistantManagerText.HalfTimeDrawingText = (List<string>) null;
    AssistantManagerText.HalfTimeWinningText = (List<string>) null;
    AssistantManagerText.HalfTimeLosingText = (List<string>) null;
    AssistantManagerText.NearEndLosingText = (List<string>) null;
    AssistantManagerText.NearEndWinningText = (List<string>) null;
    AssistantManagerText.NearEndDrawingText = (List<string>) null;
    AssistantManagerText.HopelessLoss = (List<string>) null;
    AssistantManagerText.EasyVictory = (List<string>) null;
    AssistantManagerText.RatingsText = (List<string>) null;
    AssistantManagerText.CardWarningText = (List<string>) null;
    AssistantManagerText.InjuryWarningText = (List<string>) null;
    AssistantManagerText.FitnessWarningText = (List<string>) null;
    AssistantManagerText.FitnessSubWarningText = (List<string>) null;
    AssistantManagerText.PlayerAttackersOutnumberdDefence = (List<string>) null;
    AssistantManagerText.PlayerAttackersOutnumberDefence = (List<string>) null;
    AssistantManagerText.PlayerMidfieldOutnumberedByOppMidfield = (List<string>) null;
    AssistantManagerText.PlayerMidfieldOutnumberOppMidfield = (List<string>) null;
    AssistantManagerText.PlayerDefenceOutnumberAttackers = (List<string>) null;
    AssistantManagerText.PlayerDefenceOutnumberdAttackers = (List<string>) null;
    AssistantManagerText.MidfieldDoingPoorlyDraw = (List<string>) null;
    AssistantManagerText.MidfieldDoingPoorlyLose = (List<string>) null;
    AssistantManagerText.MidfieldDoingPoorlyWin = (List<string>) null;
    AssistantManagerText.MidfieldDoingWellDraw = (List<string>) null;
    AssistantManagerText.MidfieldDoingWellWin = (List<string>) null;
    AssistantManagerText.MidfieldDoingWellLose = (List<string>) null;
    AssistantManagerText.MidfieldersNotMovingBall = (List<string>) null;
    AssistantManagerText.OnLowShots = (List<string>) null;
    AssistantManagerText.Aggressive = (List<string>) null;
    AssistantManagerText.Defensive = (List<string>) null;
  }

  public static void RemoveAllReferencesToSubs()
  {
    AssistantManagerText.FitnessSubWarningText.Clear();
    AssistantManagerText.FitnessSubWarningText = AssistantManagerText.FitnessWarningText;
    AssistantManagerText.EasyVictory.Clear();
    AssistantManagerText.HopelessLoss.Clear();
    AssistantManagerText.NearEndDrawingText.Clear();
    AssistantManagerText.NearEndDrawingText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.nearEndDraw2));
    AssistantManagerText.AttackersDoingPoorlyDraw.Clear();
    AssistantManagerText.AttackersDoingPoorlyDraw.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersPoorDraw1));
    AssistantManagerText.HasRemovedReferencesToSubs = true;
  }

  public static void InitTeamComparisonAssistantManagerTranslations()
  {
    AssistantManagerText.EvenlyMatchedTeams.Clear();
    AssistantManagerText.EvenlyMatchedTeams.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.evenMatch1));
    AssistantManagerText.EvenlyMatchedTeams.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.evenMatch2));
    AssistantManagerText.EvenlyMatchedTeams.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.evenMatch3));
    AssistantManagerText.SlightPlayerAdvantage.Clear();
    AssistantManagerText.SlightPlayerAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerAdv1));
    AssistantManagerText.SlightPlayerAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerAdv2));
    AssistantManagerText.SlightPlayerAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerAdv3));
    AssistantManagerText.SlightOpponentAdvantage.Clear();
    AssistantManagerText.SlightOpponentAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.oppAdv1));
    AssistantManagerText.SlightOpponentAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.oppAdv2));
    AssistantManagerText.SlightOpponentAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.oppAdv3));
    AssistantManagerText.LargePlayerAdvantage.Clear();
    AssistantManagerText.LargePlayerAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerLrgAdv1));
    AssistantManagerText.LargePlayerAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerLrgAdv2));
    AssistantManagerText.LargeOpponentAdvantage.Clear();
    AssistantManagerText.LargeOpponentAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.oppLrgAdv1));
    AssistantManagerText.LargeOpponentAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.oppLrgAdv2));
  }

  public static string GetStringForRatingsComparison(int ratingsGap)
  {
    if ((double) ratingsGap > -5.0 && (double) ratingsGap < 5.0)
      return Translation.TemplateReplace(AssistantManagerText.EvenlyMatchedTeams[Random.Range(0, AssistantManagerText.EvenlyMatchedTeams.Count)], AssistantManagerText.GetReplacements("", "", "", ""));
    if (ratingsGap > 0)
      return (double) ratingsGap < 15.0 ? Translation.TemplateReplace(AssistantManagerText.SlightPlayerAdvantage[Random.Range(0, AssistantManagerText.SlightPlayerAdvantage.Count)], AssistantManagerText.GetReplacements("", "", "", "")) : Translation.TemplateReplace(AssistantManagerText.LargePlayerAdvantage[Random.Range(0, AssistantManagerText.LargePlayerAdvantage.Count)], AssistantManagerText.GetReplacements("", "", "", ""));
    if (ratingsGap >= 0)
      return "";
    return (double) ratingsGap > -15.0 ? Translation.TemplateReplace(AssistantManagerText.SlightOpponentAdvantage[Random.Range(0, AssistantManagerText.SlightOpponentAdvantage.Count)], AssistantManagerText.GetReplacements("", "", "", "")) : Translation.TemplateReplace(AssistantManagerText.LargeOpponentAdvantage[Random.Range(0, AssistantManagerText.LargeOpponentAdvantage.Count)], AssistantManagerText.GetReplacements("", "", "", ""));
  }

  public static void InitPerformanceReviewTranslations()
  {
    AssistantManagerText.PerformingWellAdvantage.Clear();
    AssistantManagerText.PerformingWellAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingWellAdv1));
    AssistantManagerText.PerformingWellAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingWellAdv1));
    AssistantManagerText.PerformingWellEven.Clear();
    AssistantManagerText.PerformingWellEven.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingWellEven1));
    AssistantManagerText.PerformingWellEven.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingWellEven2));
    AssistantManagerText.PerformingWellDisadvantage.Clear();
    AssistantManagerText.PerformingWellDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingWellDis1));
    AssistantManagerText.PerformingWellDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingWellDis2));
    AssistantManagerText.PerformingSimilarAdvantage.Clear();
    AssistantManagerText.PerformingSimilarAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingSimilarAdv1));
    AssistantManagerText.PerformingSimilarAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingSimilarAdv2));
    AssistantManagerText.PerformingSimilarEven.Clear();
    AssistantManagerText.PerformingSimilarEven.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingSimilarEven1));
    AssistantManagerText.PerformingSimilarEven.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingSimilarEven2));
    AssistantManagerText.PerformingPoorlyEven.Clear();
    AssistantManagerText.PerformingPoorlyEven.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingPoorEven1));
    AssistantManagerText.PerformingPoorlyEven.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingPoorEven2));
    AssistantManagerText.PerformingWellDisadvantage.Clear();
    AssistantManagerText.PerformingWellDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingWellDis1));
    AssistantManagerText.PerformingWellDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingWellDis2));
    AssistantManagerText.PerformingSimilarDisadvantage.Clear();
    AssistantManagerText.PerformingSimilarDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingEvenDis1));
    AssistantManagerText.PerformingSimilarDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingEvenDis2));
    AssistantManagerText.PerformingPoorlyDisadvantage.Clear();
    AssistantManagerText.PerformingPoorlyDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingPoorlyDis1));
    AssistantManagerText.PerformingPoorlyDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.performingPoorlyDis1));
  }

  public static string GetPerformanceReviewString(
    float ratingsGap,
    int playerScore,
    int opponentScore)
  {
    bool flag1 = false;
    bool flag2 = false;
    if (playerScore > opponentScore)
      flag1 = true;
    else if (playerScore == opponentScore)
      flag2 = true;
    bool flag3 = false;
    bool flag4 = false;
    if ((double) ratingsGap > -5.0 && (double) ratingsGap < 5.0)
      flag4 = true;
    else if ((double) ratingsGap > 0.0)
      flag3 = true;
    return !flag1 ? (!flag2 ? (!flag3 ? (!flag4 ? Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PerformingPoorlyDisadvantage), AssistantManagerText.GetReplacements("", "", "", "")) : Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PerformingPoorlyEven), AssistantManagerText.GetReplacements("", "", "", ""))) : Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PerformingPoorlyAdvantage), AssistantManagerText.GetReplacements("", "", "", ""))) : (!flag3 ? (!flag4 ? Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PerformingSimilarDisadvantage), AssistantManagerText.GetReplacements("", "", "", "")) : Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PerformingSimilarEven), AssistantManagerText.GetReplacements("", "", "", ""))) : Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PerformingSimilarAdvantage), AssistantManagerText.GetReplacements("", "", "", "")))) : (!flag3 ? (!flag4 ? Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PerformingWellDisadvantage), AssistantManagerText.GetReplacements("", "", "", "")) : Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PerformingWellEven), AssistantManagerText.GetReplacements("", "", "", ""))) : Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PerformingWellAdvantage), AssistantManagerText.GetReplacements("", "", "", "")));
  }

  public static void InitFixtureTranslations()
  {
    AssistantManagerText.Freindly.Clear();
    AssistantManagerText.Freindly.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.fixtureFreindly1));
    AssistantManagerText.Freindly.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.fixtureFreindly2));
    AssistantManagerText.Final.Clear();
    AssistantManagerText.Final.Add(AssistantManagerText.fixtureFinal1);
  }

  public static string GetFixtureText(bool isFreindly, bool isFinal, string compName = "")
  {
    if (isFreindly)
      return AssistantManagerText.Freindly[Random.Range(0, AssistantManagerText.Freindly.Count)];
    return isFinal ? Translation.TemplateReplace(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.Final)), AssistantManagerText.GetReplacements(0, compName, "", "")) : "";
  }

  public static void InitShotAccuracyTranslations()
  {
    AssistantManagerText.AccuracyText.Clear();
    AssistantManagerText.AccuracyText.Add(AssistantManagerText.lowAccuracy1);
    AssistantManagerText.AccuracyText.Add(AssistantManagerText.lowAccuracy2);
    AssistantManagerText.AccuracyText.Add(AssistantManagerText.lowAccuracy3);
  }

  public static string GetLowAccuracyText(string withLowAccuracy)
  {
    return Translation.TemplateReplace(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.AccuracyText)), AssistantManagerText.GetReplacements(0, "", withLowAccuracy, ""));
  }

  public static void InitPoorPossessionTranslation()
  {
    AssistantManagerText.PossessionStrings.Clear();
    AssistantManagerText.PossessionStrings.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.possessionPoor1));
    AssistantManagerText.PossessionStrings.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.possessionPoor2));
    AssistantManagerText.PossessionStrings.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.possessionPoor3));
    AssistantManagerText.TeamPossessionStrings.Clear();
    AssistantManagerText.TeamPossessionStrings.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.poorTeamPossession1));
    AssistantManagerText.TeamPossessionStrings.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.poorTeamPossession2));
  }

  public static string GetStringForPossession(string prefix)
  {
    return Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PossessionStrings), AssistantManagerText.GetReplacements(0, "", prefix, ""));
  }

  public static string GetTeamPossessionString()
  {
    return AssistantManagerText.TeamPossessionStrings[Random.Range(0, AssistantManagerText.TeamPossessionStrings.Count)];
  }

  public static void InitPassAccuracyTranslation()
  {
    AssistantManagerText.PassText.Clear();
    AssistantManagerText.PassText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.lowPassSuccess1));
    AssistantManagerText.PassText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.lowPassSuccess2));
    AssistantManagerText.PassText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.lowPassSuccess3));
  }

  public static string GetLowPassSuccessText(string withLowPassSuccess)
  {
    return Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PassText), AssistantManagerText.GetReplacements(0, "", withLowPassSuccess, ""));
  }

  public static void InitFlankComparisonTranslation()
  {
    AssistantManagerText.LeftFlankAdvantage.Clear();
    AssistantManagerText.LeftFlankAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.leftFlankAdv1));
    AssistantManagerText.LeftFlankAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.leftFlankAdv2));
    AssistantManagerText.LeftFlankAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.leftFlankAdv3));
    AssistantManagerText.LeftFlankDisadvantage.Clear();
    AssistantManagerText.LeftFlankDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.leftFlankDis1));
    AssistantManagerText.LeftFlankDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.leftFlankDis2));
    AssistantManagerText.RightFlankAdvantage.Clear();
    AssistantManagerText.RightFlankAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.rightAdv1));
    AssistantManagerText.RightFlankAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.rightAdv2));
    AssistantManagerText.RightFlankAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.rightAdv3));
    AssistantManagerText.RightFlankDisadvantage.Clear();
    AssistantManagerText.RightFlankDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.rightDis1));
    AssistantManagerText.RightFlankDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.rightDis2));
    AssistantManagerText.CenterAdvantage.Clear();
    AssistantManagerText.CenterAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.centerAdv1));
    AssistantManagerText.CenterAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.centerAdv2));
    AssistantManagerText.CenterAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.centerAdv3));
    AssistantManagerText.CenterDisadvantage.Clear();
    AssistantManagerText.CenterDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.centerDis1));
  }

  public static string GetFlankComparisonText(int flank, bool hasAdvantage)
  {
    if (hasAdvantage)
    {
      if (flank == 1)
        return Translation.TemplateReplace(AssistantManagerText.LeftFlankAdvantage[Random.Range(0, AssistantManagerText.LeftFlankAdvantage.Count)], AssistantManagerText.GetReplacements(0, "", "", ""));
      return flank == 2 ? Translation.TemplateReplace(AssistantManagerText.CenterAdvantage[Random.Range(0, AssistantManagerText.CenterAdvantage.Count)], AssistantManagerText.GetReplacements(0, "", "", "")) : Translation.TemplateReplace(AssistantManagerText.RightFlankAdvantage[Random.Range(0, AssistantManagerText.RightFlankAdvantage.Count)], AssistantManagerText.GetReplacements(0, "", "", ""));
    }
    if (flank == 1)
      return Translation.TemplateReplace(AssistantManagerText.LeftFlankDisadvantage[Random.Range(0, AssistantManagerText.LeftFlankDisadvantage.Count)], AssistantManagerText.GetReplacements(0, "", "", ""));
    return flank == 2 ? Translation.TemplateReplace(AssistantManagerText.CenterDisadvantage[Random.Range(0, AssistantManagerText.CenterDisadvantage.Count)], AssistantManagerText.GetReplacements(0, "", "", "")) : Translation.TemplateReplace(AssistantManagerText.RightFlankDisadvantage[Random.Range(0, AssistantManagerText.RightFlankDisadvantage.Count)], AssistantManagerText.GetReplacements(0, "", "", ""));
  }

  public static void InitDefenderTranslation()
  {
    AssistantManagerText.DefendersDisadvantage.Clear();
    AssistantManagerText.DefendersDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defenderDis1));
    AssistantManagerText.DefendersDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defenderDis2));
    AssistantManagerText.DefendersDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defenderDis3));
    AssistantManagerText.DefendersAdvantage.Clear();
    AssistantManagerText.DefendersAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defenderAdv1));
    AssistantManagerText.DefendersAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defenderAdv2));
    AssistantManagerText.DefendersDoingPoorlyDrawing.Clear();
    AssistantManagerText.DefendersDoingPoorlyDrawing.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersPoorDraw1));
    AssistantManagerText.DefendersDoingPoorlyLosing.Clear();
    AssistantManagerText.DefendersDoingPoorlyLosing.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersPoorLose));
    AssistantManagerText.DefendersDoingPoorlyWinning.Clear();
    AssistantManagerText.DefendersDoingPoorlyWinning.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersPoorWinning1));
    AssistantManagerText.DefendersDoingPoorlyWinning.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersPoorWinning2));
    AssistantManagerText.DefendersDoingWellDrawing.Clear();
    AssistantManagerText.DefendersDoingWellDrawing.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersWellDrawing1));
    AssistantManagerText.DefendersDoingWellDrawing.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersWellDrawing2));
    AssistantManagerText.DefendersDoingWellLosing.Clear();
    AssistantManagerText.DefendersDoingWellLosing.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersWellLosing1));
    AssistantManagerText.DefendersDoingWellLosing.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersWellLosing2));
    AssistantManagerText.DefendersDoingWellWinning.Clear();
    AssistantManagerText.DefendersDoingWellWinning.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersWellWinning1));
    AssistantManagerText.DefendersDoingWellWinning.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersWellWinning1));
    AssistantManagerText.DefendersLettingShotsIn.Clear();
    AssistantManagerText.DefendersLettingShotsIn.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersLettingShotsIn1));
    AssistantManagerText.DefendersLettingShotsIn.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersLettingShotsIn1));
    AssistantManagerText.DefendersNotIntercepting.Clear();
    AssistantManagerText.DefendersNotIntercepting.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersCantIntercept1));
    AssistantManagerText.DefendersNotIntercepting.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defendersCantIntercept2));
  }

  public static string GetDefenceText(bool defenderAdvantage)
  {
    return defenderAdvantage ? Translation.TemplateReplace(AssistantManagerText.DefendersAdvantage[Random.Range(0, AssistantManagerText.DefendersAdvantage.Count)], AssistantManagerText.GetReplacements("", "", "", "")) : Translation.TemplateReplace(AssistantManagerText.DefendersDisadvantage[Random.Range(0, AssistantManagerText.DefendersDisadvantage.Count)], AssistantManagerText.GetReplacements("", "", "", ""));
  }

  public static string GetDefenderText(
    List<int> values,
    int playerScore,
    int opponentScore,
    int defenceScore)
  {
    bool flag1 = false;
    bool flag2 = false;
    if (playerScore > opponentScore)
      flag1 = true;
    else if (playerScore == opponentScore)
    {
      flag2 = true;
    }
    else
    {
      flag1 = false;
      flag2 = false;
    }
    string str = "";
    return !flag1 ? (!flag2 ? (defenceScore <= 0 ? $"{str}{Translation.TemplateReplace(AssistantManagerText.DefendersDoingPoorlyLosing[Random.Range(0, AssistantManagerText.DefendersDoingPoorlyLosing.Count)], AssistantManagerText.GetReplacements("", "", "", ""))} " + AssistantManagerText.GetTextForAreaDefendersDoingPoorly(values) : $"{str}{Translation.TemplateReplace(AssistantManagerText.DefendersDoingWellLosing[Random.Range(0, AssistantManagerText.DefendersDoingWellLosing.Count)], AssistantManagerText.GetReplacements("", "", "", ""))} ") : (defenceScore <= 0 ? $"{str}{Translation.TemplateReplace(AssistantManagerText.DefendersDoingPoorlyDrawing[Random.Range(0, AssistantManagerText.DefendersDoingPoorlyDrawing.Count)], AssistantManagerText.GetReplacements("", "", "", ""))} " + AssistantManagerText.GetTextForAreaDefendersDoingPoorly(values) : str + Translation.TemplateReplace(AssistantManagerText.DefendersDoingWellDrawing[Random.Range(0, AssistantManagerText.DefendersDoingWellDrawing.Count)], AssistantManagerText.GetReplacements("", "", "", "")))) : (defenceScore <= 0 ? $"{str}{Translation.TemplateReplace(AssistantManagerText.DefendersDoingPoorlyWinning[Random.Range(0, AssistantManagerText.DefendersDoingPoorlyWinning.Count)], AssistantManagerText.GetReplacements("", "", "", ""))} " + AssistantManagerText.GetTextForAreaDefendersDoingPoorly(values) : str + Translation.TemplateReplace(AssistantManagerText.DefendersDoingWellWinning[Random.Range(0, AssistantManagerText.DefendersDoingWellWinning.Count)], AssistantManagerText.GetReplacements("", "", "", "")));
  }

  private static string GetTextForAreaDefendersDoingPoorly(List<int> values)
  {
    string defendersDoingPoorly = "";
    int num1 = -1;
    int num2 = 0;
    for (int index = 0; index < values.Count; ++index)
    {
      if (values[index] < num2)
      {
        num2 = values[index];
        num1 = index;
      }
    }
    switch (num1)
    {
      case 0:
        defendersDoingPoorly = Translation.TemplateReplace(AssistantManagerText.AttackerPoorPossession[Random.Range(0, AssistantManagerText.AttackerPoorPossession.Count)], AssistantManagerText.GetReplacements("", "", "", ""));
        break;
      case 1:
        defendersDoingPoorly = Translation.TemplateReplace(AssistantManagerText.DefendersLettingShotsIn[Random.Range(0, AssistantManagerText.DefendersLettingShotsIn.Count)], AssistantManagerText.GetReplacements("", "", "", ""));
        break;
      case 2:
        defendersDoingPoorly = Translation.TemplateReplace(AssistantManagerText.DefendersNotIntercepting[Random.Range(0, AssistantManagerText.DefendersNotIntercepting.Count)], AssistantManagerText.GetReplacements("", "", "", ""));
        break;
    }
    return defendersDoingPoorly;
  }

  public static void InitAttackerTranslations()
  {
    AssistantManagerText.AttackerAdvantage.Clear();
    AssistantManagerText.AttackerAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersAdv1));
    AssistantManagerText.AttackerAdvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersAdv2));
    AssistantManagerText.AttackerDisadvantage.Clear();
    AssistantManagerText.AttackerDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackerDis1));
    AssistantManagerText.AttackerDisadvantage.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackerDis1));
    AssistantManagerText.AttackersDoingPoorlyDraw.Clear();
    AssistantManagerText.AttackersDoingPoorlyDraw.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersPoorDraw1));
    AssistantManagerText.AttackersDoingPoorlyDraw.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersPoorDraw2));
    AssistantManagerText.AttackersDoingPoorlyLosing.Clear();
    AssistantManagerText.AttackersDoingPoorlyLosing.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersPoorLose1));
    AssistantManagerText.AttackersDoingPoorlyLosing.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersPoorLose2));
    AssistantManagerText.AttackersDoingPoorlyWinning.Clear();
    AssistantManagerText.AttackersDoingPoorlyWinning.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersPoorWin1));
    AssistantManagerText.AttackersDoingPoorlyWinning.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersPoorWin2));
    AssistantManagerText.AttackersDoingWellDraw.Clear();
    AssistantManagerText.AttackersDoingWellDraw.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackerWellDraw1));
    AssistantManagerText.AttackersDoingWellDraw.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackerWellDraw1));
    AssistantManagerText.AttackersDoingWellLosing.Clear();
    AssistantManagerText.AttackersDoingWellLosing.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackerWellLosing));
    AssistantManagerText.AttackersDoingWellWinning.Clear();
    AssistantManagerText.AttackersDoingWellWinning.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackerWellWinning1));
    AssistantManagerText.AttackersDoingWellWinning.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackerWellWinning2));
    AssistantManagerText.AttackerPoorPossession.Clear();
    AssistantManagerText.AttackerPoorPossession.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersPoorPos1));
    AssistantManagerText.AttackerPoorPossession.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersPoorPos2));
    AssistantManagerText.AttackerPoorAccuracy.Clear();
    AssistantManagerText.AttackerPoorAccuracy.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersPoorAcc1));
    AssistantManagerText.AttackerPoorAccuracy.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersPoorAcc2));
    AssistantManagerText.AttackersIntercepted.Clear();
    AssistantManagerText.AttackersIntercepted.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersIntercepted1));
    AssistantManagerText.AttackersIntercepted.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.attackersIntercepted2));
  }

  public static string GetAttackAdvantageDisadvantageText(bool attackerAdvantage)
  {
    return attackerAdvantage ? AssistantManagerText.AttackerAdvantage[Random.Range(0, AssistantManagerText.AttackerAdvantage.Count)] : AssistantManagerText.AttackerDisadvantage[Random.Range(0, AssistantManagerText.AttackerDisadvantage.Count)];
  }

  public static string GetAttackText(
    List<int> values,
    int playerScore,
    int opponentScore,
    int attackerScore)
  {
    bool flag1 = false;
    bool flag2 = false;
    if (playerScore > opponentScore)
      flag1 = true;
    else if (playerScore == opponentScore)
    {
      flag2 = true;
    }
    else
    {
      flag1 = false;
      flag2 = false;
    }
    string str = "";
    return !flag1 ? (!flag2 ? (attackerScore <= 0 ? $"{$"{str}{Translation.TemplateReplace(AssistantManagerText.AttackersDoingPoorlyLosing[Random.Range(0, AssistantManagerText.AttackersDoingPoorlyLosing.Count)], AssistantManagerText.GetReplacements("", "", "", ""))} "}{AssistantManagerText.GetTextForAreaAttackersDoingPoorly(values)} " : $"{str}{Translation.TemplateReplace(AssistantManagerText.AttackersDoingWellLosing[Random.Range(0, AssistantManagerText.AttackersDoingWellLosing.Count)], AssistantManagerText.GetReplacements("", "", "", ""))} ") : (attackerScore <= 0 ? $"{$"{str}{Translation.TemplateReplace(AssistantManagerText.AttackersDoingPoorlyDraw[Random.Range(0, AssistantManagerText.AttackersDoingPoorlyDraw.Count)], AssistantManagerText.GetReplacements("", "", "", ""))} "}{AssistantManagerText.GetTextForAreaAttackersDoingPoorly(values)} " : $"{str}{Translation.TemplateReplace(AssistantManagerText.AttackersDoingWellDraw[Random.Range(0, AssistantManagerText.AttackersDoingWellDraw.Count)], AssistantManagerText.GetReplacements("", "", "", ""))} ")) : (attackerScore <= 0 ? $"{$"{str}{Translation.TemplateReplace(AssistantManagerText.AttackersDoingPoorlyWinning[Random.Range(0, AssistantManagerText.AttackersDoingPoorlyWinning.Count)], AssistantManagerText.GetReplacements("", "", "", ""))} "}{AssistantManagerText.GetTextForAreaAttackersDoingPoorly(values)} " : $"{str}{Translation.TemplateReplace(AssistantManagerText.AttackersDoingWellWinning[Random.Range(0, AssistantManagerText.AttackersDoingWellWinning.Count)], AssistantManagerText.GetReplacements("", "", "", ""))} ");
  }

  private static string GetTextForAreaAttackersDoingPoorly(List<int> values)
  {
    string attackersDoingPoorly = "";
    int num1 = -1;
    int num2 = 0;
    for (int index = 0; index < values.Count; ++index)
    {
      if (values[index] < num2)
      {
        num2 = values[index];
        num1 = index;
      }
    }
    switch (num1)
    {
      case 0:
        attackersDoingPoorly = Translation.TemplateReplace(AssistantManagerText.AttackerPoorPossession[Random.Range(0, AssistantManagerText.AttackerPoorPossession.Count)], AssistantManagerText.GetReplacements("", "", "", ""));
        break;
      case 1:
        attackersDoingPoorly = Translation.TemplateReplace(AssistantManagerText.AttackerPoorAccuracy[Random.Range(0, AssistantManagerText.AttackerPoorAccuracy.Count)], AssistantManagerText.GetReplacements("", "", "", ""));
        break;
      case 2:
        attackersDoingPoorly = Translation.TemplateReplace(AssistantManagerText.AttackersIntercepted[Random.Range(0, AssistantManagerText.AttackersIntercepted.Count)], AssistantManagerText.GetReplacements("", "", "", ""));
        break;
    }
    return attackersDoingPoorly;
  }

  public static void InitHalfTimeScoreTranslations()
  {
    AssistantManagerText.HalfTimeDrawingText.Clear();
    AssistantManagerText.HalfTimeDrawingText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.halfTimeDraw1));
    AssistantManagerText.HalfTimeDrawingText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.halfTimeDraw2));
    AssistantManagerText.HalfTimeWinningText.Clear();
    AssistantManagerText.HalfTimeWinningText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.halfTimeWin1));
    AssistantManagerText.HalfTimeWinningText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.halfTimeWin2));
    AssistantManagerText.HalfTimeLosingText.Clear();
    AssistantManagerText.HalfTimeLosingText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.halfTimeLose1));
    AssistantManagerText.HalfTimeLosingText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.halfTimeLose2));
  }

  public static string GetHalfTimeScoreText(int myScore, int opponentScore)
  {
    if (myScore == opponentScore)
      return AssistantManagerText.HalfTimeDrawingText[Random.Range(0, AssistantManagerText.HalfTimeDrawingText.Count)];
    return myScore > opponentScore ? AssistantManagerText.HalfTimeWinningText[Random.Range(0, AssistantManagerText.HalfTimeWinningText.Count)] : AssistantManagerText.HalfTimeLosingText[Random.Range(0, AssistantManagerText.HalfTimeLosingText.Count)];
  }

  public static void InitNearEndTranslations()
  {
    AssistantManagerText.NearEndDrawingText.Clear();
    AssistantManagerText.NearEndDrawingText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.nearEndDraw1));
    AssistantManagerText.NearEndDrawingText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.nearEndDraw2));
    AssistantManagerText.NearEndWinningText.Clear();
    AssistantManagerText.NearEndWinningText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.nearEndWinning1));
    AssistantManagerText.NearEndWinningText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.nearEndWinning1));
    AssistantManagerText.NearEndLosingText.Clear();
    AssistantManagerText.NearEndLosingText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.nearEndLoss1));
    AssistantManagerText.NearEndLosingText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.nearEndLoss2));
    AssistantManagerText.HopelessLoss.Clear();
    AssistantManagerText.HopelessLoss.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.hopelessLoss1));
    AssistantManagerText.HopelessLoss.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.hopelessLoss2));
    AssistantManagerText.EasyVictory.Clear();
    AssistantManagerText.EasyVictory.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.easyWin1));
    AssistantManagerText.EasyVictory.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.easyWin2));
  }

  public static string GetNearEndScoreText(int myScore, int opponentScore)
  {
    if (myScore == opponentScore)
      return AssistantManagerText.NearEndDrawingText[Random.Range(0, AssistantManagerText.NearEndDrawingText.Count)];
    return myScore > opponentScore ? (!AssistantManager.Instance.IsPlayerWinningByLargeMargin() || AssistantManagerText.EasyVictory.Count == 0 ? AssistantManagerText.NearEndWinningText[Random.Range(0, AssistantManagerText.NearEndWinningText.Count)] : AssistantManagerText.GetRandomStringFromList(AssistantManagerText.EasyVictory)) : (!AssistantManager.Instance.IsPlayerLosingByLargeMargin() || AssistantManagerText.HopelessLoss.Count == 0 ? AssistantManagerText.NearEndLosingText[Random.Range(0, AssistantManagerText.NearEndLosingText.Count)] : AssistantManagerText.GetRandomStringFromList(AssistantManagerText.HopelessLoss));
  }

  public static string GetPoorPerformanceText(string prefix)
  {
    return prefix + AssistantManagerText.PoorPerformanceText[Random.Range(0, AssistantManagerText.PoorPerformanceText.Count)];
  }

  public static void InitRatingsTranslation()
  {
    AssistantManagerText.RatingsText.Clear();
    AssistantManagerText.RatingsText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerLowRating1));
    AssistantManagerText.RatingsText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerLowRating2));
  }

  public static string GetRatingsText(string nameOfPlayer)
  {
    return Translation.TemplateReplace(AssistantManagerText.RatingsText[Random.Range(0, AssistantManagerText.RatingsText.Count)], AssistantManagerText.GetReplacements(nameOfPlayer, "", "", ""));
  }

  public static void InitCardWarningTranslation()
  {
    AssistantManagerText.CardWarningText.Clear();
    AssistantManagerText.CardWarningText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.cardWarning1));
    AssistantManagerText.CardWarningText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.cardWarning2));
  }

  public static string GetCardWarningText(string playerWarned)
  {
    return Translation.TemplateReplace(AssistantManagerText.CardWarningText[Random.Range(0, AssistantManagerText.CardWarningText.Count)], AssistantManagerText.GetReplacements(playerWarned, "", "", ""));
  }

  public static string GetInjuryWarningText(string playerInjured)
  {
    return Translation.TemplateReplace(AssistantManagerText.InjuryWarningText[Random.Range(0, AssistantManagerText.InjuryWarningText.Count)], AssistantManagerText.GetReplacements(playerInjured, "", "", ""));
  }

  public static void InitTiredTranslations()
  {
    AssistantManagerText.FitnessWarningText.Clear();
    AssistantManagerText.FitnessWarningText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerTired1));
    AssistantManagerText.FitnessWarningText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerTired2));
    AssistantManagerText.FitnessWarningText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerTired3));
    AssistantManagerText.FitnessSubWarningText.Clear();
    AssistantManagerText.FitnessSubWarningText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerVTired1));
    AssistantManagerText.FitnessSubWarningText.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerVTired2));
  }

  public static string GetFitnessWarningText(string prefix)
  {
    return Translation.TemplateReplace(AssistantManagerText.FitnessWarningText[Random.Range(0, AssistantManagerText.FitnessWarningText.Count)], AssistantManagerText.GetReplacements(prefix, "", "", ""));
  }

  public static string GetFitnessSubWarningText(string prefix)
  {
    return Translation.TemplateReplace(AssistantManagerText.FitnessSubWarningText[Random.Range(0, AssistantManagerText.FitnessSubWarningText.Count)], AssistantManagerText.GetReplacements(prefix, "", "", ""));
  }

  public static void InitFormationComparisonTranslation()
  {
    AssistantManagerText.PlayerAttackersOutnumberdDefence.Clear();
    AssistantManagerText.PlayerAttackersOutnumberdDefence.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerAtkDis1));
    AssistantManagerText.PlayerAttackersOutnumberDefence.Clear();
    AssistantManagerText.PlayerAttackersOutnumberDefence.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerAtkAdv1));
    AssistantManagerText.PlayerMidfieldOutnumberedByOppMidfield.Clear();
    AssistantManagerText.PlayerMidfieldOutnumberedByOppMidfield.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerMidDis1));
    AssistantManagerText.PlayerMidfieldOutnumberOppMidfield.Clear();
    AssistantManagerText.PlayerMidfieldOutnumberOppMidfield.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerMidAdv1));
    AssistantManagerText.PlayerDefenceOutnumberAttackers.Clear();
    AssistantManagerText.PlayerDefenceOutnumberAttackers.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerDefAdv1));
    AssistantManagerText.PlayerDefenceOutnumberdAttackers.Clear();
    AssistantManagerText.PlayerDefenceOutnumberdAttackers.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.playerDefDis));
  }

  public static string GetFormationWarningString(
    int attackerDifference,
    int midfieldDifference,
    int defenderDifference)
  {
    string formationWarningString = "";
    if (midfieldDifference > 1)
      formationWarningString = $"{formationWarningString}{AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PlayerMidfieldOutnumberOppMidfield)} ";
    else if (midfieldDifference < -1)
      formationWarningString = $"{formationWarningString}{AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PlayerMidfieldOutnumberedByOppMidfield)} ";
    if (attackerDifference > -2)
      formationWarningString = $"{formationWarningString}{AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PlayerAttackersOutnumberDefence)} ";
    else if (attackerDifference <= -2)
      formationWarningString = $"{formationWarningString}{AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PlayerAttackersOutnumberdDefence)} ";
    if (defenderDifference >= 2)
      formationWarningString = $"{formationWarningString}{AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PlayerDefenceOutnumberAttackers)} ";
    else if (defenderDifference <= 0)
      formationWarningString = $"{formationWarningString}{AssistantManagerText.GetRandomStringFromList(AssistantManagerText.PlayerDefenceOutnumberdAttackers)} ";
    return formationWarningString;
  }

  public static void InitMidfieldTranslations()
  {
    AssistantManagerText.MidfieldDoingPoorlyDraw.Clear();
    AssistantManagerText.MidfieldDoingPoorlyDraw.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldPoorDraw1));
    AssistantManagerText.MidfieldDoingPoorlyDraw.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldPoorDraw2));
    AssistantManagerText.MidfieldDoingPoorlyLose.Clear();
    AssistantManagerText.MidfieldDoingPoorlyLose.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldPoorLose1));
    AssistantManagerText.MidfieldDoingPoorlyLose.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldPoorLose2));
    AssistantManagerText.MidfieldDoingPoorlyWin.Clear();
    AssistantManagerText.MidfieldDoingWellDraw.Clear();
    AssistantManagerText.MidfieldDoingWellDraw.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldWellDraw1));
    AssistantManagerText.MidfieldDoingWellDraw.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldWellDraw2));
    AssistantManagerText.MidfieldDoingWellWin.Clear();
    AssistantManagerText.MidfieldDoingWellWin.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldWellWin1));
    AssistantManagerText.MidfieldDoingWellWin.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldWellWin2));
    AssistantManagerText.MidfieldDoingWellLose.Clear();
    AssistantManagerText.MidfieldDoingWellLose.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldWellLose1));
    AssistantManagerText.MidfieldDoingWellLose.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldWellLose2));
    AssistantManagerText.MidfieldersNotMovingBall.Clear();
    AssistantManagerText.MidfieldersNotMovingBall.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldBall1));
    AssistantManagerText.MidfieldersNotMovingBall.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldBall2));
    AssistantManagerText.MidfieldPoorPossession.Clear();
    AssistantManagerText.MidfieldPoorPossession.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldPoorPos1));
    AssistantManagerText.MidfieldPoorPossession.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldPoorPos2));
    AssistantManagerText.MidfieldPoorAccuracy.Clear();
    AssistantManagerText.MidfieldPoorAccuracy.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldPoorAcc2));
    AssistantManagerText.MidfieldPoorAccuracy.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.midfieldPoorAcc1));
  }

  public static string GetMidfielderAnalysisText(
    List<int> values,
    int playerScore,
    int opponentScore,
    int midfielderScore)
  {
    bool flag1 = false;
    bool flag2 = false;
    if (playerScore > opponentScore)
      flag1 = true;
    else if (playerScore == opponentScore)
    {
      flag2 = true;
    }
    else
    {
      flag1 = false;
      flag2 = false;
    }
    string str = "";
    return !flag1 ? (!flag2 ? (midfielderScore <= 0 ? $"{$"{str}{AssistantManagerText.MidfieldDoingPoorlyLose[Random.Range(0, AssistantManagerText.AttackersDoingPoorlyLosing.Count)]} "}{AssistantManagerText.GetTextForAreaMidfieldersDoingPoorly(values)} " : $"{str}{AssistantManagerText.MidfieldDoingWellLose[Random.Range(0, AssistantManagerText.AttackersDoingWellLosing.Count)]} ") : (midfielderScore <= 0 ? $"{$"{str}{AssistantManagerText.MidfieldDoingPoorlyDraw[Random.Range(0, AssistantManagerText.AttackersDoingPoorlyDraw.Count)]} "}{AssistantManagerText.GetTextForAreaMidfieldersDoingPoorly(values)} " : $"{str}{AssistantManagerText.MidfieldDoingWellDraw[Random.Range(0, AssistantManagerText.AttackersDoingWellDraw.Count)]} ")) : (midfielderScore <= 0 ? $"{$"{str}{AssistantManagerText.MidfieldDoingPoorlyWin[Random.Range(0, AssistantManagerText.AttackersDoingPoorlyWinning.Count)]} "}{AssistantManagerText.GetTextForAreaMidfieldersDoingPoorly(values)} " : $"{str}{AssistantManagerText.MidfieldDoingWellWin[Random.Range(0, AssistantManagerText.AttackersDoingWellWinning.Count)]} ");
  }

  private static string GetTextForAreaMidfieldersDoingPoorly(List<int> values)
  {
    string midfieldersDoingPoorly = "";
    int num1 = -1;
    int num2 = 0;
    for (int index = 0; index < values.Count; ++index)
    {
      if (values[index] < num2)
      {
        num2 = values[index];
        num1 = index;
      }
    }
    switch (num1)
    {
      case 0:
        midfieldersDoingPoorly = AssistantManagerText.MidfieldPoorPossession[Random.Range(0, AssistantManagerText.AttackerPoorPossession.Count)];
        break;
      case 1:
        midfieldersDoingPoorly = AssistantManagerText.MidfieldPoorAccuracy[Random.Range(0, AssistantManagerText.AttackerPoorAccuracy.Count)];
        break;
      case 2:
        midfieldersDoingPoorly = AssistantManagerText.MidfieldersNotMovingBall[Random.Range(0, AssistantManagerText.MidfieldersNotMovingBall.Count)];
        break;
    }
    return midfieldersDoingPoorly;
  }

  public static void InitNumShotsTranslation()
  {
    AssistantManagerText.OnLowShots.Clear();
    AssistantManagerText.OnLowShots.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.numShots1));
    AssistantManagerText.OnLowShots.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.numShots2));
  }

  public static string GetLowShotsText()
  {
    return AssistantManagerText.GetRandomStringFromList(AssistantManagerText.OnLowShots);
  }

  public static string GetPreMatchFormationComment(string formationName, int attack, int defence)
  {
    string formationComment = Translation.TemplateReplace(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.FormationComment), AssistantManagerText.GetReplacements("", "", "", formationName));
    int num = attack - defence;
    if (num < -1)
      formationComment += Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.Defensive), AssistantManagerText.GetReplacements("", "", "", formationName));
    else if (num > 1)
      formationComment += Translation.TemplateReplace(AssistantManagerText.GetRandomStringFromList(AssistantManagerText.Aggressive), AssistantManagerText.GetReplacements("", "", "", formationName));
    return formationComment;
  }

  public static void InitFormationCommentTranslation()
  {
    AssistantManagerText.Aggressive.Clear();
    AssistantManagerText.Aggressive.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.aggressive1));
    AssistantManagerText.Aggressive.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.aggressive2));
    AssistantManagerText.Defensive.Clear();
    AssistantManagerText.Defensive.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defensive1));
    AssistantManagerText.Defensive.Add(MatchdayData.instance.GetTranslation.Execute(AssistantManagerText.defensive1));
  }

  public static string GetRandomStringFromList(List<string> vals)
  {
    return vals == null || vals.Count == 0 ? "" : vals[Random.Range(0, vals.Count)];
  }

  public static Dictionary<string, string> GetReplacements(
    string playerName = "",
    string compName = "",
    string areaName = "",
    string formation = "")
  {
    return new Dictionary<string, string>()
    {
      {
        "Opponent Club Name",
        SeController.instance.match.teams[SeController.instance.match.oppositionTeam].teamInfo.name
      },
      {
        "Player Name",
        playerName
      },
      {
        "Cup Name",
        compName
      },
      {
        "Area Name",
        areaName
      },
      {
        "Formation",
        formation
      }
    };
  }

  public static Dictionary<string, string> GetReplacements(
    int playerNum = 0,
    string compName = "",
    string areaName = "",
    string formation = "")
  {
    return new Dictionary<string, string>()
    {
      {
        "Opponent Club Name",
        SeController.instance.match.teams[SeController.instance.match.oppositionTeam].teamInfo.name
      },
      {
        "Player Name",
        MatchEventManager.Instance.IndexToPlayerName(SeController.instance.match.managedTeam, playerNum)
      },
      {
        "Cup Name",
        compName
      },
      {
        "Area Name",
        areaName
      },
      {
        "Formation",
        formation
      }
    };
  }
}
