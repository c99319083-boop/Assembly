// Decompiled with JetBrains decompiler
// Type: StadiumGenerator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Stadium;
using ME;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
public class StadiumGenerator : MonoBehaviour
{
  private const string ResourcePitchPatternFilePath = "Patterns/GrassAlpha";
  public static Material seatsMaterial;
  public static Material seatsMaterialAway;
  public static Material crowdMaterial;
  public static Material pitchMaterial;
  private static StadiumGenerator instance;
  private StadiumPiece[] currentPieces;
  private GameObject[] pieceObjects;
  private bool generated;
  public bool shouldReGenerateStadium;
  public Dictionary<StadiumGenerator.StadiumPos, GameObject> stadiumDict = new Dictionary<StadiumGenerator.StadiumPos, GameObject>();
  public Dictionary<StadiumGenerator.StadiumPos, StadiumPiece> stadiumPieceDict = new Dictionary<StadiumGenerator.StadiumPos, StadiumPiece>();
  private bool roofState = true;
  private bool useAway;
  private StadiumCrowd crowd;
  private bool createdDugoutMaterial;
  private bool initialisedDugouts;
  private Material dugoutMaterial;
  private StadiumGenerator.StadiumPos posTurnedOffForCamera;

  public static void OnCleanup()
  {
    StadiumGenerator.seatsMaterial = (Material) null;
    StadiumGenerator.seatsMaterialAway = (Material) null;
    StadiumGenerator.crowdMaterial = (Material) null;
    StadiumGenerator.pitchMaterial = (Material) null;
    if (!((Object) StadiumGenerator.Instance != (Object) null))
      return;
    StadiumGenerator.Instance.Crowd.CleanupMaterials();
  }

  public static StadiumGenerator Instance
  {
    get
    {
      if ((Object) StadiumGenerator.instance == (Object) null)
        StadiumGenerator.instance = Object.FindObjectOfType<StadiumGenerator>(true);
      return StadiumGenerator.instance;
    }
  }

  public bool IsStadiumGenerated() => this.generated;

  private void OnEnable()
  {
    if (!this.shouldReGenerateStadium)
      return;
    this.GenerateStadium(Game.instance.CurrentManagedClubId, (short) -1, forceRegenerate: true);
  }

  public void RemoveUnderConstructionPiece()
  {
    StadiumPiece constructionPiece = Game.instance.CurrentFacilities.GetUnderConstructionPiece();
    if (constructionPiece == null)
      return;
    this.stadiumDict.Remove(constructionPiece.pieceLocation);
  }

