// Decompiled with JetBrains decompiler
// Type: StadiumCrowd
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Crowds;
using ME.Data;
using UnityEngine;

#nullable disable
public class StadiumCrowd : MonoBehaviour
{
  private Material defaultMaterial;
  private Material homeCrowd;
  private Material awayCrowd;
  private Vector4 homeOffsetVector;
  private Vector4 awayOffsetVector;
  private StadiumCrowd.Action homeAction = StadiumCrowd.Action.SITTING;
  private StadiumCrowd.Action awayAction = StadiumCrowd.Action.SITTING;
  private float capacity = 1f;
  private float crowdSpeed = 1f;
  private bool materialsLoaded;

  public StadiumCrowd.Action HomeCurrentAction => this.homeAction;

  public StadiumCrowd.Action AwayCurrentAction => this.awayAction;

  public float Capacity => this.capacity;

  private string GetCrowdTexturePath()
  {
    return !StadiumPieceModel.UseHighResCrowds() ? "LowRes_SM21Crowd" : "SM21Crowd";
  }

  private void OnDestroy() => this.CleanupMaterials();

  public void LoadMaterials()
  {
    if (!StadiumGenerator.ShouldLoadCrowd() || this.materialsLoaded)
      return;
    this.defaultMaterial = Resources.Load<Material>("ParticleCrowd");
    this.homeCrowd = new Material(this.defaultMaterial);
    this.awayCrowd = new Material(this.defaultMaterial);
    this.materialsLoaded = true;
  }

  public void CleanupMaterials()
  {
    this.homeCrowd = (Material) null;
    this.awayCrowd = (Material) null;
    this.defaultMaterial = (Material) null;
  }

  private void Awake() => this.LoadMaterials();

  public void SetTeam(StadiumCrowd.Team team, StadiumPieceModel pieceModel, bool showCrowd)
  {
    if (pieceModel.crowd.Length == 0)
      return;
    if (showCrowd)
    {
      for (int index = 0; index < pieceModel.crowd.Length; ++index)
      {
        pieceModel.crowd[index].sharedMaterial = team == StadiumCrowd.Team.HOME ? this.homeCrowd : this.awayCrowd;
        if (!pieceModel.transform.parent.name.Contains("Corner"))
        {
          pieceModel.crowd[index].gameObject.AddComponent<CrowdSegment>();
          if (team == StadiumCrowd.Team.HOME)
            pieceModel.crowd[index].gameObject.GetComponent<CrowdSegment>().teamForSegment = TeamID.HOME;
          else
            pieceModel.crowd[index].gameObject.GetComponent<CrowdSegment>().teamForSegment = TeamID.AWAY;
        }
      }
    }
    else
    {
      for (int index = 0; index < pieceModel.crowd.Length; ++index)
        pieceModel.crowd[index].gameObject.SetActive(false);
      if (!((Object) pieceModel.stewards != (Object) null))
        return;
      pieceModel.stewards.SetActive(false);
    }
  }

  public void SetCrowdCapacity(int stadiumCapacity, int stadiumAttendance)
  {
    this.capacity = Mathf.Clamp((float) stadiumAttendance / (float) stadiumCapacity, 0.0f, 1f);
    Texture2D texture2D1 = Resources.Load<Texture2D>(this.GetCrowdTexturePath() + "/CrowdTex");
    this.homeCrowd.SetTexture("_MainTex", (Texture) texture2D1);
    this.awayCrowd.SetTexture("_MainTex", (Texture) texture2D1);
    Texture2D texture2D2 = Resources.Load<Texture2D>(this.GetCrowdTexturePath() + "/CrowdMask");
    this.homeCrowd.SetTexture("_MaskTex", (Texture) texture2D2);
    this.awayCrowd.SetTexture("_MaskTex", (Texture) texture2D2);
    this.SetCrowdState(StadiumCrowd.Team.HOME, StadiumCrowd.Action.STANDING);
    this.SetCrowdState(StadiumCrowd.Team.AWAY, StadiumCrowd.Action.STANDING);
  }

  public void SetCrowdColours(StadiumCrowd.Team team, Color colour1, Color colour2)
  {
    Material material = team == StadiumCrowd.Team.HOME ? this.homeCrowd : this.awayCrowd;
    material.SetColor("TeamColour", colour1);
    material.SetColor("TeamColour2", colour2);
    material.SetColor("TeamColour3", Helpers.HexToColour("FFDF96"));
  }

  public void SetCrowdState(StadiumCrowd.Team team, StadiumCrowd.Action newAction)
  {
    if ((team == StadiumCrowd.Team.HOME ? this.homeAction : this.awayAction) == newAction)
      return;
    Material material = team == StadiumCrowd.Team.HOME ? this.homeCrowd : this.awayCrowd;
    Vector4 vector4 = team == StadiumCrowd.Team.HOME ? this.homeOffsetVector : this.awayOffsetVector;
    switch (newAction)
    {
      case StadiumCrowd.Action.DISAPPOINTED:
        vector4.x = 0.25f;
        break;
      case StadiumCrowd.Action.STANDING:
        vector4.x = 0.5f;
        break;
      case StadiumCrowd.Action.CHEERING:
        vector4.x = 0.75f;
        break;
      default:
        vector4.x = 0.0f;
        break;
    }
    material.SetVector("ColumnOffset", vector4);
    if (team == StadiumCrowd.Team.HOME)
      this.homeAction = newAction;
    else
      this.awayAction = newAction;
  }

  public void SetCrowdSpeed(float speed)
  {
    if ((double) speed == (double) this.crowdSpeed)
      return;
    this.homeCrowd.SetFloat("_TimeSpeed", speed);
    this.awayCrowd.SetFloat("_TimeSpeed", speed);
    this.crowdSpeed = speed;
  }

  public enum Action
  {
    DISAPPOINTED,
    SITTING,
    STANDING,
    CHEERING,
  }

  public enum Team
  {
    HOME,
    AWAY,
  }
}
