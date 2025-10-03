// Decompiled with JetBrains decompiler
// Type: PrematchLineupCutsceneSM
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
public class PrematchLineupCutsceneSM : CutsceneBase
{
  public CinemachineVirtualCamera VCamera;
  public GameObject[] HomePlayers;
  public GameObject[] AwayPlayers;
  public PlayableDirector PlayableDirector;
  public Transform BallPrefab;

  public override void SetupPrefab(CutsceneData data)
  {
    this.Init();
    this.AssignCameras(data.CinemachineBrain);
  }

  public void Init()
  {
    FixtureInformation fixtureInfo = SeController.instance.fixtureInfo;
    List<int> lineupIndices1 = CutSceneUtil.GetLineupIndices(fixtureInfo.Data.away);
    List<int> lineupIndices2 = CutSceneUtil.GetLineupIndices(fixtureInfo.Data.home);
    int index1 = 0;
    int index2 = 0;
    for (int index3 = 0; index3 < this.HomePlayers.Length; ++index3)
    {
      new PlayerModelStaticData.Appearance(lineupIndices2[index2] == 0 ? CharacterData.Type.HOME_GOALKEEPER : CharacterData.Type.HOME_PLAYER, fixtureInfo.Data.home.players[lineupIndices2[index2] + 1]).IsCaptain = index2 == 0;
      ++index2;
    }
    for (int index4 = 0; index4 < this.AwayPlayers.Length; ++index4)
    {
      switch (index4)
      {
        case 0:
        case 2:
          GameObject original = Resources.Load<GameObject>("LinesmanFlag");
          PlayerModelStaticData.Appearance appearance1 = new PlayerModelStaticData.Appearance(CharacterData.Type.LINESMAN)
          {
            Height = 1.85f,
            Weight = 80 /*0x50*/,
            HairStyle = 1,
            HairColour = 2,
            SkinColour = 4,
            FacialHair = 1
          };
          Transform parent = this.AwayPlayers[index4].transform.GetChild(0).GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<BoneReferences>().RightHand.Find("FlagHolder");
          Object.Instantiate<GameObject>(original, parent, false);
          break;
        case 1:
          PlayerModelStaticData.Appearance appearance2 = new PlayerModelStaticData.Appearance(CharacterData.Type.REFEREE)
          {
            Height = 1.85f,
            Weight = 80 /*0x50*/,
            HairStyle = 1,
            HairColour = 2,
            SkinColour = index4 == 0 ? 1 : 4,
            FacialHair = 1
          };
          GameObject gameObject = this.AwayPlayers[index4].transform.GetChild(0).GetChild(0).gameObject.transform.GetChild(0).gameObject;
          break;
        default:
          new PlayerModelStaticData.Appearance(lineupIndices1[index1] == 0 ? CharacterData.Type.AWAY_GOALKEEPER : CharacterData.Type.AWAY_PLAYER, fixtureInfo.Data.away.players[lineupIndices1[index1] + 1]).IsCaptain = index1 == 0;
          ++index1;
          break;
      }
    }
    CutSceneUtil.MutePlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 1", true);
    CutSceneUtil.MutePlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 2", false);
    CutSceneUtil.MutePlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 3", true);
    CutSceneUtil.MutePlayableDirectorTracksThatStartsWith(this.PlayableDirector, "Audio Track", PlayerPrefs.GetInt("SFX") != 0);
  }

  public void AssignCameras(CinemachineBrain camera)
  {
    CutSceneUtil.AssignPlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 1", (Object) camera);
    CutSceneUtil.AssignPlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 2", (Object) camera);
    CutSceneUtil.AssignPlayableDirectorTrack(this.PlayableDirector, "Cinemachine Track 3", (Object) camera);
  }
}