  public void GenerateStadium(
    short homeTeamID,
    short awayClubID,
    bool showCrowd = false,
    bool forceRegenerate = false)
  {
    if (!(!this.generated | forceRegenerate))
      return;
    this.stadiumDict.Clear();
    this.stadiumPieceDict.Clear();
    StadiumStaticData.Load();
    bool isYourStadium = false;
    string hex1 = "FFFFFF";
    string hex2 = "FFFFFF";
    StadiumPiece[] stadiumPieceArray;
    if ((int) homeTeamID == (int) Game.instance.CurrentManagedClubId)
    {
      stadiumPieceArray = Game.instance.CurrentFacilities.StadiumPieces;
      isYourStadium = true;
    }
    else
      stadiumPieceArray = global::Stadium.SetupStadium(homeTeamID);
    if (UI.IsClubMode)
    {
      hex1 = Game.instance.g_ClubData[(int) homeTeamID].HomeColour1;
      hex2 = Game.instance.g_ClubData[(int) homeTeamID].HomeColour2;
    }
    else if (Game.instance.g_InternationalTeam.ContainsKey((CountryAssociationID) homeTeamID))
    {
      hex1 = Game.instance.g_InternationalTeam[(CountryAssociationID) homeTeamID].HomeColour1;
      hex2 = Game.instance.g_InternationalTeam[(CountryAssociationID) homeTeamID].HomeColour2;
    }
    if (this.pieceObjects == null)
    {
      this.pieceObjects = new GameObject[stadiumPieceArray.Length];
    }
    else
    {
      for (int index = 0; index < this.pieceObjects.Length; ++index)
        Object.Destroy((Object) this.pieceObjects[index]);
    }
    StadiumGenerator.seatsMaterial = new Material(Resources.Load<Material>("StadiumSeat"));
    if (StadiumGenerator.ShouldLoadCrowd())
      StadiumGenerator.crowdMaterial = new Material(Resources.Load<Material>("ParticleCrowd"));
    float num = 0.25f;
    Color colour = Helpers.HexToColour(hex1);
    if ((double) colour.grayscale > 0.949999988079071)
      colour = Helpers.HexToColour(hex2);
    if ((double) colour.grayscale < 0.25)
    {
      if ((double) colour.r > 1.0 - (double) num)
        colour.r = 1f;
      else
        colour.r += num;
      if ((double) colour.g > 1.0 - (double) num)
        colour.g = 1f;
      else
        colour.g += num;
      if ((double) colour.b > 1.0 - (double) num)
        colour.b = 1f;
      else
        colour.b += num;
    }
    StadiumGenerator.seatsMaterial.color = colour;
    for (int index = 0; index < stadiumPieceArray.Length; ++index)
    {
      stadiumPieceArray[index].StadiumGenerator = this;
      this.pieceObjects[index] = this.GeneratePiece(stadiumPieceArray[index], showCrowd);
    }
    if (awayClubID > (short) -1 && UI.IsClubMode)
    {
      this.Crowd.SetCrowdColours(StadiumCrowd.Team.HOME, Helpers.HexToColour(Game.instance.g_ClubData[(int) homeTeamID].HomeColour1), Helpers.HexToColour(Game.instance.g_ClubData[(int) homeTeamID].HomeShortsColour1));
      this.Crowd.SetCrowdColours(StadiumCrowd.Team.AWAY, Helpers.HexToColour(Game.instance.g_ClubData[(int) awayClubID].HomeColour1), Helpers.HexToColour(Game.instance.g_ClubData[(int) awayClubID].HomeShortsColour1));
    }
    this.SetPitchPattern(isYourStadium, (int) homeTeamID);
    this.currentPieces = stadiumPieceArray;
    this.PerformSupportCheck();
    this.generated = true;
  }

  private void PerformSupportCheck()
  {
    if (this.currentPieces == null)
      return;
    for (int index = 0; index < this.currentPieces.Length; ++index)
      this.currentPieces[index].ShouldDisableSupports(this.pieceObjects[index].GetComponent<StadiumPieceModel>());
  }

  public void GenerateStadium(
    StadiumPiece[] pieces,
    int grassCutID,
    Color HomeColour1,
    Color HomeColour2,
    Color AwayHomeColour1,
    Color AwayHomeColour2,
    bool showCrowd = false,
    bool forceRegenerate = false)
  {
    if (!(!this.generated | forceRegenerate))
      return;
    this.crowd = this.GetComponent<StadiumCrowd>();
    if (this.pieceObjects == null)
    {
      this.pieceObjects = new GameObject[pieces.Length];
    }
    else
    {
      for (int index = 0; index < this.pieceObjects.Length; ++index)
        Object.Destroy((Object) this.pieceObjects[index]);
    }
    StadiumGenerator.seatsMaterial = new Material(Resources.Load<Material>("StadiumSeat"));
    StadiumGenerator.crowdMaterial = new Material(Resources.Load<Material>("ParticleCrowd"));
    float num = 0.25f;
    Color color = HomeColour1;
    if ((double) color.grayscale > 0.949999988079071)
      color = HomeColour2;
    if ((double) color.grayscale < 0.25)
    {
      if ((double) color.r > 1.0 - (double) num)
        color.r = 1f;
      else
        color.r += num;
      if ((double) color.g > 1.0 - (double) num)
        color.g = 1f;
      else
        color.g += num;
      if ((double) color.b > 1.0 - (double) num)
        color.b = 1f;
      else
        color.b += num;
    }
    StadiumGenerator.seatsMaterial.color = color;
    for (int index = 0; index < pieces.Length; ++index)
      this.pieceObjects[index] = this.GeneratePiece(pieces[index], showCrowd);
    this.crowd.SetCrowdColours(StadiumCrowd.Team.HOME, HomeColour1, HomeColour2);
    this.crowd.SetCrowdColours(StadiumCrowd.Team.AWAY, AwayHomeColour1, AwayHomeColour2);
    this.SetPitchPattern(grassCutID);
    this.currentPieces = pieces;
    this.PerformSupportCheck();
    HoardingLoader.LoadHoardingTexture(this.pieceObjects);
    this.generated = true;
  }

