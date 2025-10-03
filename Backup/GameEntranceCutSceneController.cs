// Decompiled with JetBrains decompiler
// Type: GameEntranceCutSceneController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using Cinemachine;
using ME;
using ME.Data;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class GameEntranceCutSceneController : CutsceneBase
{
  public GameObject[] HomePlayers;
  public GameObject[] AwayPlayers;
  public GameObject Ball;
  public GameObject RefHand;
  public PlayableDirector PlayableDirector;
  private const string CAMERA_TRACK_1 = "Cinemachine Track 1";
  private const string CAMERA_TRACK_2 = "Cinemachine Track 2";
  private const string CAMERA_TRACK_3 = "Cinemachine Track 3";

  public override void SetupPrefab(CutsceneData data)
  {
    this.Init();
    this.AssignCameras(data.CinemachineBrain);
  }

  public void Init()
  {
    FixtureInformation fixtureInfo = SeController.instance.fixtureInfo;
    List<int> lineupIndices1 = CutSceneUtil.GetLineupIndices(fixtureInfo.Data.home);
    List<int> lineupIndices2 = CutSceneUtil.GetLineupIndices(fixtureInfo.Data.away);
    int index1 = 0;
    int index2 = 0;
    for (int index3 = 0; index3 < this.HomePlayers.Length; ++index3)
      new PlayerModelStaticData.Appearance(lineupIndices1[index2] == 0 ? CharacterData.Type.HOME_GOALKEEPER : CharacterData.Type.HOME_PLAYER, fixtureInfo.Data.home.players[lineupIndices1[index2] + 1]).IsCaptain = index2 == 0;
    for (int index4 = 0; index4 < this.AwayPlayers.Length; ++index4)
    {
      if (index4 == 0)
      {
        GameObject original = Resources.Load<GameObject>("LinesmanFlag");
        PlayerModelStaticData.Appearance appearance = new PlayerModelStaticData.Appearance(CharacterData.Type.LINESMAN)
        {
          Height = 1.85f,
          Weight = 80 /*0x50*/,
          HairStyle = 1,
          HairColour = 2,
          SkinColour = 1,
          FacialHair = 1
        };
        Transform parent = this.AwayPlayers[index4].transform.GetChild(0).GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<BoneReferences>().RightHand.Find("FlagHolder");
        Object.Instantiate<GameObject>(original, parent, false);
      }
      else
      {
        new PlayerModelStaticData.Appearance(lineupIndices2[index1] == 0 ? CharacterData.Type.AWAY_GOALKEEPER : CharacterData.Type.AWAY_PLAYER, fixtureInfo.Data.away.players[lineupIndices2[index1] + 1]).IsCaptain = index1 == 0;
        ++index1;
      }
    }
    CutSceneUtil.MutePlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 1", false);
    CutSceneUtil.MutePlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 2", true);
    CutSceneUtil.MutePlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 3", true);
  }

  public void RefCollectBall() => this.Ball.transform.parent = this.RefHand.transform;

  public void AssignCameras(CinemachineBrain camera)
  {
    CutSceneUtil.AssignPlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 1", (Object) camera);
    CutSceneUtil.AssignPlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 2", (Object) camera);
    CutSceneUtil.AssignPlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 3", (Object) camera);
  }
}
