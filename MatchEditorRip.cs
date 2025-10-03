// Decompiled with JetBrains decompiler
// Type: MatchEditorRip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class MatchEditorRip : MonoBehaviour
{
  public PropertyDrawer engineParametersDrawer;
  public PropertyDrawer decisionParametersDrawer;
  public bool decisionWeightModded;

  private void Start()
  {
    this.engineParametersDrawer = this.GetComponentInChildren<PropertyDrawer>();
    this.decisionParametersDrawer = this.engineParametersDrawer.ContentsBox.transform.Find("Decisions").GetComponent<PropertyDrawer>();
    this.DrawDecisionWeightParameters();
  }

  public void DrawDecisionWeightParameters()
  {
    GameObject gameObject1 = this.decisionParametersDrawer.ContentsBox.transform.GetChild(0).gameObject;
    PropertyDrawer component = gameObject1.GetComponent<PropertyDrawer>();
    GameObject gameObject2 = component.ContentsBox.transform.GetChild(0).gameObject;
    GameObject gameObject3 = component.ContentsBox.transform.GetChild(1).gameObject;
    GameObject gameObject4 = gameObject2.transform.GetChild(0).gameObject;
    for (int index = 1; index < this.decisionParametersDrawer.ContentsBox.transform.childCount; ++index)
      Object.Destroy((Object) this.decisionParametersDrawer.ContentsBox.transform.GetChild(index).gameObject);
    gameObject1.SetActive(true);
    PropertyDrawer parent1 = this.DrawDecisionDrawer(gameObject1, "Dribble", cMatchSetup.DRIBBLE_WEIGHT);
    GameObject parent2 = this.DrawDecisionGrid(parent1, gameObject2);
    this.DrawParameterBox(parent2, gameObject4, " Byline ", cMatchSetup.DRIBBLE_BYLINE_WEIGHT);
    this.DrawParameterBox(parent2, gameObject4, " Hold ", cMatchSetup.DRIBBLE_HOLD_WEIGHT);
    this.DrawParameterBox(parent2, gameObject4, " Slow ", cMatchSetup.DRIBBLE_SLOW_WEIGHT);
    this.DrawParameterBox(parent2, gameObject4, " Advance ", cMatchSetup.DRIBBLE_ADVANCE_WEIGHT);
    this.DrawParameterBox(parent2, gameObject4, " Wide ", cMatchSetup.DRIBBLE_WIDE_WEIGHT);
    this.DrawParameterBox(parent2, gameObject4, " Inside ", cMatchSetup.DRIBBLE_INSIDE_WEIGHT);
    this.DrawParameterBox(parent2, gameObject4, " Cut Inside ", cMatchSetup.DRIBBLE_CUT_INSIDE_WEIGHT);
    this.DrawParameterBox(parent2, gameObject4, " Knock and Run ", cMatchSetup.DRIBBLE_KNOCK_AND_RUN_WEIGHT);
    this.DrawParameterBox(parent2, gameObject4, " Midfield Take On ", cMatchSetup.DRIBBLE_TAKE_ON_WEIGHT);
    this.DrawParameterBox(parent2, gameObject4, " Around Keeper ", cMatchSetup.DRIBBLE_AROUND_KEEPER_WEIGHT);
    this.DrawDecisionSeperator(parent1, gameObject3);
    GameObject parent3 = this.DrawDecisionGrid(parent1, gameObject2);
    this.DrawParameterBox(parent3, gameObject4, "Chain Recovery Time", cMatchSetup.DRIBBLE_CHAIN_RECOVER_TIME);
    this.DrawParameterBox(parent3, gameObject4, "Chain Increase Time", cMatchSetup.DRIBBLE_CHAIN_INCREASE_TIME);
    this.DrawParameterBox(parent3, gameObject4, "Chain Impact", cMatchSetup.DRIBBLE_CHAIN_IMPACT);
    this.DrawParameterBox(parent3, gameObject4, "Through On Goal Multiplier", cMatchSetup.DRIBBLE_THROUGH_ON_GOAL_MULTIPLIER);
    GameObject parent4 = this.DrawDecisionGrid(this.DrawDecisionDrawer(gameObject1, "Long Ball", cMatchSetup.LONGBALL_WEIGHT), gameObject2);
    this.DrawParameterBox(parent4, gameObject4, "Cross Weight", cMatchSetup.CROSS_WEIGHT);
    this.DrawParameterBox(parent4, gameObject4, "Clear Weight", cMatchSetup.CLEAR_WEIGHT);
    this.DrawParameterBox(parent4, gameObject4, "Clear Panic Weight", cMatchSetup.CLEAR_PANIC_WEIGHT);
    this.DrawParameterBox(parent4, gameObject4, "Clear Panic Chance", cMatchSetup.CLEAR_PANIC_CHANCE);
    PropertyDrawer parent5 = this.DrawDecisionDrawer(gameObject1, "Space Ball", cMatchSetup.SPACEBALL_WEIGHT);
    GameObject parent6 = this.DrawDecisionGrid(parent5, gameObject2);
    this.DrawParameterBox(parent6, gameObject4, "Distance Weight", cSpaceballConfig.SPACE_BALL_DIST_WEIGHT);
    this.DrawParameterBox(parent6, gameObject4, "Kick Distance Weight", cSpaceballConfig.SPACE_BALL_KICK_DIST_WEIGHT);
    this.DrawParameterBox(parent6, gameObject4, "Velocity to Target Weight", cSpaceballConfig.SPACE_BALL_VEL_WEIGHT);
    this.DrawParameterBox(parent6, gameObject4, "Goal Distance Weight", cSpaceballConfig.SPACE_BALL_GOAL_DIST_WEIGHT);
    this.DrawParameterBox(parent6, gameObject4, "Threat Weight", cSpaceballConfig.SPACE_BALL_THREAT_WEIGHT);
    this.DrawParameterBox(parent6, gameObject4, "Space Radius", cSpaceballConfig.SPACE_BALL_BOX_WEIGHT);
    GameObject parent7 = this.DrawDecisionGrid(parent5, gameObject2);
    this.DrawParameterBox(parent7, gameObject4, "Playmaker Mod", cSpaceballConfig.SPACE_BALL_PLAYMAKER_MODIFIER);
    this.DrawParameterBox(parent7, gameObject4, "Target Man Mod", cSpaceballConfig.SPACE_BALL_TARGETMAN_MODIFIER);
    this.DrawParameterBox(parent7, gameObject4, "Tactics Attack Side Mod", cSpaceballConfig.SPACE_BALL_SIDE_WEIGHT);
    this.DrawParameterBox(parent7, gameObject4, "Tactics Attack Flank Mod", cSpaceballConfig.SPACE_BALL_FLANK_WEIGHT);
    GameObject parent8 = this.DrawDecisionGrid(parent5, gameObject2);
    this.DrawParameterBox(parent8, gameObject4, "Opposition Search Radius", cSpaceballConfig.SPACE_BALL_SPACE_SEARCH_RADIUS);
    this.DrawParameterBox(parent8, gameObject4, "Exclusion Radius", cSpaceballConfig.SPACE_BALL_SPACE_SEARCH_EXCLUSION);
    this.DrawParameterBox(parent8, gameObject4, "Multiple Player Impact", cSpaceballConfig.SPACE_BALL_MULTIPLE_PLAYER_INFLUENCE);
    this.DrawParameterBox(parent8, gameObject4, "Ahead Search Radius", cSpaceballConfig.SPACE_BALL_SEARCH_AHEAD_DISTANCE);
    this.DrawParameterBox(parent8, gameObject4, "Midfield Space Required", cSpaceballConfig.SPACE_BALL_MIDFIELD_SPACE_REQUIRED);
    GameObject parent9 = this.DrawDecisionGrid(parent5, gameObject2);
    this.DrawParameterBox(parent9, gameObject4, "Confidence Impact", cSpaceballConfig.SPACE_BALL_CONFIDENCE_IMPACT);
    this.DrawParameterBox(parent9, gameObject4, "Flair Impact", cSpaceballConfig.SPACE_BALL_FLAIR_IMPACT);
    this.DrawParameterBox(parent9, gameObject4, "Patience Impact", cSpaceballConfig.SPACE_BALL_PATIENCE_IMPACT);
    PropertyDrawer parent10 = this.DrawDecisionDrawer(gameObject1, "Through Ball", cMatchSetup.THROUGH_BALL_WEIGHT);
    GameObject parent11 = this.DrawDecisionGrid(parent10, gameObject2);
    this.DrawParameterBox(parent11, gameObject4, "Distance Weight", cSpaceballConfig.THROUGH_BALL_DIST_WEIGHT);
    this.DrawParameterBox(parent11, gameObject4, "Kick Distance Weight", cSpaceballConfig.THROUGH_BALL_KICK_DIST_WEIGHT);
    this.DrawParameterBox(parent11, gameObject4, "Velocity to Target Weight", cSpaceballConfig.THROUGH_BALL_VEL_WEIGHT);
    this.DrawParameterBox(parent11, gameObject4, "Goal Distance Weight", cSpaceballConfig.THROUGH_BALL_GOAL_DIST_WEIGHT);
    this.DrawParameterBox(parent11, gameObject4, "Threat Weight", cSpaceballConfig.THROUGH_BALL_THREAT_WEIGHT);
    this.DrawParameterBox(parent11, gameObject4, "Space Radius", cSpaceballConfig.THROUGH_BALL_BOX_WEIGHT);
    GameObject parent12 = this.DrawDecisionGrid(parent10, gameObject2);
    this.DrawParameterBox(parent12, gameObject4, "Playmaker Mod", cSpaceballConfig.THROUGH_BALL_PLAYMAKER_MODIFIER);
    this.DrawParameterBox(parent12, gameObject4, "Target Man Mod", cSpaceballConfig.THROUGH_BALL_TARGETMAN_MODIFIER);
    this.DrawParameterBox(parent12, gameObject4, "Tactics Attack Side Mod", cSpaceballConfig.THROUGH_BALL_SIDE_WEIGHT);
    this.DrawParameterBox(parent12, gameObject4, "Tactics Attack Flank Mod", cSpaceballConfig.THROUGH_BALL_FLANK_WEIGHT);
    GameObject parent13 = this.DrawDecisionGrid(parent10, gameObject2);
    this.DrawParameterBox(parent13, gameObject4, "Opposition Search Radius", cSpaceballConfig.THROUGH_BALL_SPACE_SEARCH_RADIUS);
    this.DrawParameterBox(parent13, gameObject4, "Exclusion Radius", cSpaceballConfig.THROUGH_BALL_SPACE_SEARCH_EXCLUSION);
    this.DrawParameterBox(parent13, gameObject4, "Multiple Player Impact", cSpaceballConfig.THROUGH_BALL_MULTIPLE_PLAYER_INFLUENCE);
    this.DrawParameterBox(parent13, gameObject4, "Ahead Search Radius", cSpaceballConfig.THROUGH_BALL_SEARCH_AHEAD_DISTANCE);
    this.DrawParameterBox(parent13, gameObject4, "Midfield Space Required", cSpaceballConfig.THROUGH_BALL_MIDFIELD_SPACE_REQUIRED);
    GameObject parent14 = this.DrawDecisionGrid(parent10, gameObject2);
    this.DrawParameterBox(parent14, gameObject4, "Confidence Impact", cSpaceballConfig.THROUGH_BALL_CONFIDENCE_IMPACT);
    this.DrawParameterBox(parent14, gameObject4, "Flair Impact", cSpaceballConfig.THROUGH_BALL_FLAIR_IMPACT);
    this.DrawParameterBox(parent14, gameObject4, "Patience Impact", cSpaceballConfig.THROUGH_BALL_PATIENCE_IMPACT);
    PropertyDrawer parent15 = this.DrawDecisionDrawer(gameObject1, "Other", (EditableFloat) null);
    GameObject parent16 = this.DrawDecisionGrid(parent15, gameObject2);
    this.DrawParameterBox(parent16, gameObject4, " Pass Weight ", cMatchSetup.PASS_WEIGHT);
    this.DrawParameterBox(parent16, gameObject4, " Backpass Weight ", cMatchSetup.BACKPASS_WEIGHT);
    GameObject parent17 = this.DrawDecisionGrid(parent15, gameObject2);
    this.DrawParameterBox(parent17, gameObject4, " Hold Weight ", cMatchSetup.HOLD_WEIGHT);
    this.DrawParameterBox(parent17, gameObject4, " Standoff Weight ", cMatchSetup.STANDOFF_WEIGHT);
    GameObject parent18 = this.DrawDecisionGrid(parent15, gameObject2);
    this.DrawParameterBox(parent18, gameObject4, " Shoot Weight ", cMatchSetup.SHOOT_WEIGHT);
    this.DrawParameterBox(parent18, gameObject4, "Work Done Strength", cMatchSetup.WORK_DONE_STRENGTH);
    this.DrawParameterBox(parent18, gameObject4, "Ball Contest Distance", cMatchSetup.FREE_BALL_CONTEST_DISTANCE);
    GameObject parent19 = this.DrawDecisionGrid(parent15, gameObject2);
    this.DrawParameterBox(parent19, gameObject4, "Kick Offset Distance", cMatchSetup.KICK_OFFSET_DISTANCE);
    this.DrawParameterBox(parent19, gameObject4, "Kick Offset Angle", cMatchSetup.KICK_OFFSET_ANGLE);
    GameObject parent20 = this.DrawDecisionGrid(parent15, gameObject2);
    this.DrawParameterBox(parent20, gameObject4, "First time shot facing angle", cMatchSetup.SHOOT_FIRST_TIME_FACING_ANGLE);
    this.DrawParameterBox(parent20, gameObject4, "First time shot movement angle", cMatchSetup.SHOOT_FIRST_TIME_MOVEMENT_ANGLE);
    GameObject parent21 = this.DrawDecisionGrid(parent15, gameObject2);
    this.DrawParameterBox(parent21, gameObject4, "Fuzz Low Min", cMatchSetup.PLAN_SCORE_FUZZ_LOW_RATED_MIN);
    this.DrawParameterBox(parent21, gameObject4, "Fuzz Low Max", cMatchSetup.PLAN_SCORE_FUZZ_LOW_RATED_MAX);
    this.DrawParameterBox(parent21, gameObject4, "Fuzz High Min", cMatchSetup.PLAN_SCORE_FUZZ_HIGH_RATED_MIN);
    this.DrawParameterBox(parent21, gameObject4, "Fuzz High Max", cMatchSetup.PLAN_SCORE_FUZZ_HIGH_RATED_MAX);
    GameObject parent22 = this.DrawDecisionGrid(this.DrawDecisionDrawer(gameObject1, "Goalkeeper", (EditableFloat) null), gameObject2);
    this.DrawParameterBox(parent22, gameObject4, " Catch Weight ", cMatchSetup.CATCH_WEIGHT);
    this.DrawParameterBox(parent22, gameObject4, " Punch Weight ", cMatchSetup.PUNCH_WEIGHT);
    PropertyDrawer parent23 = this.DrawDecisionDrawer(gameObject1, "Pressure", (EditableFloat) null);
    GameObject parent24 = this.DrawDecisionGrid(parent23, gameObject2);
    this.DrawParameterBox(parent24, gameObject4, " DISTANCE ", cMatchSetup.PRESSURE_PLAYER_DISTANCE);
    this.DrawParameterBox(parent24, gameObject4, " CLOSE DISTANCE ", cMatchSetup.PRESSURE_PLAYER_CLOSE_DISTANCE);
    this.DrawParameterBox(parent24, gameObject4, " CLOSE START ", cMatchSetup.PRESSURE_PLAYER_CLOSE_START);
    this.DrawParameterBox(parent24, gameObject4, " ESTIMATED SPEED ", cMatchSetup.PRESSURE_PLAYER_ESTIMATED_SPEED);
    this.DrawParameterBox(parent24, gameObject4, " THREAT DOUBLE UP ", cMatchSetup.PRESSURE_PLAYER_THREAT_DOUBLE_UP);
    GameObject parent25 = this.DrawDecisionGrid(parent23, gameObject2);
    this.DrawParameterBox(parent25, gameObject4, " MIN_SPEED_LOW ", cMatchSetup.PRESSURE_PLAYER_MIN_SPEED_LOW);
    this.DrawParameterBox(parent25, gameObject4, " MIN_SPEED_HIGH ", cMatchSetup.PRESSURE_PLAYER_MIN_SPEED_HIGH);
    this.DrawParameterBox(parent25, gameObject4, " MAX_SPEED_LOW ", cMatchSetup.PRESSURE_PLAYER_MAX_SPEED_LOW);
    this.DrawParameterBox(parent25, gameObject4, " MAX_SPEED_HIGH ", cMatchSetup.PRESSURE_PLAYER_MAX_SPEED_HIGH);
    GameObject parent26 = this.DrawDecisionGrid(parent23, gameObject2);
    this.DrawParameterBox(parent26, gameObject4, " SMOOTHNESS_MARKING_THREAT ", cMatchSetup.PRESSURE_PLAYER_SMOOTHNESS_MARKING_THREAT);
    this.DrawParameterBox(parent26, gameObject4, " SMOOTHNESS_PERSONAL_THREAT ", cMatchSetup.PRESSURE_PLAYER_SMOOTHNESS_PERSONAL_THREAT);
    this.DrawParameterBox(parent26, gameObject4, " FINAL THIRD MULTIPLIER ", cMatchSetup.PRESSURE_PLAYER_FINAL_THIRD_MULTIPLIER);
    GameObject parent27 = this.DrawDecisionGrid(this.DrawDecisionDrawer(gameObject1, "Marking", (EditableFloat) null), gameObject2);
    this.DrawParameterBox(parent27, gameObject4, " LOOSE_DISTANCE ", cMatchSetup.MARKING_LOOSE_DISTANCE);
    this.DrawParameterBox(parent27, gameObject4, " TIGHT_DISTANCE ", cMatchSetup.MARKING_TIGHT_DISTANCE);
    this.DrawParameterBox(parent27, gameObject4, " LOOSE_SMOOTHNESS_MIN ", cMatchSetup.MARKING_LOOSE_SMOOTHNESS_MIN);
    this.DrawParameterBox(parent27, gameObject4, " LOOSE_SMOOTHNESS_MAX ", cMatchSetup.MARKING_LOOSE_SMOOTHNESS_MAX);
    GameObject parent28 = this.DrawDecisionGrid(this.DrawDecisionDrawer(gameObject1, "Tackling", (EditableFloat) null), gameObject2);
    this.DrawParameterBox(parent28, gameObject4, "Dribbler Skill Weight", cMatchSetup.TACKLING_DRIBBLER_SKILL_WEIGHT);
    this.DrawParameterBox(parent28, gameObject4, "Tackler Skill Weight", cMatchSetup.TACKLING_TACKLER_SKILL_WEIGHT);
    this.DrawParameterBox(parent28, gameObject4, "Winner Preference", cMatchSetup.TACKLING_TACKLER_WINNER_PREFERENCE);
    gameObject1.SetActive(false);
  }

  private PropertyDrawer DrawDecisionDrawer(
    GameObject templateDropdown,
    string label,
    EditableFloat parameter)
  {
    PropertyDrawer component = Object.Instantiate<GameObject>(templateDropdown, this.decisionParametersDrawer.ContentsBox.transform).GetComponent<PropertyDrawer>();
    component.TopBarText.text = label;
    if (parameter == null)
      component.TopBarInput.gameObject.SetActive(false);
    else
      this.SetUpDecisionInput(component.TopBarInput, parameter);
    component.ContentsBox.transform.GetChild(0).gameObject.SetActive(false);
    component.ContentsBox.transform.GetChild(1).gameObject.SetActive(false);
    return component;
  }

  private GameObject DrawDecisionGrid(PropertyDrawer parent, GameObject templateGrid)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(templateGrid, parent.ContentsBox.transform);
    gameObject.transform.GetChild(0).gameObject.SetActive(false);
    return gameObject;
  }

  private GameObject DrawDecisionSeperator(PropertyDrawer parent, GameObject templateSeperator)
  {
    return Object.Instantiate<GameObject>(templateSeperator, parent.ContentsBox.transform);
  }

  private void DrawParameterBox(
    GameObject parent,
    GameObject templateRow,
    string label,
    EditableFloat parameter)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(templateRow, parent.transform);
    gameObject.transform.Find("Name").GetComponent<Text>().text = label + ":";
    this.SetUpDecisionInput(gameObject.transform.Find("Field").GetComponent<InputField>(), parameter);
  }

  private void SetUpDecisionInput(InputField inputField, EditableFloat parameter)
  {
    inputField.text = parameter.Value.ToString();
    inputField.onEndEdit.AddListener((UnityAction<string>) (value =>
    {
      this.FloatModified(parameter, float.Parse(value));
      this.decisionWeightModded = true;
    }));
    inputField.transform.Find("Modified").gameObject.SetActive(parameter.IsModifiedByMatchEditor);
    inputField.transform.Find("Modified").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      parameter.RevertValue();
      this.DrawDecisionWeightParameters();
    }));
  }

  private void FloatModified(EditableFloat value, float inputVal)
  {
    value.ModifyValue(inputVal);
    this.DrawDecisionWeightParameters();
  }
}