  public GameObject GeneratePiece(
    StadiumPiece piece,
    bool showCrowd,
    int level = -1,
    bool updateDictionaries = false)
  {
    if (!this.stadiumPieceDict.ContainsKey(piece.pieceLocation))
      this.stadiumPieceDict.Add(piece.pieceLocation, piece);
    if (updateDictionaries)
      this.stadiumPieceDict[piece.pieceLocation] = piece;
    string str1 = "StadiumPieces/";
    int a = level != -1 ? level : piece.pieceLevel;
    if (piece.underConstruction)
      a = Game.instance.g_PrevStandLevel;
    if (SceneManager.GetActiveScene().name.Contains("Match"))
      a = Mathf.Max(a, 1);
    string str2;
    if (piece.isCorner)
    {
      str2 = str1 + "CornerLevel";
      if (piece.pieceLevel == 1)
        piece.pieceLevel = 0;
    }
    else
      str2 = str1 + "StandLevel";
    GameObject piece1;
    if (piece.pieceLocation == StadiumGenerator.StadiumPos.NORTH && a != 0)
    {
      piece1 = Object.Instantiate<GameObject>(Resources.Load<GameObject>($"{str2}{a.ToString()}T"), this.transform.GetChild((int) piece.pieceLocation));
      piece1.name = $"StandLevel{a.ToString()}(Clone)";
    }
    else
      piece1 = Object.Instantiate<GameObject>(Resources.Load<GameObject>(str2 + a.ToString()), this.transform.GetChild((int) piece.pieceLocation));
    StadiumPieceModel component1 = piece1.GetComponent<StadiumPieceModel>();
    if (piece.underConstruction)
    {
      if (!component1.isEmpty)
      {
        if (component1.seats != null && component1.seats.Length != 0)
        {
          for (int index = 0; index < component1.seats.Length; ++index)
            component1.seats[index].gameObject.SetActive(false);
        }
        if ((Object) component1.roof != (Object) null)
          component1.SetRoofState(false);
      }
      if ((Object) component1.construction != (Object) null)
        component1.construction.SetActive(true);
      showCrowd = false;
    }
    if (!component1.isEmpty)
    {
      if (component1.seats != null && component1.seats.Length != 0)
      {
        for (int index = 0; index < component1.seats.Length; ++index)
          component1.seats[index].sharedMaterial = StadiumGenerator.seatsMaterial;
      }
      if (piece.roofType == 0 && (Object) component1.roof != (Object) null)
        component1.SetRoofState(false);
      for (int index = 0; index < component1.crowd.Length; ++index)
      {
        ParticleSystem component2 = component1.crowd[index].GetComponent<ParticleSystem>();
        ParticleSystem.MainModule main = component2.main;
        if ((Object) component2.shape.mesh != (Object) null)
          main.maxParticles = (int) Mathf.Floor((float) component2.shape.mesh.vertexCount * this.Crowd.Capacity);
      }
      if (piece.pieceLocation != StadiumGenerator.StadiumPos.EAST)
        this.Crowd.SetTeam(StadiumCrowd.Team.HOME, component1, showCrowd);
      else
        this.Crowd.SetTeam(StadiumCrowd.Team.AWAY, component1, showCrowd);
    }
    if (!this.stadiumDict.ContainsKey(piece.pieceLocation))
      this.stadiumDict.Add(piece.pieceLocation, piece1);
    if (updateDictionaries)
      this.stadiumDict[piece.pieceLocation] = piece1;
    return piece1;
  }

