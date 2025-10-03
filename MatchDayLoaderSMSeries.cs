// Decompiled with JetBrains decompiler
// Type: MatchDayLoaderSMSeries
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using ME;
using ME.Data;
using ME.MatchdayEvent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using VisualEngine;

#nullable disable
public class MatchDayLoaderSMSeries : 
  MatchDayLoaderBase,
  IMatchdayLoader<FixtureInformation, MatchdayFixture, cMatchStats, cMatchSetup, FixtureInformation.TeamData>
{
  private const string EMPTY_STAT_STRING = "-";
  private int tacticsChangeCount = 2;
  private float timeAtHalfTime = -1f;
  private float offsetForHalfTime;

  public MatchdayUISMSeries matchdayUI { get; protected set; }

  private Canvas matchOverlayCanvas { get; set; }

  private GameObject matchViewControls { get; set; }

  public Team oppTeamData { get; set; }

  private GameObject replayUIOverlay { get; set; }

  private MatchCosmeticContainer cosmeticContainer { get; set; } = new MatchCosmeticContainer();

  private FixtureKitHelper fixtureKitHelper { get; set; }

  public MatchDayLoaderSMSeries()
  {
    this.matchdayUI = new MatchdayUISMSeries();
    this.EnableFeature(MatchdayFeature.Minimap);
    this.EnableFeature(MatchdayFeature.OverviewStats);
    this.EnableFeature(MatchdayFeature.Stats);
    this.EnableFeature(MatchdayFeature.Tactics);
    this.EnableFeature(MatchdayFeature.Ratings);
    this.matchdayData.SetIsMultiplayerMatch(false);
    this.matchdayData.FormationPosHandler.Register((DelegateHandlerInOut<DelegateStructs.FormationPos, int[]>.Delegate) (formationPos => FormationData.Formations[formationPos.FormationID].PosData[formationPos.PlayerID].pos));
    this.matchdayData.CountryIDHandler.Register((DelegateHandlerInOut<int, int>.Delegate) (playerID => (int) Game.playerData(playerID).CountryDataId));
    this.matchdayData.IsDflLicensedClub.Register((DelegateHandlerInOut<short, bool>.Delegate) (clubID => DflLicenseHelper.IsDflLicensedClub(clubID)));
    this.matchdayData.GetTeamLogoFilenameHandler.Register((DelegateHandlerInOut<int, string>.Delegate) (teamID => teamID != 0 ? SeController.instance.AwayLogoFilename : SeController.instance.HomeLogoFilename));
    this.matchdayData.GetTranslation.Register((DelegateHandlerInOut<string, string>.Delegate) (key => Translation.GetText(key)));
    this.matchdayData.TemplateReplace.Register((DelegateHandlerInOut<DelegateStructs.StringReplace, string>.Delegate) (replace => Translation.TemplateReplace(replace.OriginalString, replace.Replacements)));
    this.matchdayData.GetMatchBallTransformHandler.Register((DelegateHandlerOut<Transform>.Delegate) (() => SeController.instance.ballVisual));
    this.matchdayData.GetActiveMatchCameraHandler.Register((DelegateHandlerOut<Camera>.Delegate) (() => (UnityEngine.Object) MatchCameraController.instance == (UnityEngine.Object) null ? (Camera) null : MatchCameraController.instance.GetActiveCamera()));
    this.matchdayData.GetOverviewParentHandler.Register((DelegateHandlerOut<GameObject>.Delegate) (() => OverviewParent.Instance.gameObject));
    this.matchdayData.GetCardColourHandler.Register((DelegateHandlerOut<Color>.Delegate) (() => Color.white));
    this.matchdayData.GetTotalPlayerCount.Register((DelegateHandlerOut<int>.Delegate) (() => 18));
    this.matchdayData.GetOutfieldPlayerCount.Register((DelegateHandlerOut<int>.Delegate) (() => 11));
    this.matchdayData.GetSubstitutePlayerCount.Register((DelegateHandlerOut<int>.Delegate) (() => 7));
    this.matchdayData.GetSeControllerTimeHandler.Register((DelegateHandlerOut<float>.Delegate) (() => SeController.instance.time));
    this.matchdayData.GetMatchTimeHandler.Register((DelegateHandlerOut<float>.Delegate) (() => SeController.instance.match.time));
    this.matchdayData.GetMatchSimTimeHandler.Register((DelegateHandlerOut<float>.Delegate) (() => Match.SimTime));
    this.matchdayData.GetDebugSpeedHandler.Register((DelegateHandlerOut<float>.Delegate) (() => SeController.instance.debugGameSpeed));
    this.matchdayData.GetSpeedLevelHandler.Register((DelegateHandlerOut<int>.Delegate) (() => SeController.instance.SpeedLevel));
    this.matchdayData.IsInFastModeHandler.Register((DelegateHandlerOut<bool>.Delegate) (() => SeController.InFastMode));
    this.matchdayData.ArePlayersVisibleHandler.Register((DelegateHandlerOut<bool>.Delegate) (() => CutScenesController.instance.PlayersVisible));
    this.matchdayData.ShowDebugMarkingsHandler.Register((DelegateHandlerOut<bool>.Delegate) (() => SeController.instance.showDebugMarkings));
    this.matchdayData.UseFloodLightsHandler.Register((DelegateHandlerOut<bool>.Delegate) (() => SeController.instance.useFloodLights));
    this.matchdayData.DoesSoccerEngineExistHandler.Register((DelegateHandlerOut<bool>.Delegate) (() => (UnityEngine.Object) SeController.instance != (UnityEngine.Object) null));
    this.matchdayData.DoesMatchExistHandler.Register((DelegateHandlerOut<bool>.Delegate) (() => SeController.instance.match != null));
    this.matchdayData.IsInHightlightHandler.Register((DelegateHandlerOut<bool>.Delegate) (() => SeController.instance.match.highlightState != 1));
    this.matchdayData.IsPlayerOnBallHandler.Register((DelegateHandlerOut<bool>.Delegate) (() => false));
    this.matchdayData.CanHoldBallInEngineStateHandler.Register((DelegateHandlerOut<bool>.Delegate) (() => false));
    this.matchdayData.AudioHandler.Register((DelegateHandlerVoid.Delegate) (() => AudioController.Instance.LoadBackgroundMusic(AudioController.SoundToPlay.MATCH_BACKGROUND)));
    this.matchdayData.CornerGivenUIHandler.Register((DelegateHandlerIn<DelegateStructs.CornerEvent>.Delegate) (cornerEvent => { }));
    this.matchdayData.DoesPlayerHavePendingCustomFormation.Register((DelegateHandlerInOut<TeamID, bool>.Delegate) (teamID => TacticsController.Instance.havePositionsBeenChanged));
    this.matchdayData.ShowScoreboard.Register((DelegateHandlerIn<bool>.Delegate) (show => { }));
    this.matchdayData.ShowCameraOptions.Register((DelegateHandlerIn<bool>.Delegate) (show => { }));
    this.matchdayData.GetTotalSubsAllowed.Register((DelegateHandlerOut<int>.Delegate) (() => 5));
    this.matchdayData.GetFormation.Register((DelegateHandlerInOut<int, ME.Data.FormationData.FormationDataFor2DPitch>.Delegate) (id => FormationData.GetFormation(id)));
    this.matchdayData.events.AddListener<ME.MatchdayEvent.OnServerPauseDone>(new MatchdayEventManager.EventDelegate<ME.MatchdayEvent.OnServerPauseDone>(this.OnServerPauseDone));
    this.matchdayData.PossessionBarUIHandler.Register((DelegateHandlerIn<DelegateStructs.PossessionEvent>.Delegate) (e => { }));
    this.matchdayData.GetSponsorFileName.Register((DelegateHandlerInOut<int, string>.Delegate) (id => SponsorUIData.GetLogoFileName(id)));
    this.matchdayData.GetStadiumCapacity.Register((DelegateHandlerInOut<int, int>.Delegate) (id => Game.instance.g_StadiumData[id].Size));
    this.matchdayData.CountryIDHandler.Register((DelegateHandlerInOut<int, int>.Delegate) (id => (int) Game.playerData(id).CountryDataId));
    this.matchdayData.ShowOverview.Register((DelegateHandlerVoid.Delegate) (() => OverviewTabSelection.Instance.Show()));
    this.matchdayData.HideOverview.Register((DelegateHandlerVoid.Delegate) (() => OverviewTabSelection.Instance.Hide()));
    this.matchdayData.DeactivateOverviewContent.Register((DelegateHandlerVoid.Delegate) (() => OverviewTabSelection.Instance.DeactivateContent()));
    this.matchdayData.SetClubLogo.Register((DelegateHandlerIn<DelegateStructs.ReplaceImage>.Delegate) (image => { }));
    this.matchdayData.ShowMatchPlayerCard.Register((DelegateHandlerIn<bool>.Delegate) (show => { }));
    this.matchdayData.GoalScored.Register((DelegateHandlerIn<DelegateStructs.GoalScoredInfo>.Delegate) (goalInfo => { }));
    this.matchdayData.EndGoalScored.Register((DelegateHandlerVoid.Delegate) (() => { }));
    this.matchdayData.ShotTakenUIHandler.Register((DelegateHandlerIn<DelegateStructs.ShotEvent>.Delegate) (e => { }));
    this.matchdayData.GoalScoredUIHandler.Register((DelegateHandlerIn<DelegateStructs.GoalEvent>.Delegate) (goal => MatchStateUIEventGenerator.Goal(goal)));
    this.matchdayData.ShowMatchOverShield.Register((DelegateHandlerIn<bool>.Delegate) (show => { }));
    this.matchdayData.SetPlayerImage.Register((DelegateHandlerIn<DelegateStructs.ReplaceImage>.Delegate) (img => ImageController.GetInstance().LoadImage(img.ID, img.ImageToReplace, ImageType.Player)));
    this.matchdayData.GetPlayerStat.Register((DelegateHandlerInOut<DelegateStructs.PlayerStatReq, int>.Delegate) (statReq => 1));
    this.matchdayData.ShowDebugMarkingsHandler.Register((DelegateHandlerOut<bool>.Delegate) (() => false));
    this.matchdayData.UseFloodLightsHandler.Register((DelegateHandlerOut<bool>.Delegate) (() => this.matchdayData.IsNightMatch()));
    this.matchdayData.GetPlayerCircleHandler.Register((DelegateHandlerIn<DelegateStructs.PlayerCircleAssignment>.Delegate) (p => { }));
    this.matchdayData.InitOppTacticsAnalysis.Register((DelegateHandlerIn<TeamID>.Delegate) (homeAway =>
    {
      TeamID teamId = homeAway == TeamID.HOME ? TeamID.AWAY : TeamID.HOME;
      TacticsOpposition.Instance.SetOppClubDetails();
      TacticsOpposition.Instance.OppTactics = SeController.instance.match.getTeamTactics(teamId, true);
      TacticsOpposition.Instance.OppTeamStats = SeController.instance.match.matchStats.teams[teamId];
      TacticsOpposition.Instance.fixtureInfo = SeController.instance.match.fixtureInfo;
    }));
    this.matchdayData.AssistantManAdviceCheck.Register((DelegateHandlerIn<float>.Delegate) (time =>
    {
      if (MemoryOptions.GetMemoryOptionEnabled(MemoryOption.Type.DISABLE_AM) || SeController.highlightMode == 5)
        return;
      AssistantManager.Instance.AdviceCheck(time);
    }));
    this.matchdayData.SetPenaltyUIActive.Register((DelegateHandlerIn<bool>.Delegate) (val => PenaltyShootoutUI.Instance.SetUIActive(val)));
    this.matchdayData.SetPenaltyScores = (Action<int, int>) ((v1, v2) => PenaltyShootoutUI.Instance.UpdatePenaltyShootoutScores(v1, v2));
    this.matchdayData.IsCreateClubSave.Register(new DelegateHandlerOut<bool>.Delegate(this.IsCreatedClub));
    this.matchdayData.GetMatchRatingDiff.Register(new DelegateHandlerOut<int>.Delegate(this.GetClubDiff));
    this.matchdayData.LeaveMatch.Register((DelegateHandlerVoid.Delegate) (() => DontDestroySingleton<SceneController>.Instance.LoadMainScene()));
    this.matchdayData.InitOppTactics.Register((DelegateHandlerVoid.Delegate) (() =>
    {
      TeamID teamId = SeController.instance.GetUserHomeAway() == TeamID.HOME ? TeamID.AWAY : TeamID.HOME;
      if (!((UnityEngine.Object) TacticsOpposition.Instance != (UnityEngine.Object) null) || TacticsOpposition.Instance.OppTactics != null)
        return;
      TacticsOpposition.Instance.OppTactics = SeController.instance.match.getTeamTactics(teamId, true);
      TacticsOpposition.Instance.OppTeamStats = SeController.instance.match.matchStats.teams[teamId];
      TacticsOpposition.Instance.fixtureInfo = SeController.instance.match.fixtureInfo;
      TacticsOpposition.Instance.TacticsControls = SeController.instance.TacticsControls;
      TacticsOpposition.Instance.SetOppClubDetails();
    }));
    this.matchdayData.IsPlayerInjured.Register((DelegateHandlerInOut<int, bool>.Delegate) (playerID => Game.instance.g_PlayerData[playerID].IsInjured));
    this.matchdayData.GetContCompStage.Register(new DelegateHandlerOut<int>.Delegate(this.GetContinentalGroupStage));
    this.matchdayData.SetYellowCard.Register((DelegateHandlerIn<int>.Delegate) (playerID => TacticsController.GetInstance().SetPlayerYellowCards(playerID)));
    this.matchdayData.GetClubName.Register((DelegateHandlerInOut<short, string>.Delegate) (clubID => Club.GetName(clubID)));
    ModularMatchLoader.LoadInMatchDelegates();
    this.matchdayData.SetSceneQuality.Register((DelegateHandlerVoid.Delegate) (() =>
    {
      if (global::UI.GetInstance().instantMatchMode)
        return;
      if (SeController.InFastMode)
        DontDestroySingleton<SceneController>.Instance.ChangeQuality(SceneController.QualitySetting.LOWEST);
      else
        DontDestroySingleton<SceneController>.Instance.ChangeQuality(SceneController.QualitySetting.MATCH);
    }));
    this.matchdayData.PopulateClubBadge = (MatchdayData.PopulateImage) ((id, image) => this.matchdayUI.LoadClubBadgeIntoImage(id, image));
    this.matchdayData.GetBestSubInMatch = new MatchdayData.GetBestSub(Team.GetBestSub);
    this.matchdayData.OnOppTacticsChange = (MatchdayData.SetOppositionTacticsChangeMade) (newTactics =>
    {
      TacticsOpposition.Instance.OppTactics = newTactics;
      TacticsOpposition.Instance.HaveTacticsChanged = true;
    });
    this.matchdayData.GetIRLKit.Register((DelegateHandlerIn<DelegateStructs.PlayerMaterialAssignment>.Delegate) (materialAssignment => { }));
    this.matchdayData.ShouldStripCutscenes = (MatchdayData.GetQualitySetting) (() => MatchFeatureStripper.StripCutscenes());
    this.matchdayData.ShouldStripHighDefFaces = (MatchdayData.GetQualitySetting) (() => MatchFeatureStripper.StripHighDefFaces());
    this.matchdayData.ShouldStripIRLKits = (MatchdayData.GetQualitySetting) (() => MatchFeatureStripper.StripIRLKits());
    this.matchdayData.ShouldUseSlowQuickMode = (MatchdayData.GetQualitySetting) (() => MatchFeatureStripper.ShouldUseSlowQuickMatch());
    PlayerModelStaticData.ShouldStripHDFaces = (PlayerModelStaticData.QualitySetting) (() => MatchFeatureStripper.StripHighDefFaces());
    StadiumPieceModel.UseHighResCrowds = (StadiumPieceModel.QualityOption) (() => MatchFeatureStripper.UseHighResCrowds());
    this.matchdayData.GetTeamKitLogoHandler.Register((DelegateHandlerIn<DelegateStructs.PlayerMaterialAssignment>.Delegate) (materialAssignment =>
    {
      Fixture gMatchdayNextfix = Game.instance.g_matchday_nextfix;
      bool isKeeper = !materialAssignment.ApplyKitTexture;
      LicencedKitData.KitData kitData;
      CharacterData.Type type;
      short num1;
      short id;
      if (materialAssignment.Team == TeamID.HOME)
      {
        kitData = this.fixtureKitHelper.homeKitData;
        type = isKeeper ? CharacterData.Type.HOME_GOALKEEPER : CharacterData.Type.HOME_PLAYER;
        num1 = gMatchdayNextfix.TeamID(0);
        id = Game.clubData(num1).WikiId;
        if (!isKeeper && this.fixtureKitHelper.homePremiumKitId != (short) 0)
        {
          num1 = this.fixtureKitHelper.homePremiumKitId;
          id = num1;
        }
      }
      else
      {
        kitData = this.fixtureKitHelper.awayKitData;
        num1 = gMatchdayNextfix.TeamID(1);
        id = Game.clubData(num1).WikiId;
        type = isKeeper ? CharacterData.Type.AWAY_GOALKEEPER : CharacterData.Type.AWAY_PLAYER;
        if (!isKeeper && this.fixtureKitHelper.awayPremiumKitId != (short) 0)
        {
          num1 = this.fixtureKitHelper.awayPremiumKitId;
          id = num1;
        }
      }
      int num2 = kitData != null ? 1 : 0;
      bool flag = num2 == 0 | isKeeper || num1 < (short) 0 && num1 != (short) -1;
      if (num2 == 0 | isKeeper)
      {
        Color[] colourUsingPlayerType = this.fixtureKitHelper.GetColourUsingPlayerType(type, num1);
        materialAssignment.Material.SetColor(PlayerModelStaticData.ShirtColPrimary, colourUsingPlayerType[0]);
        materialAssignment.Material.SetColor(PlayerModelStaticData.ShirtColSecondary, colourUsingPlayerType[1]);
        materialAssignment.Material.SetColor(PlayerModelStaticData.ShortsColPrimary, colourUsingPlayerType[2]);
        materialAssignment.Material.SetColor(PlayerModelStaticData.SocksColPrimary, colourUsingPlayerType[3]);
        materialAssignment.Material.SetColor(PlayerModelStaticData.TrimColPrimary, colourUsingPlayerType[4]);
        materialAssignment.Material.SetColor(PlayerModelStaticData.TrimColSecondary, colourUsingPlayerType[5]);
        materialAssignment.Material.SetTexture(PlayerModelStaticData.BrandTexId, (Texture) SeController.instance.defaultLogo);
        if (gMatchdayNextfix.IsClubMode)
          materialAssignment.Material.SetTexture(PlayerModelStaticData.SponsorTexId, (Texture) this.GetSponsor(materialAssignment.Team, gMatchdayNextfix));
        Texture2D kitPatternTexture = this.fixtureKitHelper.GetKitPatternTexture(type, num1);
        materialAssignment.Material.SetTexture(PlayerModelStaticData.ShirtPatternId, (Texture) kitPatternTexture);
      }
      else
      {
        Texture texture1 = kitData.KitMaterial.GetTexture(PlayerModelStaticData.OverlayId);
        KitImporterKit kitMatForMatch = KitImporterBackEnd.GetKitMatForMatch(id, materialAssignment.Team == TeamID.HOME, isKeeper);
        Texture texture2 = kitData.KitMaterial.GetTexture(PlayerModelStaticData.NormalId);
        if (kitMatForMatch == null || kitMatForMatch.KitTexturePath == null)
          return;
        if ((UnityEngine.Object) texture1 == (UnityEngine.Object) null)
          texture1 = (Texture) (UnityEngine.Resources.Load(kitMatForMatch.KitTexturePath) as Texture2D);
        if ((UnityEngine.Object) texture1 == (UnityEngine.Object) null)
          return;
        materialAssignment.Material.SetTexture(PlayerModelStaticData.KitTexId, texture1);
        if ((UnityEngine.Object) texture2 != (UnityEngine.Object) null)
          materialAssignment.Material.SetTexture(PlayerModelStaticData.NormalId, texture2);
        KitImporterBackEnd.CopyKitValuesToMaterial(kitMatForMatch, materialAssignment.Material);
        float result = 0.0f;
        if (!float.TryParse(kitMatForMatch.ClubID, out result))
          result = 0.0f;
        if ((double) result < 0.0 && gMatchdayNextfix.IsClubMode)
          materialAssignment.Material.SetTexture(PlayerModelStaticData.SponsorTexId, (Texture) this.GetSponsor(materialAssignment.Team, gMatchdayNextfix));
      }
      if (!flag)
        return;
      materialAssignment.Material.SetFloat(PlayerModelStaticData.UseBadgeFlagId, 1f);
      materialAssignment.Material.SetTexture(PlayerModelStaticData.BadgeTexId, (Texture) this.cosmeticContainer.GetBadgeTexture(materialAssignment.Team));
    }));
    this.matchdayData.GetRefKitHandler.Register((DelegateHandlerIn<DelegateStructs.RefMaterialAssignment>.Delegate) (materialAssignment =>
    {
      int refereeKit = Assets.Character.KitData.GetRefereeKit(this.fixtureKitHelper.homeColour1, this.fixtureKitHelper.awayColour1);
      materialAssignment.Material.SetTexture(PlayerModelStaticData.KitTexId, (Texture) Assets.Character.KitData.GetRefereeKitFromResources(refereeKit));
    }));
    this.matchdayData.OnPlayerSentOff.Register((DelegateHandlerIn<int>.Delegate) (value => TacticsController.GetInstance().SetPlayerToSentOff(value)));
    this.matchdayData.OnPlayerYellowCard.Register((DelegateHandlerIn<int>.Delegate) (value => TacticsController.GetInstance().SetPlayerYellowCards(value)));
    this.matchdayData.OnPlayerSubbedOn.Register((DelegateHandlerIn<int>.Delegate) (value => TacticsController.GetInstance().SetSubbedOn(value)));
    this.matchdayData.OnPlayerSubbedOff.Register((DelegateHandlerIn<int>.Delegate) (value => TacticsController.GetInstance().SetSubbedOff(value)));
    this.matchdayData.GetFormationToCounter.Register(new DelegateHandlerInOut<byte, byte>.Delegate(this.GetCounterFormation));
    this.matchdayData.SelectBestPlayersForNewFormation = new MatchdayData.SelectPlayerForFormation(this.GetPlayersToCounter);
    this.matchdayData.OnPlayerInjured = new Action<int, TeamID, float>(TacticsController.GetInstance().SetPlayerInjured);
    this.matchdayData.OnShowNameChange = new Action<bool, bool, bool>(this.OnNameModeSwitch);
    MatchdayTactics.GetWidthStyleText = (MatchdayTactics.GetTextFromByteValue) (val => Tactics.widthStyle[val]);
    MatchdayTactics.GetTempoStyleText = (MatchdayTactics.GetTextFromByteValue) (val => Tactics.tempoStyle[val]);
    MatchdayTactics.GetTacklingStyleText = (MatchdayTactics.GetTextFromByteValue) (val => Tactics.tacklingStyles[val]);
    MatchdayTactics.GetBacklineStyleText = (MatchdayTactics.GetTextFromByteValue) (val => Tactics.backLineStyle[val]);
    MatchdayTactics.GetMentalityStyleText = (MatchdayTactics.GetTextFromByteValue) (val => Tactics.mentalityStyle[val]);
    MatchdayTactics.GetPressingStyleText = (MatchdayTactics.GetTextFromIntValue) (val => Tactics.pressingStyle[(byte) val]);
    MatchdayTactics.GetCreativeStyleText = (MatchdayTactics.GetTextFromIntValue) (val => Tactics.creativeStyle[(byte) val]);
    MatchdayTactics.GetPassingStyleText = (MatchdayTactics.GetTextFromIntValue) (val => Tactics.passingStyles[(byte) val]);
    MatchdayTactics.GetAttackingStyleText = (MatchdayTactics.GetTextFromIntValue) (val => Tactics.attackingStyle[(byte) val]);
    MatchdayTactics.GetForwardsInstructionText = (MatchdayTactics.GetTextFromIntValue) (val => Tactics.forwardsInstruction[(byte) val]);
    MatchdayTactics.GetWingersInstructionText = (MatchdayTactics.GetTextFromIntValue) (val => Tactics.wingersInstruction[(byte) val]);
    MatchdayTactics.GetMidfieldersInstructionText = (MatchdayTactics.GetTextFromIntValue) (val => Tactics.midfieldersInstruction[(byte) val]);
    SeController.StaticCleanup = new System.Action(StadiumGenerator.OnCleanup);
    MatchFeatureStripper.StartedMatchInLow = DontDestroySingleton<SceneController>.Instance.CurrentQualityLevel == SceneController.QualityLevel.LOW;
    VisualEngineManager.DoWeCareAboutFacingBall = new VisualEngineManager.BoolFromFloat(this.DoWeCareAboutFacingBall);
    this.AssignStadiumDelegates();
  }

  private int GetPlayerGoalDirFromEntityID(EntityId id)
  {
    foreach (KeyValuePair<TeamID, cTeam> team in SeController.instance.match.teams)
    {
      foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) team.Value.players)
      {
        if ((int) player.Value.Pointer.Id.GetIDVal() == (int) id.GetIDVal())
          return team.Value.goalDirection;
      }
    }
    return 0;
  }

  private void OnNameModeSwitch(bool hide, bool show, bool showAll)
  {
    PlayerDetailsCircleController.UpdateShowNames(hide, show, showAll);
  }

  private bool DoWeCareAboutFacingBall(float time)
  {
    cState stateInHistory = this.seController.match.FindStateInHistory(time);
    return stateInHistory == null || stateInHistory.engineState != 211 && stateInHistory.engineState != 212 && stateInHistory.engineState != 52 && stateInHistory.engineState != 210 && stateInHistory.engineState != 100;
  }

  public new void CreateStadiumObjects()
  {
    this.LoadPitchData();
    GameObject gameObject = GameObject.Find("StadiumContainer");
    gameObject.AddComponent<StadiumGenerator>();
    gameObject.AddComponent<StadiumCrowd>();
  }

  private void AssignStadiumDelegates()
  {
    MatchStadiumDelegates.SetCrowdCapacity = new Action<int, int>(this.SetCrowdCapacity);
    MatchStadiumDelegates.LoadCrowdMaterials = new System.Action(this.LoadCrowdMaterials);
    MatchStadiumDelegates.GenerateStadium = new Action<int, int, bool>(this.GenerateStadium);
    MatchStadiumDelegates.GenerateStadiumInMatch = new Action<MatchdayStadiumPiece[], int, Color, Color, Color, Color, bool, bool>(this.GenerateStadiumInMatch);
    MatchStadiumDelegates.SetSubBenchAppearance = new Action<Color, bool>(this.SetSubBenchappearance);
    MatchStadiumDelegates.SetCrowdSpeed = new Action<float>(this.SetCrowdSpeed);
    MatchStadiumDelegates.GetTeamAction = new MatchStadiumDelegates.IntFromTeam(this.GetTeamActionFromID);
    MatchStadiumDelegates.DisableAllStadiumSections = new System.Action(this.DisableAllStadiumSections);
    MatchStadiumDelegates.SetCrowdCheering = new Action<TeamID>(this.SetTeamCheering);
    MatchStadiumDelegates.SetCrowdDisappointed = new Action<TeamID>(this.SetTeamDisapointed);
    MatchStadiumDelegates.SetCrowdSitting = new Action<TeamID>(this.SetTeamSitting);
    MatchStadiumDelegates.SetCrowdStanding = new Action<TeamID>(this.SetTeamStanding);
    MatchStadiumDelegates.ShowCameraStandRoof = new Action<bool, bool>(this.ShowCameraStandRoof);
  }

  private void SetTeamSitting(TeamID team)
  {
    if (team == TeamID.HOME)
      StadiumGenerator.Instance.Crowd.SetCrowdState(StadiumCrowd.Team.HOME, StadiumCrowd.Action.SITTING);
    else
      StadiumGenerator.Instance.Crowd.SetCrowdState(StadiumCrowd.Team.AWAY, StadiumCrowd.Action.SITTING);
  }

  private void SetTeamStanding(TeamID team)
  {
    if (team == TeamID.HOME)
      StadiumGenerator.Instance.Crowd.SetCrowdState(StadiumCrowd.Team.HOME, StadiumCrowd.Action.STANDING);
    else
      StadiumGenerator.Instance.Crowd.SetCrowdState(StadiumCrowd.Team.AWAY, StadiumCrowd.Action.STANDING);
  }

  private void SetTeamDisapointed(TeamID team)
  {
    if (team == TeamID.HOME)
      StadiumGenerator.Instance.Crowd.SetCrowdState(StadiumCrowd.Team.HOME, StadiumCrowd.Action.DISAPPOINTED);
    else
      StadiumGenerator.Instance.Crowd.SetCrowdState(StadiumCrowd.Team.AWAY, StadiumCrowd.Action.DISAPPOINTED);
  }

  private void SetTeamCheering(TeamID team)
  {
    if (team == TeamID.HOME)
      StadiumGenerator.Instance.Crowd.SetCrowdState(StadiumCrowd.Team.HOME, StadiumCrowd.Action.CHEERING);
    else
      StadiumGenerator.Instance.Crowd.SetCrowdState(StadiumCrowd.Team.AWAY, StadiumCrowd.Action.CHEERING);
  }

  private void DisableAllStadiumSections() => StadiumGenerator.Instance.DisableAllStadiumSections();

  private int GetTeamActionFromID(TeamID team)
  {
    return team == TeamID.HOME ? (int) StadiumGenerator.Instance.Crowd.HomeCurrentAction : (int) StadiumGenerator.Instance.Crowd.AwayCurrentAction;
  }

  private void SetCrowdSpeed(float val) => StadiumGenerator.Instance.Crowd.SetCrowdSpeed(val);

  private void ShowCameraStandRoof(bool val, bool val2)
  {
    StadiumGenerator.Instance.ShowCameraStandRoof(val, val2);
  }

  private void LoadCrowdMaterials() => StadiumGenerator.Instance.Crowd.LoadMaterials();

  private void SetCrowdCapacity(int capacity, int attendance)
  {
    StadiumGenerator.Instance.Crowd.SetCrowdCapacity(capacity, capacity);
  }

  private void GenerateStadium(int homeID, int awayID, bool showCrowd)
  {
    StadiumGenerator.Instance.GenerateStadium((short) homeID, (short) awayID, showCrowd);
  }

  private void SetSubBenchappearance(Color col, bool hasSubs)
  {
    StadiumGenerator.Instance.SetSubBenchAppearance(col, hasSubs);
  }

  private void GenerateStadiumInMatch(
    MatchdayStadiumPiece[] matchdayStadiumPieces,
    int pitchPattern,
    Color c1,
    Color c2,
    Color c3,
    Color c4,
    bool b1,
    bool b2)
  {
    StadiumPiece[] pieces = new StadiumPiece[matchdayStadiumPieces.Length];
    for (int index = 0; index < matchdayStadiumPieces.Length; ++index)
    {
      int level = matchdayStadiumPieces[index].level;
      pieces[index] = new StadiumPiece((StadiumGenerator.StadiumPos) matchdayStadiumPieces[index].location, level);
      pieces[index].leftCap = matchdayStadiumPieces[index].leftCap;
      pieces[index].rightCap = matchdayStadiumPieces[index].rightCap;
      pieces[index].isCorner = matchdayStadiumPieces[index].isCorner;
      pieces[index].underConstruction = matchdayStadiumPieces[index].underConstruction;
      pieces[index].roofType = matchdayStadiumPieces[index].roofType;
    }
    StadiumGenerator.Instance.GenerateStadium(pieces, pitchPattern, c1, c2, c3, c4, b1, b2);
  }

  private int GetContinentalGroupStage() => 3;

  private int[] GetPlayersToCounter(object teamObj, int formation)
  {
    cTeam team = (cTeam) teamObj;
    List<int> intList1 = new List<int>(team.playerCache.Count);
    foreach (KeyValuePair<int, cPlayer> keyValuePair in (SerializableDictionary<int, cPlayer>) team.playerCache)
      intList1.Add(keyValuePair.Value.attributes.id);
    List<KeyValuePair<int, byte>> source1 = new List<KeyValuePair<int, byte>>(intList1.Count);
    foreach (int num in intList1)
    {
      PlayerData playerData = Game.playerData(num);
      if (!playerData.IsRetired)
        source1.Add(new KeyValuePair<int, byte>(num, playerData.CacheRating));
    }
    source1.Sort((Comparison<KeyValuePair<int, byte>>) ((i, j) => i.Value.CompareTo(j.Value)));
    List<int> list = source1.Select<KeyValuePair<int, byte>, int>((Func<KeyValuePair<int, byte>, int>) (i => i.Key)).ToList<int>();
    byte[] array = source1.Select<KeyValuePair<int, byte>, byte>((Func<KeyValuePair<int, byte>, byte>) (i => i.Value)).ToArray<byte>();
    int count = list.Count;
    int[,] gBlackGridpos = FormationData.g_black_gridpos;
    int length1 = 18;
    int[] numArray1 = new int[length1];
    int[] source2 = new int[length1];
    int[] numArray2 = new int[length1];
    int[] numArray3 = new int[length1];
    Dictionary<int, bool> dictionary1 = new Dictionary<int, bool>();
    Dictionary<int, bool> dictionary2 = new Dictionary<int, bool>();
    FormationHelper formationHelper = FormationHelperFactory.GetFormationHelper((byte) formation);
    numArray1[0] = 1;
    source2[0] = 0;
    numArray2[0] = 0;
    int index1;
    for (index1 = 1; index1 < 11; ++index1)
    {
      numArray1[index1] = formationHelper.LineupPositions[index1];
      source2[index1] = 0;
      numArray2[index1] = 0;
    }
    numArray1[index1] = 1;
    source2[index1] = 0;
    numArray2[index1] = 0;
    for (int index2 = index1 + 1; index2 < length1; ++index2)
    {
      if (index2 % 3 == 0)
        numArray1[index2] = 14;
      if (index2 % 3 == 1)
        numArray1[index2] = 8176;
      if (index2 % 3 == 2)
        numArray1[index2] = 57344 /*0xE000*/;
      source2[index2] = 0;
      numArray2[index2] = 0;
    }
    int num1 = 0;
    for (int index3 = count - 1; num1 < length1 && index3 != 0; --index3)
    {
      int index4 = 0;
      PlayerData playerData = Game.playerData(list[index3]);
      int num2 = playerData.FavouredPosition();
      int position = playerData.Position;
      for (int index5 = 0; index5 < length1; ++index5)
      {
        if ((position & numArray1[index5]) != 0 && source2[index5] == 0)
        {
          if (num2 > 0)
          {
            if ((num2 & numArray1[index5]) != 0 && index5 < 11)
            {
              source2[index5] = list[index3];
              numArray2[index5] = (int) array[index3];
              ++num1;
              break;
            }
            if (index4 == 0)
              index4 = index5;
          }
          else
          {
            source2[index5] = list[index3];
            numArray2[index5] = (int) array[index3];
            ++num1;
            break;
          }
        }
        if (index5 == length1 - 1 && index4 != 0)
        {
          source2[index4] = list[index3];
          numArray2[index4] = (int) array[index3];
          ++num1;
        }
      }
    }
    int length2 = source2.Length;
    while (length2-- > 0)
    {
      if (source2[length2] == 0)
      {
        int index6 = count;
        while (index6-- > 0)
        {
          if (!dictionary1.ContainsKey(list[index6]) && ((IEnumerable<int>) source2).Contains<int>(list[index6]))
          {
            source2[length2] = list[index6];
            numArray2[length2] = (int) array[index6];
          }
        }
      }
    }
    for (int index7 = 1; index7 < 11; ++index7)
    {
      if (!this.IsPlayerSentOff(team, source2[index7]) && source2[index7] == 0)
      {
        int num3 = (numArray1[index7] & 14) == 0 ? ((numArray1[index7] & 8176) == 0 ? 57344 /*0xE000*/ : 8176) : 14;
        for (int index8 = 0; index8 < count; ++index8)
        {
          if (!dictionary1.ContainsKey(list[index8]) && (Game.playerData(list[index8]).Position & num3) > 0 && !dictionary1.ContainsKey(list[index8]))
          {
            bool flag = false;
            for (int index9 = 0; index9 < source2.Length; ++index9)
            {
              if (source2[index9] == list[index8])
              {
                if (index9 >= 11)
                {
                  source2[index9] = 0;
                  numArray2[index9] = 0;
                  break;
                }
                flag = true;
                break;
              }
            }
            if (!flag)
            {
              source2[index7] = list[index8];
              numArray2[index7] = (int) array[index8];
              break;
            }
          }
        }
        if (source2[index7] == 0)
        {
          for (int index10 = 0; index10 < count; ++index10)
          {
            if (!dictionary1.ContainsKey(list[index10]))
            {
              bool flag = false;
              for (int index11 = 0; index11 < source2.Length; ++index11)
              {
                if (source2[index11] == list[index10])
                {
                  if (index11 >= 11)
                  {
                    source2[index11] = 0;
                    numArray2[index11] = 0;
                    break;
                  }
                  flag = true;
                  break;
                }
              }
              if (!flag)
              {
                source2[index7] = list[index10];
                numArray2[index7] = (int) array[index10];
                break;
              }
            }
          }
        }
      }
    }
    for (int index12 = 11; index12 < length1; ++index12)
    {
      if (source2[index12] == 0)
      {
        for (int index13 = 0; index13 < count; ++index13)
        {
          if (!dictionary1.ContainsKey(list[index13]))
          {
            bool flag = false;
            for (int index14 = 0; index14 < source2.Length; ++index14)
            {
              if (source2[index14] == list[index13])
              {
                flag = true;
                break;
              }
            }
            if (!flag)
            {
              source2[index12] = list[index13];
              numArray2[index12] = (int) array[index13];
              break;
            }
          }
        }
      }
    }
    for (int index15 = 1; index15 < 11; ++index15)
    {
      if ((Game.playerData(source2[index15]).Position & 1) != 0)
      {
        for (int index16 = 0; index16 < count; ++index16)
        {
          if (!dictionary1.ContainsKey(list[index16]) && (Game.playerData(list[index16]).Position & 1) == 0)
          {
            bool flag = false;
            for (int index17 = 0; index17 < source2.Length; ++index17)
            {
              if (source2[index17] == list[index16])
              {
                flag = true;
                break;
              }
            }
            if (!flag)
            {
              source2[index15] = list[index16];
              numArray2[index15] = (int) array[index16];
              break;
            }
          }
        }
      }
    }
    if ((Game.playerData(source2[0]).Position & 1) == 0)
    {
      for (int index18 = 0; index18 < count; ++index18)
      {
        if (!dictionary1.ContainsKey(list[index18]) && (Game.playerData(list[index18]).Position & 1) != 0)
        {
          int index19 = -1;
          for (int index20 = 0; index20 < source2.Length; ++index20)
          {
            if (source2[index20] == list[index18])
            {
              index19 = index20;
              break;
            }
          }
          if (index19 == -1)
          {
            source2[0] = list[index18];
            numArray2[0] = (int) array[index18];
            break;
          }
          int num4 = source2[0];
          int num5 = numArray2[0];
          source2[0] = source2[index19];
          numArray2[0] = numArray2[index19];
          source2[index19] = num4;
          numArray2[index19] = num5;
          break;
        }
      }
    }
    for (int index21 = 1; index21 < count; ++index21)
    {
      if (this.IsPlayerSentOff(team, list[index21]))
      {
        for (int index22 = 10; index22 > 1; --index22)
        {
          if (!this.IsPlayerSentOff(team, source2[index22]) && numArray1[index22] == 57344 /*0xE000*/)
          {
            source2[index22] = list[index21];
            break;
          }
        }
      }
    }
    List<int> intList2 = new List<int>();
    Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
    Dictionary<int, List<int>> dictionary4 = new Dictionary<int, List<int>>();
    for (int index23 = 0; index23 < source2.Length; ++index23)
    {
      if (!dictionary3.ContainsKey(source2[index23]))
      {
        dictionary3.Add(source2[index23], 1);
        dictionary4.Add(source2[index23], new List<int>());
      }
      else
      {
        dictionary3[source2[index23]]++;
        dictionary4[source2[index23]].Add(index23);
      }
    }
    foreach (KeyValuePair<int, int> keyValuePair in dictionary3)
    {
      if (keyValuePair.Value > 1)
      {
        int index24 = 0;
        for (int index25 = 0; index25 < list.Count; ++index25)
        {
          if (!((IEnumerable<int>) source2).Contains<int>(list[index25]) && index24 < dictionary4[keyValuePair.Key].Count)
          {
            source2[dictionary4[keyValuePair.Key][index24]] = list[index25];
            ++index24;
          }
        }
      }
    }
    return source2;
  }

  public bool IsPlayerSentOff(cTeam team, int id)
  {
    foreach (KeyValuePair<int, cPlayer> keyValuePair in (SerializableDictionary<int, cPlayer>) team.playerCache)
    {
      if (keyValuePair.Value.attributes.id == id && keyValuePair.Value.hasBeenSentOff)
        return true;
    }
    return false;
  }

  private byte GetCounterFormation(byte formation)
  {
    return FormationData.GetFormationToCounter(formation);
  }

  public override async void OnControllerInitialised(SoccerEngineEvents.ControllerInitialised e)
  {
    MatchDayLoaderSMSeries dayLoaderSmSeries = this;
    dayLoaderSmSeries.CreateStadiumObjects();
    MatchCameraController.instance.InitCamera();
    TacticsController.IsMatchTactics = true;
    MatchdayData.instance.SetupKitTextureDelegates();
    MatchdayData.instance.IsGameInLowQuality = new MatchdayData.GetBool(dayLoaderSmSeries.IsGameInLowQuality);
    Fixture gMatchdayNextfix = Game.instance.g_matchday_nextfix;
    if (gMatchdayNextfix.IsInternationalMode)
    {
      InternationalTeam internationalTeam1 = Game.GetInternationalTeam((int) gMatchdayNextfix.TeamIDs[0]);
      InternationalTeam internationalTeam2 = Game.GetInternationalTeam((int) gMatchdayNextfix.TeamIDs[1]);
      await Task.WhenAll(dayLoaderSmSeries.cosmeticContainer.SetInternationalBadgeTexture((int) internationalTeam1.AssociationID, TeamID.HOME), dayLoaderSmSeries.cosmeticContainer.SetInternationalBadgeTexture((int) internationalTeam2.AssociationID, TeamID.AWAY));
    }
    else
    {
      Club club1 = Game.clubData(gMatchdayNextfix.TeamIDs[0]);
      Club club2 = Game.clubData(gMatchdayNextfix.TeamIDs[1]);
      List<Task> taskList = new List<Task>();
      if (CreateClub.IsClubCreatedClub(club1.ID))
        dayLoaderSmSeries.cosmeticContainer.SetCreateAClubBadgeTexture(TeamID.HOME);
      else
        taskList.Add(dayLoaderSmSeries.cosmeticContainer.SetClubBadgeTexture(club1.ID, TeamID.HOME));
      if (CreateClub.IsClubCreatedClub(club2.ID))
        dayLoaderSmSeries.cosmeticContainer.SetCreateAClubBadgeTexture(TeamID.AWAY);
      else
        taskList.Add(dayLoaderSmSeries.cosmeticContainer.SetClubBadgeTexture(club2.ID, TeamID.AWAY));
      await Task.WhenAll((IEnumerable<Task>) taskList);
    }
    dayLoaderSmSeries.fixtureKitHelper = new FixtureKitHelper(Game.instance.g_matchday_nextfix);
    MatchdayData.matchFixture.homeTeam.kit.SetHomeKits(dayLoaderSmSeries.fixtureKitHelper.homeColour1.ToHex(), dayLoaderSmSeries.fixtureKitHelper.homeColour2.ToHex());
    MatchdayData.matchFixture.awayTeam.kit.SetHomeKits(dayLoaderSmSeries.fixtureKitHelper.awayColour1.ToHex(), dayLoaderSmSeries.fixtureKitHelper.awayColour2.ToHex());
    SeController.CoreDelegates = new SM25Delegates();
    dayLoaderSmSeries.InitCoreDelegates();
    dayLoaderSmSeries.SetPlayerIDs();
    AudioManager.Initialise();
    // ISSUE: reference to a compiler-generated method
    dayLoaderSmSeries.\u003C\u003En__0(e);
    if (SeController.highlightMode == 5)
      MatchdayData.instance.events.Emit((MatchdayEventBase) new ChangeView(MatchView.Overview, true));
    dayLoaderSmSeries.seController.s_OnFinish += (System.Action) (() => EndScreenFixer.Instance.Init());
    BallTimeline.ShouldWeHoldBall = new BallTimeline.BoolFromFloat(dayLoaderSmSeries.ShouldLetPlayerHoldBall);
  }

  private bool IsGameInLowQuality()
  {
    return DontDestroySingleton<SceneController>.Instance.CurrentQualityLevel == SceneController.QualityLevel.LOW;
  }

  private int GetTacticsPlayerCount() => TacticsController.GetInstance().TacticsPlayers.Count;

  private void InitCoreDelegates()
  {
    SeController.CoreDelegates.ForceTacticsTabOpen += (System.Action) (() => OverviewTabSelection.Instance.ForceTacticsTabOpen());
    SeController.CoreDelegates.ForceTacticsTabOpen += new System.Action(this.CheckForHalfTime);
    SeController.CoreDelegates.TacticsCacheModifiedTactics += (System.Action) (() => TacticsController.Instance.CacheModifiedTactics());
    SeController.CoreDelegates.CheckForTacticsChanges += (Func<bool>) (() => TacticsController.Instance.CheckForChanges());
    SeController.CoreDelegates.GetModifiedTactics += (Func<cTactics>) (() => TacticsController.Instance.GetModifiedTactics());
    SeController.CoreDelegates.OverviewEnablePlayButton += (System.Action) (() => OverviewTabSelection.Instance.EnablePlayButton());
    SeController.CoreDelegates.TacticsSetFormationAltered += (Action<bool>) (value => TacticsController.Instance.hasFormationBeenAltered = value);
    SeController.CoreDelegates.TacticsSetLineupChanged += (Action<bool>) (value => TacticsController.Instance.hasLineupBeenChanged = value);
    SeController.CoreDelegates.TacticsSetInstructionsChanged += (Action<bool>) (value => TacticsController.Instance.haveInstructionsBeenChanged = value);
    SeController.CoreDelegates.GetTacticsPlayerCount += new Func<int>(this.GetTacticsPlayerCount);
    SeController.CoreDelegates.TacticsShouldSubBeOn += (Action<int>) (value => TacticsController.GetInstance().TacticsPlayers[value].ShouldSubOnBeOn());
    SeController.CoreDelegates.TacticsCheckPlayerSubbed += (Action<int>) (value => TacticsController.GetInstance().TacticsPlayers[value].CheckIfSubbed());
    SeController.CoreDelegates.TacticsSetTacticsActive += (Action<bool>) (value => OverviewTabSelection.Instance.showTactics.gameObject.SetActive(value));
    SeController.CoreDelegates.OverviewEnablePlayButton += (System.Action) (() => OverviewTabSelection.Instance.EnablePlayButton());
    SeController.CoreDelegates.OverviewShow += (System.Action) (() => OverviewTabSelection.Instance.Show());
    SeController.CoreDelegates.OverviewForceOverviewTab += (System.Action) (() => OverviewTabSelection.Instance.ForceOverviewTab());
    SeController.CoreDelegates.TacticsClearTacticsCache += (System.Action) (() => TacticsController.Instance.ClearTacticsCache());
  }

  private void ResetCoreDelegates()
  {
    SeController.CoreDelegates.ForceTacticsTabOpen = (System.Action) null;
    SeController.CoreDelegates.ForceTacticsTabOpen = (System.Action) null;
    SeController.CoreDelegates.TacticsCacheModifiedTactics = (System.Action) null;
    SeController.CoreDelegates.CheckForTacticsChanges = (Func<bool>) null;
    SeController.CoreDelegates.GetModifiedTactics = (Func<cTactics>) null;
    SeController.CoreDelegates.OverviewEnablePlayButton = (System.Action) null;
    SeController.CoreDelegates.TacticsSetFormationAltered = (Action<bool>) null;
    SeController.CoreDelegates.TacticsSetLineupChanged = (Action<bool>) null;
    SeController.CoreDelegates.TacticsSetInstructionsChanged = (Action<bool>) null;
    SeController.CoreDelegates.GetTacticsPlayerCount = (Func<int>) null;
    SeController.CoreDelegates.TacticsShouldSubBeOn = (Action<int>) null;
    SeController.CoreDelegates.TacticsCheckPlayerSubbed = (Action<int>) null;
    SeController.CoreDelegates.TacticsSetTacticsActive = (Action<bool>) null;
    SeController.CoreDelegates.OverviewEnablePlayButton = (System.Action) null;
    SeController.CoreDelegates.OverviewShow = (System.Action) null;
    SeController.CoreDelegates.OverviewForceOverviewTab = (System.Action) null;
    SeController.CoreDelegates.TacticsClearTacticsCache = (System.Action) null;
  }

  private Texture2D GetSponsor(TeamID team, Fixture fixture)
  {
    int num = (int) team;
    int id = fixture.GetUserTeamIndex() != num ? (int) fixture.TeamID((int) team) % 4 + 1 : Game.instance.managedClub[Game.instance.g_currUser].CurrentSponsor.ID;
    return id != 0 ? UnityEngine.Resources.Load<Texture2D>(SponsorUIData.GetLogoFileName(id)) : SeController.instance.defaultSponsor;
  }

  private void SetPlayerIDs()
  {
    Dictionary<int, int> dictionary = new Dictionary<int, int>();
    this.SetTeamPlayerIds(MatchdayData.matchFixture.CurrentFixture.Data.home.players, dictionary);
    this.SetTeamPlayerIds(MatchdayData.matchFixture.CurrentFixture.Data.away.players, dictionary);
    MatchdayData.instance.SetPlayerDataIDs(dictionary);
  }

  private void SetTeamPlayerIds(ME.Data.PlayerData[] matchdayPlayers, Dictionary<int, int> playerIds)
  {
    for (int index = 1; index < matchdayPlayers.Length; ++index)
    {
      PlayerData playerData = Game.playerData(matchdayPlayers[index].id);
      playerIds.TryAdd(playerData.Id, playerData.WikiId);
    }
  }

  private bool IsCreatedClub() => global::UI.IsClubMode;

  private int GetClubDiff()
  {
    if (!global::UI.IsClubMode)
      return 0;
    int num1 = Game.clubData(MatchdayData.matchFixture.CurrentFixture.Data.home.clubDataID).Top15AverageDisplayRating();
    int num2 = Game.clubData(MatchdayData.matchFixture.CurrentFixture.Data.away.clubDataID).Top15AverageDisplayRating();
    return (int) MatchdayData.matchFixture.CurrentFixture.Data.home.clubDataID != (int) Game.instance.CurrentManagedClubId ? num2 - num1 : num1 - num2;
  }

  public override void OnControllerReadyForUI(ControllerReadyForUI e)
  {
    base.OnControllerReadyForUI(e);
    this.matchOverlayCanvas = e.matchCanvas.GetComponent<Canvas>();
    this.matchdayUI.Load(this.matchOverlayCanvas);
    global::UI.GetInstance().SetupUIMatch();
    this.matchdayData.events.Emit((MatchdayEventBase) new ChangeView(MatchView.Pitch));
    this.matchdayData.uiEvents.Emit((MatchdayEventBase) new UIInitialised());
  }

  public override void OnReplayRequested(ReplayRequested e)
  {
    if (SeController.highlightMode == 5)
      return;
    MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().Play("MatchScoreShow");
  }

  public override void OnReplayStart(ReplayStart e)
  {
    if ((UnityEngine.Object) this.replayUIOverlay != (UnityEngine.Object) null)
      this.replayUIOverlay.SetActive(true);
    MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().SetTrigger("ReplayStart");
  }

  public override void OnReplayEnd(ReplayEnd e)
  {
    if ((UnityEngine.Object) this.replayUIOverlay != (UnityEngine.Object) null)
      this.replayUIOverlay.SetActive(false);
    MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().SetTrigger("ReplayEnd");
  }

  public override void OnLiveUpdateShootout(LiveUpdateShootout e)
  {
    int num1 = e.hasShootout ? 1 : 0;
    int homeScore = e.homeScore;
    int awayScore = e.awayScore;
    int num2 = e.isSecondLeg ? 1 : 0;
    int firstLegHomeScore = e.firstLegHomeScore;
    int firstLegAwayScore = e.firstLegAwayScore;
    int homeShootoutScore = e.homeShootoutScore;
    int awayShootoutScore = e.awayShootoutScore;
    if (num1 == 0)
      return;
    MatchdayUIBase.matchOverlayObject.transform.Find("MatchDayTopPanel/ScorePanel/pen").gameObject.SetActive(true);
  }

  public override void OnTacticsOpen(TacticsOpen e)
  {
    base.OnTacticsOpen(e);
    this.matchdayData.events.Emit((MatchdayEventBase) new ChangeView(MatchView.Tactics, true));
    if (!SeController.instance.halfTimeTacticsShown)
      return;
    TacticsControlParentSM.Instance.SetToForceConfirmDisplay(SeController.instance.match.engineState);
  }

  private void CheckForHalfTime()
  {
    if (!SeController.instance.halfTimeTacticsShown)
      return;
    AnalyticsController.LogEvent("matchHalfTime");
  }

  public override void OnTacticsResult(TacticsResult e)
  {
    base.OnTacticsResult(e);
    if (!e.isValid)
      return;
    this.matchdayData.events.Emit((MatchdayEventBase) new TacticsClose(false, false, false));
    this.matchdayData.uiEvents.Emit((MatchdayEventBase) new TacticsClose(false, false, false));
    bool flag = TacticsController.Instance.HaveTacticsBeenChanged();
    TacticsControlsParent.Instance.SetBlocksRaycast(flag);
    TacticsControlsParent.Instance.SetVisible(flag);
  }

  public override void OnTacticsAllowed(TacticsAllowed e)
  {
    this.matchdayUI.topPanel.transform.Find("MatchControls/Tactics").GetComponent<CanvasGroup>().alpha = e.tacticsAllowed ? 1f : 0.4f;
  }

  public override void OnTacticsReset(ME.MatchdayEvent.OnTacticsReset e)
  {
    base.OnTacticsReset(e);
    bool flag = TacticsController.Instance.HaveTacticsBeenChanged();
    TacticsControlsParent.Instance.SetBlocksRaycast(flag);
    TacticsControlsParent.Instance.SetVisible(flag);
  }

  public bool CanPerformTacticsChanges() => this.tacticsChangeCount > 0;

  public void OnServerPauseDone(ME.MatchdayEvent.OnServerPauseDone e)
  {
  }

  public override void OnTacticsChangeCount(TacticsChangeCount e)
  {
    this.tacticsChangeCount = e.changeCount;
    if (!((UnityEngine.Object) OverviewParent.Instance != (UnityEngine.Object) null))
      return;
    OverviewParent.Instance.ShowChangesRemaining(e.changeCount);
  }

  public override void OnTacticsClose(TacticsClose e)
  {
    MatchdayUIBase.tacticsScreen.SetActive(false);
    if (!e.halfTimeTacticsShown)
      return;
    AnalyticsController.LogEvent("matchSecondHalf");
  }

  public override void TacticsInitialise(ME.MatchdayEvent.TacticsInitialise e)
  {
    base.TacticsInitialise(e);
    TacticsController.GetInstance().InitMatchTactics(e.matchTactics, e.playerStats);
  }

  public override void OnPlayerYellowCard(ME.MatchdayEvent.OnPlayerYellowCard e)
  {
    base.OnPlayerYellowCard(e);
  }

  public override void OnPlayerSentOff(ME.MatchdayEvent.OnPlayerSentOff e)
  {
    base.OnPlayerSentOff(e);
  }

  public override void OnPlayerInjured(ME.MatchdayEvent.OnPlayerInjured e)
  {
    base.OnPlayerInjured(e);
  }

  public override void OnTacticsCancel(ME.MatchdayEvent.OnTacticsCancel e)
  {
    base.OnTacticsCancel(e);
    bool flag = TacticsController.Instance.HaveTacticsBeenChanged();
    TacticsControlsParent.Instance.SetBlocksRaycast(flag);
    TacticsControlsParent.Instance.SetVisible(flag);
  }

  public override void OnMatchStarted(MatchStarted e)
  {
    if (!this.matchdayData.isMultiplayerMatch)
      OverviewTabSelection.Instance.DisablePlayButton();
    if (this.IsFeatureEnabled(MatchdayFeature.Tactics))
      MatchdayUIBase.tacticsScreen.SetActive(false);
    this.SendMatchStartFirebaseEvents();
    TacticsController.Instance.havePositionsBeenChanged = false;
    TacticsController.Instance.haveInstructionsBeenChanged = false;
    TacticsController.Instance.hasFormationBeenAltered = false;
    TacticsController.Instance.hasLineupBeenChanged = false;
    MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().Play("MatchScoreShow");
    AssistantManager.Instance.OnMatchStart();
  }

  private void SendMatchStartFirebaseEvents()
  {
  }

  public override void OnOverviewReenableCheck(OverviewReenableCheck e)
  {
    OverviewParent.Instance.CheckOverviewForReenable();
  }

  public void SetOppTeamData(Team oppTeamData)
  {
    this.oppTeamData = oppTeamData;
    this.matchdayUI.SetOppTeamData(this.oppTeamData);
  }

  public float HalfTimeThreshold => (float) ((double) cTimescale.MATCH_DURATION / 2.0 * 60.0);

  public float FullTimeThreshold => cTimescale.MATCH_DURATION * 60f;

  public override void OnShowSubIcon(ShowSubIcon e)
  {
    this.matchdayUI.topPanel.transform.Find("SubIconHome").gameObject.SetActive(e.showHomeIcon);
    this.matchdayUI.topPanel.transform.Find("SubIconAway").gameObject.SetActive(e.showAwayIcon);
  }

  public override void OnMatchPrePause(MatchPrePause e)
  {
    if (e.highlightModeNone)
      MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().Play("MatchPauseQuick");
    else
      MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().Play("MatchPause");
  }

  public override void OnMatchPause(MatchPause e)
  {
    if (!e.matchPausing || e.matchPaused)
      return;
    if (SeController.highlightMode == 5)
      MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().Play("MatchPauseQuick");
    else
      MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().Play("MatchPause");
  }

  public override void OnToggleSound(ToggleSound e)
  {
    if (e.soundOn)
      this.matchdayUI.topPanel.transform.Find("/MatchControls/SoundOn/Image").GetComponent<Image>().sprite = e.soundOnIcon;
    else
      this.matchdayUI.topPanel.transform.Find("MatchControls/SoundOn/Image").GetComponent<Image>().sprite = e.soundOffIcon;
  }

  public override void OnMatchResume(MatchResume e)
  {
    GameObject topPanel = this.matchdayUI.topPanel;
    topPanel.transform.Find("ScorePanel/Time").gameObject.SetActive(true);
    topPanel.transform.Find("ScorePanel/HalfTimeString").gameObject.SetActive(false);
    topPanel.transform.Find("ScorePanel/ExtraTimeString").gameObject.SetActive(false);
    topPanel.transform.Find("ScorePanel/ExtraHalfTimeString").gameObject.SetActive(false);
  }

  public override void OnMatchPostResume(MatchPostResume e)
  {
    if (e.highlightModeNone)
      MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().Play("MatchUnPauseQuick");
    else
      MatchdayUIBase.matchOverlayObject.GetComponent<Animator>().Play("MatchUnPause");
  }

  public override void OnMatchEditorOpened(MatchEditorOpened e)
  {
    this.matchdayUI.matchOverviewScreen.SetActive(false);
    CanvasGroup component = MatchdayUIBase.matchOverlayObject.GetComponent<CanvasGroup>();
    component.alpha = 0.0f;
    component.interactable = false;
    component.blocksRaycasts = false;
  }

  public override void OnMatchEditorClosed(MatchEditorClosed e)
  {
    this.matchdayUI.matchOverviewScreen.SetActive(true);
    CanvasGroup component = MatchdayUIBase.matchOverlayObject.GetComponent<CanvasGroup>();
    component.alpha = 1f;
    component.interactable = true;
    component.blocksRaycasts = true;
    OverviewParent.Instance.CheckOverviewForReenable();
  }

  public override void OnChangeView(ChangeView e)
  {
    Transform transform = MatchdayUIBase.matchOverlayObject.transform.Find("SideBarMatch/Menu/Panel");
    TabsBlue component = transform.GetComponent<TabsBlue>();
    MatchdayUIBase.tacticsScreen.SetActive(false);
    OverviewTabSelection.Instance.Hide();
    if (SeController.highlightMode == 5 && SeController.quickMatchShowingHighlight)
      OverviewParent.Instance.HideOverview();
    switch (e.matchview)
    {
      case MatchView.Pitch:
        this.seController.statsActive = false;
        if (e.manuallyChanged)
        {
          this.matchdayData.currentView = e.matchview;
          PlayerPrefs.SetInt("MatchView", (int) this.matchdayData.currentView);
          component.TabSelected(transform.Find("2DPitch").gameObject);
        }
        OverviewParent.Instance.CheckOverviewForReenable();
        this.matchdayData.lastView = e.matchview;
        TacticsControlParentSM.Instance.SetToForceConfirmDisplay(SeController.instance.match.currentState.engineState);
        break;
      case MatchView.Overview:
        MatchdayUIBase.overviewScreen.SetActive(true);
        if (e.manuallyChanged)
        {
          this.matchdayData.currentView = e.matchview;
          PlayerPrefs.SetInt("MatchView", (int) this.matchdayData.currentView);
          component.TabSelected(transform.Find("2DPitch").gameObject);
          MatchMinimap.instance.SetPlayerUIVisible(true);
          if (!this.matchdayData.isMultiplayerMatch)
          {
            OverviewTabSelection.Instance.Show();
            OverviewTabSelection.Instance.ForceOverviewTab();
          }
        }
        if (SeController.instance.halfTimeTacticsShown)
          TacticsControlParentSM.Instance.ForceDisplayConfirm = true;
        this.matchdayData.lastView = e.matchview;
        break;
    }
    OverviewParent.Instance.CheckOverviewForReenable();
  }

  public bool ShouldLetPlayerHoldBall(float time)
  {
    cState stateInHistory = SeController.instance.match.FindStateInHistory(time);
    return stateInHistory != null && stateInHistory.engineState != 1 && stateInHistory.engineState != 2 && stateInHistory.nextEngineState != 1;
  }

  public override void OnSkipUIToggle(SkipUIToggle e)
  {
    this.matchdayUI.skipOverlay.SetActive(e.enabled);
  }

  public void LoadMatchdayData(
    FixtureInformation fixtureInfo,
    DateTime fixtureTime,
    int fixtureSeed,
    FixtureInformation.TeamData homeTeam,
    FixtureInformation.TeamData awayTeam)
  {
    this.matchdayData.SetFixture(this.MatchdayFixtureFactory(fixtureInfo, fixtureTime, fixtureSeed));
    MatchdayTeam matchdayTeam = this.matchdayData.SetHomeTeam(homeTeam);
    this.matchdayData.SetAwayTeam(awayTeam);
    this.matchdayData.userUID = CustomerDataController.Instance.GetCurUserID();
    this.matchdayData.SetIsHomeTeam(!homeTeam.isAI);
    this.matchdayData.g_LiveScores = this.ConvertScoreOutput(App.instance.g_LiveScores);
    this.matchdayData.g_LiveTable = this.ConvertTableOutput(App.instance.g_LiveTable);
    this.matchdayData.g_allGames = this.ConvertScoreOutput(App.instance.g_allGames);
    this.matchdayData.g_tacticaction = this.ConvertToMatchTactics(Game.instance.g_tacticaction);
    this.matchdayData.g_tacticinfo = this.ConvertMainGameTactics(Game.instance.g_tacticinfo);
    matchdayTeam.stadium.SetPieces(this.StadiumPiecesFactory(((IEnumerable<StadiumPiece>) Stadium.SetupStadium(homeTeam.clubDataID)).ToList<StadiumPiece>()));
  }

  private ME.Data.TacticInfo ConvertMainGameTactics(TacticInfo data)
  {
    return new ME.Data.TacticInfo()
    {
      plyix = data.plyix,
      fitness = data.fitness,
      numsubsmade = data.numsubsmade,
      subsmade = new ME.Data.SubOffInfo[3],
      numinj = data.numinj,
      injinfo = new ME.Data.PlayerOffInfo[12],
      numreds = data.numreds,
      redinfo = new ME.Data.PlayerOffInfo[12],
      numreds_opp = data.numreds_opp,
      formationid = data.formationid,
      tacklingstyle = data.tacklingstyle,
      mentality = data.mentality,
      passingstyleid = data.passingstyleid,
      attackingstyle = data.attackingstyle,
      tempoid = data.tempoid,
      pressingid = data.pressingid,
      counterattack = data.counterattack,
      menbehindball = data.menbehindball,
      tightmarking = data.tightmarking,
      playoffside = data.playoffside,
      useplaymaker = data.useplaymaker,
      usetargetman = data.usetargetman,
      captain = data.captain,
      penaltytaker = data.penaltytaker,
      deadballtakerleft = data.deadballtakerleft,
      cornertakerleft = data.cornertakerleft,
      playmaker = data.playmaker,
      targetman = data.targetman,
      workRate = data.workRate,
      FormationFluidity = data.FormationFluidity,
      buildUpPlay = data.buildUpPlay,
      sweeperKeeper = data.sweeperKeeper,
      timeWasting = data.timeWasting,
      width = data.width,
      backline = data.backline,
      creativity = data.creativity,
      attforwards = data.attforwards,
      attmidfielders = data.attmidfielders,
      attwingers = data.attwingers,
      plyrinst = data.plyrinst,
      playerRoles = data.playerRoles,
      changedesc = data.changedesc
    };
  }

  private ME.Data.TacticAction ConvertToMatchTactics(TacticAction toConvert)
  {
    return new ME.Data.TacticAction()
    {
      plyix = toConvert.plyix,
      plyrinst = toConvert.plyrinst,
      playerRoles = toConvert.playerRoles,
      formationid = toConvert.formationid,
      captain = toConvert.captain,
      penaltytaker = toConvert.penaltytaker,
      deadballtakerleft = toConvert.deadballtakerleft,
      deadballtakerright = toConvert.deadballtakerright,
      cornertakerleft = toConvert.cornertakerleft,
      cornertakerright = toConvert.cornertakerright,
      passingstyleid = toConvert.passingstyleid,
      mentality = toConvert.mentality,
      tacklingstyle = toConvert.tacklingstyle,
      targetman = toConvert.targetman,
      playmaker = toConvert.playmaker,
      pressingid = toConvert.pressingid,
      tempoid = toConvert.tempoid,
      attackingstyle = toConvert.attackingstyle,
      counterattack = toConvert.counterattack,
      menbehindball = toConvert.menbehindball,
      tightmarking = toConvert.tightmarking,
      playoffside = toConvert.playoffside,
      useplaymaker = toConvert.useplaymaker,
      usetargetman = toConvert.usetargetman,
      WorkRate = toConvert.WorkRate,
      FormationFluidity = toConvert.FormationFluidity,
      BuildupPlay = toConvert.BuildupPlay,
      SweeperKeeper = toConvert.SweeperKeeper,
      TimeWasting = toConvert.TimeWasting,
      width = toConvert.width,
      backline = toConvert.backline,
      creativity = toConvert.creativity,
      attforwards = toConvert.attforwards,
      attmidfielders = toConvert.attmidfielders,
      attwingers = toConvert.attwingers
    };
  }

  private List<ME.Data.LiveTableOutput> ConvertTableOutput(List<LiveTableOutput> data)
  {
    List<ME.Data.LiveTableOutput> liveTableOutputList = new List<ME.Data.LiveTableOutput>();
    for (int index = 0; index < data.Count; ++index)
      liveTableOutputList.Add(new ME.Data.LiveTableOutput()
      {
        clubID = data[index].clubID,
        leagueID = (int) data[index].leagueID,
        clubName = data[index].clubName,
        played = data[index].played,
        currentPosition = data[index].currentPosition,
        currentPoints = data[index].currentPoints,
        currentGoalDifference = data[index].currentGoalDifference,
        startingPoints = data[index].startingPoints,
        StartPosition = data[index].StartPosition,
        StartingGD = data[index].StartingGD,
        redraw = data[index].redraw
      });
    return liveTableOutputList;
  }

  private List<ME.Data.LiveScoresOutput> ConvertScoreOutput(List<LiveScoresOutput> data)
  {
    List<ME.Data.LiveScoresOutput> liveScoresOutputList = new List<ME.Data.LiveScoresOutput>();
    for (int index = 0; index < data.Count; ++index)
      liveScoresOutputList.Add(new ME.Data.LiveScoresOutput()
      {
        homeClubID = data[index].homeClubID,
        awayClubID = data[index].awayClubID,
        competitionID = (int) data[index].competitionID,
        homeClubName = data[index].homeClubName,
        awayClubName = data[index].awayClubName,
        homeScore = data[index].homeScore,
        awayScore = data[index].awayScore,
        eventTime = data[index].eventTime,
        playerID = data[index].playerID,
        playerName = data[index].playerName,
        HomeEvent = data[index].HomeEvent,
        goalEvent = data[index].goalEvent,
        leg1Score = data[index].leg1Score,
        type = data[index].type,
        redCard = data[index].redCard,
        cardTime = data[index].cardTime
      });
    return liveScoresOutputList;
  }

  public MatchdayStadiumPiece[] StadiumPiecesFactory(List<StadiumPiece> pieces)
  {
    MatchdayStadiumPiece[] matchdayStadiumPieceArray = new MatchdayStadiumPiece[pieces.Count];
    for (int index = 0; index < pieces.Count; ++index)
    {
      StadiumPiece piece = pieces[index];
      matchdayStadiumPieceArray[index] = new MatchdayStadiumPiece((MatchdayStadiumPos) piece.pieceLocation, piece.pieceLevel, false);
      matchdayStadiumPieceArray[index].SetConstruction(piece.underConstruction);
    }
    return matchdayStadiumPieceArray;
  }

  private MatchdayFixture MatchdayFixtureFactory(
    FixtureInformation fixtureInfo,
    DateTime fixturetime,
    int fixtureseed)
  {
    MatchdayFixture matchdayFixture = new MatchdayFixture();
    matchdayFixture.SetFixtureInfo(fixtureInfo);
    matchdayFixture.SetRandomSeed(fixtureseed);
    matchdayFixture.SetTime(fixturetime);
    matchdayFixture.SetStadium(fixtureInfo.Data.stadium, fixtureInfo.Data.capacity, fixtureInfo.Data.attendance);
    Fixture gMatchdayNextfix = Game.instance.g_matchday_nextfix;
    matchdayFixture.SetCompetition((int) gMatchdayNextfix.CompetitionID, gMatchdayNextfix.CompetitionName, (int) gMatchdayNextfix.competitiontype, "", Game.instance.GetCompetitionGroupCount(gMatchdayNextfix.CompetitionID), gMatchdayNextfix.finalCompetitionFixture, Game.instance.GetCompetitionStatus(gMatchdayNextfix.CompetitionID));
    FixtureHelper fixtureHelper = FixtureHelperFactory.GetFixtureHelper(gMatchdayNextfix);
    matchdayFixture.SetExtraTime(fixtureHelper.GoesToExtraTimeIfTied());
    matchdayFixture.SetPenalties(fixtureHelper.GoesToPenaltiesIfTied());
    if (fixtureHelper.IsRound2Legs())
    {
      if (fixtureHelper.IsSecondLeg)
      {
        matchdayFixture.SetSecondLeg(fixtureHelper.IsSecondLeg);
        matchdayFixture.SetFirstLegScore(fixtureHelper.GetLegOneHomeScore(), fixtureHelper.GetLegOneAwayScore());
      }
    }
    else
    {
      matchdayFixture.SetSecondLeg(false);
      matchdayFixture.SetFirstLegScore(-1, -1);
    }
    return matchdayFixture;
  }

  public override void OnMatchCompleted(MatchCompleted e)
  {
    base.OnMatchCompleted(e);
    MatchdayFixture matchdayFixture = e.matchdayFixture;
    cMatchStats matchStats = e.matchStats;
    FixtureInformation.FixtureData data = matchdayFixture.CurrentFixture.Data;
    Fixture gMatchdayNextfix = Game.instance.g_matchday_nextfix;
    FixtureInformation.TeamData[] teamDataArray = new FixtureInformation.TeamData[2]
    {
      data.home,
      data.away
    };
    float num1 = 0.0f;
    float[] numArray = new float[2];
    int num2 = 0;
    int num3 = 0;
    int num4 = 0;
    int num5 = 0;
    int num6 = 0;
    int num7 = 0;
    int num8 = 0;
    if (!gMatchdayNextfix.IsPlayed)
    {
      for (int index = 0; index < 2; ++index)
      {
        TeamID key = (TeamID) index;
        num1 += matchStats.teams[key].realPoss;
        numArray[index] = matchStats.teams[key].realPoss;
      }
      if ((double) num1 != 0.0)
      {
        numArray[0] = (float) Math.Round((double) numArray[0] / (double) num1 * 100.0);
        if ((double) numArray[0] == 0.0)
          numArray[0] = 1f;
        numArray[1] = 100f - numArray[0];
      }
      else
        numArray[0] = numArray[1] = 50f;
      for (int index1 = 0; index1 < 2; ++index1)
      {
        TeamID key = (TeamID) index1;
        cPlayerStats[] playerStats = matchStats.teams[key].playerStats;
        for (int index2 = 0; index2 < playerStats.Length; ++index2)
        {
          if (playerStats[index2] != null)
          {
            PlayerData playerData = Game.playerData(teamDataArray[index1].players[index2].id);
            if (gMatchdayNextfix.IsInternationalMode)
            {
              if (playerData.CountryDataId == Game.instance.CurrentManagedAssociationId)
                InternationalController.Instance.ManagedAssociation.SetFitness(playerData, playerStats[index2].fitness);
            }
            else if ((int) playerData.ClubId == (int) Game.instance.CurrentManagedClubId)
              playerData.SetFitness((int) (byte) playerStats[index2].fitness);
          }
        }
      }
      if (gMatchdayNextfix.fixtureClubs == null)
        gMatchdayNextfix.InitPreMatch();
      gMatchdayNextfix.isPlayed = true;
      for (int index3 = 0; index3 < 2; ++index3)
      {
        TeamID key = (TeamID) index3;
        cTeamStats team = matchStats.teams[key];
        if (index3 == 0)
          gMatchdayNextfix.HomeScore(team.score);
        else
          gMatchdayNextfix.AwayScore(team.score);
        for (int index4 = 0; index4 < team.scorerIDs.Count; ++index4)
        {
          int scorerId = team.scorerIDs[index4];
          List<cScorerInfo> cScorerInfoList = team.scorerInfo[scorerId];
          for (int index5 = 0; index5 < cScorerInfoList.Count; ++index5)
          {
            Goal goal = new Goal();
            int _time = Mathf.FloorToInt(cScorerInfoList[index5].time / 60f);
            goal.time = _time;
            if (cScorerInfoList[index5].goalType == 4)
              goal.playerid = teamDataArray[index3 == 0 ? 1 : 0].players[scorerId].id;
            else
              goal.playerid = teamDataArray[index3].players[scorerId].id;
            switch (cScorerInfoList[index5].goalType)
            {
              case 0:
                goal.type = 0;
                break;
              case 1:
                goal.type = 1;
                break;
              case 4:
                goal.type = 4;
                break;
              default:
                goal.type = 0;
                break;
            }
            gMatchdayNextfix.goal.Add(goal);
            ++num2;
            int assister = cScorerInfoList[index5].assister;
            if (assister != 0)
            {
              gMatchdayNextfix.addAssist(teamDataArray[index3].players[assister].id, _time, 0);
              ++num3;
            }
          }
        }
        for (int index6 = 0; index6 < team.ycIDs.Count; ++index6)
        {
          int ycId = team.ycIDs[index6];
          List<float> floatList = team.ycInfo[ycId];
          for (int index7 = 0; index7 < floatList.Count; ++index7)
          {
            gMatchdayNextfix.addYellow(teamDataArray[index3].players[ycId].id, (int) Mathf.Ceil(floatList[index7] / 60f));
            ++num4;
          }
        }
        for (int index8 = 0; index8 < team.rcIDs.Count; ++index8)
        {
          int rcId = team.rcIDs[index8];
          int _time = (int) Mathf.Ceil(team.rcInfo[rcId] / 60f);
          gMatchdayNextfix.addRed(teamDataArray[index3].players[rcId].id, _time);
          ++num5;
        }
        for (int index9 = 0; index9 < team.injIDs.Count; ++index9)
        {
          int injId = team.injIDs[index9];
          List<cInjInfo> cInjInfoList = team.injInfo[injId];
          int _time = 0;
          int _length = -1;
          int _type = 0;
          int num9 = 0;
          for (int index10 = 0; index10 < cInjInfoList.Count; ++index10)
          {
            if (cInjInfoList[index10].injLen > num9)
            {
              _time = (int) Mathf.Ceil(cInjInfoList[index10].time / 60f);
              _length = cInjInfoList[index10].injLen;
              _type = cInjInfoList[index10].injType;
              num9 = _length;
            }
          }
          switch (Facilities.GetFacilityLevel(Facility.ClubZone))
          {
            case 1:
              _length -= _length / 10;
              break;
            case 2:
              _length -= _length / 6;
              break;
            case 3:
              _length -= _length / 4;
              break;
          }
          switch (Facilities.GetFacilityLevel(Facility.ClubZone))
          {
            case 1:
              _length -= _length / 10;
              break;
            case 2:
              _length -= _length / 6;
              break;
            case 3:
              _length -= _length / 4;
              break;
          }
          gMatchdayNextfix.addInjury(teamDataArray[index3].players[injId].id, _time, _length, _type);
          ++num6;
        }
        for (int index11 = 0; index11 < team.sub.Count; ++index11)
        {
          gMatchdayNextfix.addSub(teamDataArray[index3].players[team.sub[index11].playerOff].id, teamDataArray[index3].players[team.sub[index11].playerOn].id, (int) Mathf.Ceil(team.sub[index11].time / 60f));
          ++num7;
        }
        gMatchdayNextfix.UpdateClubStats(index3, (byte) numArray[index3], team.shot, team.shotot, team.corner);
        gMatchdayNextfix.FormationId(index3, teamDataArray[index3].inst.formationid);
        ++num8;
      }
      gMatchdayNextfix.setPenalties((sbyte) matchStats.teams[TeamID.HOME].shootout, (sbyte) matchStats.teams[TeamID.AWAY].shootout);
      for (int index12 = 0; index12 < 18; ++index12)
      {
        gMatchdayNextfix.tm1[index12].Id = data.home.players[index12 + 1].id;
        bool flag1 = false;
        bool flag2 = false;
        RNG rng = new RNG();
        if (index12 < 11)
        {
          gMatchdayNextfix.tm1[index12].timeStarted = (short) 0;
          flag1 = true;
        }
        else
        {
          for (int index13 = 0; index13 < matchStats.teams[TeamID.HOME].sub.Count; ++index13)
          {
            if (matchStats.teams[TeamID.HOME].sub[index13].playerOn == index12 + 1)
            {
              gMatchdayNextfix.tm1[index12].timeStarted = (short) Mathf.Ceil(matchStats.teams[TeamID.HOME].sub[index13].time / 60f);
              flag1 = true;
              break;
            }
          }
        }
        if (flag1)
        {
          for (int index14 = 0; index14 < matchStats.teams[TeamID.HOME].sub.Count; ++index14)
          {
            if (matchStats.teams[TeamID.HOME].sub[index14].playerOff == index12 + 1)
            {
              gMatchdayNextfix.tm1[index12].timeFinished = (short) Mathf.Ceil(matchStats.teams[TeamID.HOME].sub[index14].time / 60f);
              flag2 = true;
              break;
            }
          }
          if (!flag2)
            gMatchdayNextfix.tm1[index12].timeFinished = (short) 90;
          float num10 = 0.0f;
          if (matchStats.teams[TeamID.HOME].playerStats[index12 + 1] != null)
            num10 = matchStats.teams[TeamID.HOME].playerStats[index12 + 1].performance;
          if ((double) num10 < 0.0 || (double) num10 > 10.0)
            num10 = 5f;
          gMatchdayNextfix.tm1[index12].performance = (byte) num10;
        }
        else
        {
          gMatchdayNextfix.tm1[index12].timeStarted = (short) -1;
          gMatchdayNextfix.tm1[index12].timeFinished = (short) -1;
          gMatchdayNextfix.tm1[index12].performance = (byte) 0;
        }
        gMatchdayNextfix.tm2[index12].Id = data.away.players[index12 + 1].id;
        bool flag3 = false;
        bool flag4 = false;
        if (index12 < 11)
        {
          gMatchdayNextfix.tm2[index12].timeStarted = (short) 0;
          flag3 = true;
        }
        else
        {
          for (int index15 = 0; index15 < matchStats.teams[TeamID.AWAY].sub.Count; ++index15)
          {
            if (matchStats.teams[TeamID.AWAY].sub[index15].playerOn == index12 + 1)
            {
              gMatchdayNextfix.tm2[index12].timeStarted = (short) Mathf.Ceil(matchStats.teams[TeamID.AWAY].sub[index15].time / 60f);
              flag3 = true;
              break;
            }
          }
        }
        if (flag3)
        {
          for (int index16 = 0; index16 < matchStats.teams[TeamID.AWAY].sub.Count; ++index16)
          {
            if (matchStats.teams[TeamID.AWAY].sub[index16].playerOff == index12 + 1)
            {
              gMatchdayNextfix.tm2[index12].timeFinished = (short) Mathf.Ceil(matchStats.teams[TeamID.AWAY].sub[index16].time / 60f);
              flag4 = true;
              break;
            }
          }
          if (!flag4)
            gMatchdayNextfix.tm2[index12].timeFinished = (short) 90;
          float num11 = 0.0f;
          if (matchStats.teams[TeamID.AWAY].playerStats[index12 + 1] != null)
            num11 = matchStats.teams[TeamID.AWAY].playerStats[index12 + 1].performance;
          if ((double) num11 < 0.0 || (double) num11 > 10.0)
            num11 = 5f;
          gMatchdayNextfix.tm2[index12].performance = (byte) num11;
        }
        else
        {
          gMatchdayNextfix.tm2[index12].timeStarted = (short) -1;
          gMatchdayNextfix.tm2[index12].timeFinished = (short) -1;
          gMatchdayNextfix.tm2[index12].performance = (byte) 0;
        }
      }
      gMatchdayNextfix.manofmatch = MatchDayLoaderSMSeries.FindSeMoM(gMatchdayNextfix);
      Game.instance.g_fixInfo = matchdayFixture;
      Game.instance.g_matchday_nextfix = gMatchdayNextfix;
    }
    Game.instance.g_matchday_nextfix.isPlayed = true;
    global::UI.ResetDictionaries();
    this.CleanupMatch();
    Application.targetFrameRate = 60;
    DontDestroySingleton<SceneController>.Instance.LoadMainScene();
  }

  private void CleanupMatch()
  {
    SeController.instance.PostMatchCleanup();
    CharacterSkinnedMeshFactory.ClearResourceCache();
    MatchVisualCache.ResetCache();
    ImageController.GetInstance().ClearCachedPlayerImages();
    LicencedKitData.UnloadAllKitMaterials();
    this.ResetCoreDelegates();
    UnityEngine.Resources.UnloadUnusedAssets();
  }

  private static int FindSeMoM(Fixture fixture)
  {
    int num1 = 18;
    int num2 = 0;
    int num3 = 0;
    int num4 = 0;
    int num5 = 0;
    int num6 = 0;
    for (int index1 = 0; index1 < 2; ++index1)
    {
      for (int index2 = 0; index2 < num1; ++index2)
      {
        if (index1 == 0)
        {
          int timeStarted = (int) fixture.tm1[index2].timeStarted;
          int num7 = (int) fixture.tm1[index2].timeFinished - timeStarted;
          int id = fixture.tm1[index2].Id;
          if (id != -1)
          {
            int num8 = fixture.goalsForPlayer(id);
            if ((int) fixture.tm1[index2].performance > num3 && num7 >= 30)
            {
              num2 = id;
              num3 = (int) fixture.tm1[index2].performance;
              num6 = num8;
            }
            else if ((int) fixture.tm1[index2].performance == num3 && num7 >= 30 && num8 > num6)
            {
              num2 = id;
              num3 = (int) fixture.tm1[index2].performance;
              num6 = num8;
            }
          }
        }
        else
        {
          int timeStarted = (int) fixture.tm2[index2].timeStarted;
          int num9 = (int) fixture.tm2[index2].timeFinished - timeStarted;
          int id = fixture.tm2[index2].Id;
          if (id != -1)
          {
            int num10 = fixture.goalsForPlayer(id);
            if ((int) fixture.tm2[index2].performance > num5 && num9 >= 30)
            {
              num4 = id;
              num5 = (int) fixture.tm2[index2].performance;
              num6 = num10;
            }
            else if ((int) fixture.tm2[index2].performance == num5 && num9 >= 30 && num10 > num6)
            {
              num4 = id;
              num5 = (int) fixture.tm2[index2].performance;
              num6 = num10;
            }
          }
        }
      }
    }
    return (int) fixture.homeScore + (int) fixture.homePenalties > (int) fixture.awayScore + (int) fixture.awayPenalties ? (num5 - num3 < 2 ? num2 : num4) : ((int) fixture.homeScore + (int) fixture.homePenalties < (int) fixture.awayScore + (int) fixture.awayPenalties ? (num3 - num5 < 2 ? num4 : num2) : (num3 < num5 ? num4 : num2));
  }

  public override void OnMatchFailed(MatchFailed e)
  {
    if (e.reason == null || !(e.reason != ""))
      return;
    Helpers.ShowToast("Match failed: " + e.reason);
  }

  public override void OnTutorialMatchCompleted(TutorialMatchCompleted e)
  {
  }
}