  public void SetPitchPattern(bool isYourStadium, int clubID = -1)
  {
    MeshRenderer component = this.transform.parent.Find("PitchFloor").GetComponent<MeshRenderer>();
    Material newPitchMaterial = new Material(component.sharedMaterials[0]);
    Material[] materialArray = new Material[component.sharedMaterials.Length];
    for (int index = 0; index < materialArray.Length; ++index)
      materialArray[index] = index != 0 ? component.sharedMaterials[index] : newPitchMaterial;
    if (isYourStadium)
      this.LoadPitchCut(global::Stadium.yourGrassCut, newPitchMaterial);
    else
      this.LoadPitchCut(clubID % 4, newPitchMaterial);
    if ((Object) MatchMinimap.instance != (Object) null)
      MatchMinimap.instance.LoadPitchCut(isYourStadium ? global::Stadium.yourGrassCut : clubID % 4);
    component.sharedMaterials = materialArray;
  }

  private void LoadPitchCut(int patternIndex, Material newPitchMaterial)
  {
    newPitchMaterial.SetTexture("_PatternTex", (Texture) Resources.Load<Texture2D>("Patterns/GrassAlpha" + patternIndex.ToString()));
  }

  public void ShowCameraStandRoof(bool showRoof)
  {
    if (this.roofState == showRoof)
      return;
    this.roofState = showRoof;
    if (SeController.highlightMode == 5)
    {
      StadiumPieceModel component = this.pieceObjects[0].GetComponent<StadiumPieceModel>();
      if (!component.isEmpty)
      {
        if (component.crowd != null && component.crowd.Length != 0)
        {
          for (int index = 0; index < component.crowd.Length; ++index)
          {
            if ((Object) component.crowd[index] != (Object) null)
              component.crowd[index].gameObject.layer = 0;
          }
        }
        if ((Object) component.stewards != (Object) null)
          component.stewards.layer = 0;
      }
    }
    if (this.currentPieces[0].pieceLevel >= 4 || !((Object) this.pieceObjects[0].GetComponent<StadiumPieceModel>().roof != (Object) null))
      return;
    MeshRenderer roof = this.pieceObjects[0].GetComponent<StadiumPieceModel>().roof;
    if (!((Object) roof != (Object) null))
      return;
    MeshRenderer[] componentsInChildren = roof.GetComponentsInChildren<MeshRenderer>(true);
    if (componentsInChildren == null || componentsInChildren.Length == 0)
      return;
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if (!((Object) componentsInChildren[index] == (Object) null) && componentsInChildren[index].gameObject.name != "Shadow")
        componentsInChildren[index].enabled = showRoof;
    }
  }

  public void CreateBackdrop()
  {
    Transform transform = this.transform.parent.Find("StadiumTownBackground");
    for (int index = 0; index < this.currentPieces.Length; ++index)
    {
      switch (this.currentPieces[index].pieceLocation)
      {
        case StadiumGenerator.StadiumPos.EAST:
          transform.Find("BackgroundE").gameObject.SetActive(this.currentPieces[index].pieceLevel < 3);
          break;
        case StadiumGenerator.StadiumPos.SOUTH_EAST:
          transform.Find("BackgroundSE").gameObject.SetActive(this.currentPieces[index].pieceLevel < 3);
          break;
        case StadiumGenerator.StadiumPos.SOUTH:
          transform.Find("BackgroundS").gameObject.SetActive(this.currentPieces[index].pieceLevel < 3);
          break;
        case StadiumGenerator.StadiumPos.SOUTH_WEST:
          transform.Find("BackgroundSW").gameObject.SetActive(this.currentPieces[index].pieceLevel < 3);
          break;
        case StadiumGenerator.StadiumPos.WEST:
          transform.Find("BackgroundW").gameObject.SetActive(this.currentPieces[index].pieceLevel < 3);
          break;
      }
    }
  }

  public void SetSubBenchAppearance(short homeClubID, bool hasSubs, GameObject subsCharacters = null)
  {
    this.SetSubBenchAppearance(homeClubID, this.currentPieces[0].pieceLevel, hasSubs, subsCharacters);
  }

  public void SetSubBenchAppearance(
    short homeClubID,
    int level,
    bool hasSubs,
    GameObject subsCharacters = null)
  {
    if (!UI.IsClubMode)
      return;
    Color colour = Helpers.HexToColour(Game.instance.g_ClubData[(int) homeClubID].HomeColour1);
    Transform transform1 = this.transform.parent.Find("Benches");
    Transform transform2 = transform1.transform.Find("HomeDugout");
    Transform transform3 = transform1.transform.Find("AwayDugout");
    string n;
    int num;
    switch (level)
    {
      case 0:
      case 1:
      case 2:
        n = "SubsLevel1";
        num = 0;
        break;
      case 7:
      case 8:
        n = "SubsLevel3";
        num = 2;
        break;
      default:
        n = "SubsLevel2";
        num = 1;
        break;
    }
    if (!this.createdDugoutMaterial)
    {
      this.dugoutMaterial = new Material(transform2.GetChild(1).GetComponent<MeshRenderer>().sharedMaterial);
      this.dugoutMaterial.SetColor("Color_FD4BD081", colour);
      this.createdDugoutMaterial = true;
    }
    for (int index = 0; index < transform2.childCount; ++index)
    {
      if (index == num)
      {
        if (!transform2.GetChild(index).gameObject.activeSelf || !this.initialisedDugouts)
        {
          transform2.GetChild(index).gameObject.SetActive(true);
          switch (num)
          {
            case 0:
              transform2.GetChild(index).Find("Cover").GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              break;
            case 2:
              transform2.GetChild(index).GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              break;
            default:
              transform2.GetChild(index).GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              transform2.GetChild(index).Find("Cover").GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              break;
          }
        }
        if (!transform3.GetChild(index).gameObject.activeSelf || !this.initialisedDugouts)
        {
          transform3.GetChild(index).gameObject.SetActive(true);
          switch (num)
          {
            case 0:
              transform3.GetChild(index).Find("Cover").GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              continue;
            case 2:
              transform3.GetChild(index).GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              continue;
            default:
              transform3.GetChild(index).GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              transform3.GetChild(index).Find("Cover").GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              continue;
          }
        }
      }
      else
      {
        if (transform2.GetChild(index).gameObject.activeSelf)
          transform2.GetChild(index).gameObject.SetActive(false);
        if (transform3.GetChild(index).gameObject.activeSelf)
          transform3.GetChild(index).gameObject.SetActive(false);
      }
    }
    if (hasSubs && (Object) subsCharacters != (Object) null)
      subsCharacters.transform.position = transform1.Find(n).position;
    if (this.initialisedDugouts)
      return;
    this.initialisedDugouts = true;
  }

  public StadiumCrowd Crowd
  {
    get
    {
      if ((Object) this.crowd == (Object) null)
        this.crowd = this.gameObject.GetComponent<StadiumCrowd>();
      return this.crowd;
    }
  }

  public void DisableAllStadiumSections()
  {
    for (int index = 0; index < this.pieceObjects.Length; ++index)
      this.pieceObjects[index].SetActive(false);
  }

  public static bool ShouldLoadCrowd() => SceneManager.GetActiveScene().name.Contains("Match");

  public void SetPitchPattern(int grassCutID = -1)
  {
    MeshRenderer component = this.transform.parent.Find("PitchFloor").GetComponent<MeshRenderer>();
    Material newPitchMaterial = new Material(component.sharedMaterials[0]);
    Material[] materialArray = new Material[component.sharedMaterials.Length];
    for (int index = 0; index < materialArray.Length; ++index)
      materialArray[index] = index != 0 ? component.sharedMaterials[index] : newPitchMaterial;
    this.LoadPitchCut(grassCutID > -1 ? grassCutID : Random.Range(0, 3), newPitchMaterial);
    component.sharedMaterials = materialArray;
  }

  public void ShowCameraStandRoof(bool showRoof, bool isQuickMatch)
  {
    if (isQuickMatch)
    {
      StadiumPieceModel component = this.pieceObjects[0].GetComponent<StadiumPieceModel>();
      if (!component.isEmpty)
      {
        for (int index = 0; index < component.crowd.Length; ++index)
          component.crowd[index].gameObject.layer = 0;
        if ((Object) component.stewards != (Object) null)
          component.stewards.gameObject.layer = 0;
      }
    }
    if (this.currentPieces[0].pieceLevel >= 6 || !((Object) this.pieceObjects[0].GetComponent<StadiumPieceModel>().roof != (Object) null))
      return;
    MeshRenderer[] componentsInChildren = this.pieceObjects[0].GetComponent<StadiumPieceModel>().roof.GetComponentsInChildren<MeshRenderer>(true);
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if (componentsInChildren[index].gameObject.name != "Shadow")
        componentsInChildren[index].enabled = showRoof;
    }
  }

  public void SetSubBenchAppearance(Color seatColour, bool hasSubs)
  {
    this.SetSubBenchAppearance(seatColour, this.currentPieces[0].pieceLevel, hasSubs);
  }

  public void SetSubBenchAppearance(Color seatColour, int level, bool hasSubs)
  {
    Transform transform1 = this.transform.parent.Find("Benches");
    Transform transform2 = transform1.transform.Find("HomeDugout");
    Transform transform3 = transform1.transform.Find("AwayDugout");
    int num1;
    switch (level)
    {
      case 0:
      case 1:
      case 2:
        num1 = 0;
        break;
      case 7:
      case 8:
        num1 = 2;
        break;
      default:
        num1 = 1;
        break;
    }
    if (!this.createdDugoutMaterial)
    {
      this.dugoutMaterial = new Material(transform2.GetChild(1).GetComponent<MeshRenderer>().sharedMaterial);
      this.dugoutMaterial.SetColor("Color_FD4BD081", seatColour);
      this.createdDugoutMaterial = true;
    }
    for (int index = 0; index < transform2.childCount; ++index)
    {
      if (index == num1)
      {
        if (!transform2.GetChild(index).gameObject.activeSelf || !this.initialisedDugouts)
        {
          transform2.GetChild(index).gameObject.SetActive(true);
          switch (num1)
          {
            case 0:
              transform2.GetChild(index).Find("Cover").GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              break;
            case 2:
              transform2.GetChild(index).GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              break;
            default:
              transform2.GetChild(index).GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              transform2.GetChild(index).Find("Cover").GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              break;
          }
        }
        if (!transform3.GetChild(index).gameObject.activeSelf || !this.initialisedDugouts)
        {
          transform3.GetChild(index).gameObject.SetActive(true);
          switch (num1)
          {
            case 0:
              transform3.GetChild(index).Find("Cover").GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              continue;
            case 2:
              transform3.GetChild(index).GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              continue;
            default:
              transform3.GetChild(index).GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              transform3.GetChild(index).Find("Cover").GetComponent<MeshRenderer>().sharedMaterial = this.dugoutMaterial;
              continue;
          }
        }
      }
      else
      {
        if (transform2.GetChild(index).gameObject.activeSelf)
          transform2.GetChild(index).gameObject.SetActive(false);
        if (transform3.GetChild(index).gameObject.activeSelf)
          transform3.GetChild(index).gameObject.SetActive(false);
      }
    }
    int num2 = hasSubs ? 1 : 0;
    if (this.initialisedDugouts)
      return;
    this.initialisedDugouts = true;
  }

  public enum StadiumPos
  {
    NORTH,
    NORTH_EAST,
    EAST,
    SOUTH_EAST,
    SOUTH,
    SOUTH_WEST,
    WEST,
    NORTH_WEST,
  }
}
