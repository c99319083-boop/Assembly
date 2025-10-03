// Decompiled with JetBrains decompiler
// Type: Facilities3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class Facilities3D : MonoBehaviour
{
  public const string FacilityPrefabName = "Facilities/SM21_Map/Prefabs/Desktop/Map_Desktop";
  public const float MaxSpeed = 0.3f;
  private const float moveTime = 1f;
  public static Action<FacilitySection.Type> OnChangeFacilityCamera;
  public static bool ScreenActive;
  public GameObject origin;
  public Camera cameraRef;
  public Camera overlayCameraRef;
  public FacilitySection.Type currentFacility;
  public FacilitySection.Type nextFacility;
  private float rotation = -90f;
  private float acceleration;
  private float sensitivity = 1f;
  private Vector2 prevMousePos;
  private Vector2 startMousePos;
  private Vector2 mouseDelta;
  private bool isSwiping;
  private bool movingCamera;
  private float cameraLerp;
  private bool lockGamecanvas;
  private float delayAfterInhibiting;

  public bool PreventScreenChange => this.movingCamera;

  private bool ChangingFacility => this.currentFacility != this.nextFacility;

  private void Start()
  {
    this.DrawStadium();
    this.CheckForUpdatedModels();
  }

  private void DrawStadium()
  {
    GameObject gameObject = this.transform.Find("PitchExtras/StadiumContainer").gameObject;
    StadiumGenerator.Instance.GenerateStadium(Game.instance.CurrentManagedClubId, (short) -1, forceRegenerate: true);
    StadiumGenerator.Instance.SetSubBenchAppearance(Game.instance.CurrentManagedClubId, false);
  }

  public void CheckForUpdatedModels()
  {
    foreach (Transform parent in this.transform)
    {
      if ((UnityEngine.Object) parent.GetComponent<FacilitySection>() != (UnityEngine.Object) null)
      {
        Facility treeIdFromSection = this.GetTreeIDFromSection(parent.GetComponent<FacilitySection>());
        if ((UnityEngine.Object) parent.GetComponent<FacilityBuilding>() != (UnityEngine.Object) null)
        {
          FacilityBuilding component = parent.GetComponent<FacilityBuilding>();
          FacilityUnlock unlockInProgress = Facilities.GetUnlockInProgress(treeIdFromSection);
          string path = (string) null;
          string str = (string) null;
          bool flag = false;
          if (unlockInProgress != null)
          {
            path = "Facilities/SM21_Map/Prefabs/" + component.PrefabTiers[unlockInProgress.Level].ConstPath;
            str = path.Substring(path.Length - 6, 6);
          }
          for (int index = 0; index < parent.childCount; ++index)
          {
            if (parent.GetChild(index).name != str && component.CurrentID != Facilities.GetFacilityLevel(treeIdFromSection))
              UnityEngine.Object.Destroy((UnityEngine.Object) parent.GetChild(index).gameObject);
            else if (parent.GetChild(index).name == str + "(Clone)")
              flag = true;
          }
          if (component.CurrentID != Facilities.GetFacilityLevel(treeIdFromSection))
            UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Facilities/SM21_Map/Prefabs/" + component.PrefabTiers[Facilities.GetFacilityLevel(treeIdFromSection)].PrefabPath), parent);
          if (path != null && !flag)
            UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(path), parent);
          component.CurrentID = Facilities.GetFacilityLevel(treeIdFromSection);
        }
      }
    }
  }

  private Facility GetTreeIDFromSection(FacilitySection section)
  {
    Facility treeIdFromSection;
    switch (section.type)
    {
      case FacilitySection.Type.TRAINING:
        treeIdFromSection = Facility.Training;
        break;
      case FacilitySection.Type.YOUTH_ACADEMY:
        treeIdFromSection = Facility.YouthAcademy;
        break;
      case FacilitySection.Type.SCOUTING:
        treeIdFromSection = Facility.Scouting;
        break;
      default:
        treeIdFromSection = Facility.ClubZone;
        break;
    }
    return treeIdFromSection;
  }

  private bool IsNavigationAllowed()
  {
    if (ModalController.Instance().IsModalDisplayed || Facilities3D.ScreenActive)
      this.delayAfterInhibiting = 1f;
    else if ((double) this.delayAfterInhibiting > 0.0)
      this.delayAfterInhibiting -= Time.deltaTime;
    return (double) this.delayAfterInhibiting <= 0.0;
  }

  private void Update()
  {
    if (this.IsNavigationAllowed())
    {
      if (!this.ChangingFacility && this.currentFacility == FacilitySection.Type.OVERVIEW)
      {
        if (Input.GetMouseButtonDown(0))
        {
          this.prevMousePos = (Vector2) Input.mousePosition;
          this.startMousePos = (Vector2) Input.mousePosition;
        }
        if (Input.GetMouseButton(0))
        {
          this.CheckSwipe();
          if (this.isSwiping)
            this.SwipeScreen();
          this.prevMousePos = (Vector2) Input.mousePosition;
          if ((double) this.mouseDelta.x == 0.0)
            this.acceleration = 0.0f;
        }
        else
          this.AutoRotateCamera();
      }
      this.MoveCamera();
    }
    else
    {
      if (this.currentFacility == this.nextFacility)
        return;
      this.MoveCamera();
    }
  }

  private void AutoRotateCamera()
  {
    this.rotation += 1f * Time.deltaTime;
    this.origin.transform.localEulerAngles = new Vector3(0.0f, this.rotation, 0.0f);
  }

  public void FacilityClick(FacilitySection.Type type)
  {
    if (!this.IsNavigationAllowed() || this.ChangingFacility || !Input.GetMouseButtonUp(0))
      return;
    this.acceleration = 0.0f;
    if (!this.isSwiping)
      this.ChangeFacility(type);
    this.isSwiping = false;
  }

  private void CheckSwipe()
  {
    this.isSwiping = (double) Vector2.Distance(this.startMousePos, this.prevMousePos) > 5.0;
  }

  private void SwipeScreen()
  {
    this.mouseDelta = (Vector2) Input.mousePosition - this.prevMousePos;
    this.rotation += this.mouseDelta.x * this.acceleration * this.sensitivity;
    this.origin.transform.localEulerAngles = new Vector3(0.0f, this.rotation, 0.0f);
    if ((double) this.acceleration > 0.30000001192092896)
      return;
    this.acceleration += 0.025f;
  }

  private void MoveCamera()
  {
    if (this.lockGamecanvas)
      this.lockGamecanvas = false;
    if (this.currentFacility == this.nextFacility)
      return;
    if (!this.movingCamera)
    {
      this.SetMovePosition();
      this.StartCameraMoving();
    }
    else
    {
      this.LerpToMovePosition();
      if ((double) this.cameraLerp != 1.0)
        return;
      this.ShowNextFacilityScreen();
      this.currentFacility = this.nextFacility;
      this.ShowOverviewDetails();
      this.FinishCameraMoving();
    }
  }

  private void ShowOverviewDetails()
  {
    if (this.currentFacility != FacilitySection.Type.OVERVIEW)
      return;
    foreach (Billboard billboard in UnityEngine.Object.FindObjectsOfType<Billboard>())
      billboard.LookAtCamera();
  }

  private void ShowNextFacilityScreen()
  {
    byte screen = 0;
    switch (this.nextFacility)
    {
      case FacilitySection.Type.OVERVIEW:
        screen = (byte) 45;
        break;
      case FacilitySection.Type.STADIUM:
        screen = (byte) 43;
        break;
      case FacilitySection.Type.TRAINING:
        screen = (byte) 13;
        break;
      case FacilitySection.Type.YOUTH_ACADEMY:
        screen = (byte) 41;
        break;
      case FacilitySection.Type.SCOUTING:
        screen = (byte) 20;
        break;
      case FacilitySection.Type.CLUB_ZONE:
        screen = (byte) 102;
        break;
    }
    this.StartCoroutine(this.ChangeScreenAfterTime(screen, 0.1f));
  }

  private void LerpToMovePosition()
  {
    if ((double) this.cameraLerp >= 1.0)
      return;
    this.cameraLerp += Time.deltaTime / 1f;
    if ((double) this.cameraLerp <= 1.0)
      return;
    this.cameraLerp = 1f;
  }

  private void SetMovePosition()
  {
    this.cameraLerp = 0.0f;
    if (this.nextFacility != FacilitySection.Type.STADIUM)
      return;
    this.rotation = (this.origin.transform.localEulerAngles with
    {
      x = 0.0f,
      z = 0.0f
    }).y;
  }

  private void StartCameraMoving() => this.movingCamera = true;

  private void FinishCameraMoving()
  {
    this.movingCamera = false;
    if (this.currentFacility == FacilitySection.Type.OVERVIEW)
      return;
    this.lockGamecanvas = true;
  }

  private IEnumerator ChangeScreenAfterTime(byte screen, float seconds)
  {
    yield return (object) new WaitForSeconds(seconds);
    UI.GetInstance().ChangeScreen((int) screen);
  }

  public void ResetCamera()
  {
    this.startMousePos = Vector2.zero;
    this.prevMousePos = Vector2.zero;
    this.mouseDelta = Vector2.zero;
  }

  public void ChangeFacility(FacilitySection.Type facility)
  {
    this.nextFacility = facility;
    this.cameraRef.transform.localEulerAngles = Vector3.zero;
    Action<FacilitySection.Type> changeFacilityCamera = Facilities3D.OnChangeFacilityCamera;
    if (changeFacilityCamera == null)
      return;
    changeFacilityCamera(facility);
  }

  public void InstantlyJumpToPosition(FacilitySection.Type type)
  {
    Action<FacilitySection.Type> changeFacilityCamera = Facilities3D.OnChangeFacilityCamera;
    if (changeFacilityCamera != null)
      changeFacilityCamera(type);
    if (type == FacilitySection.Type.OVERVIEW)
      return;
    this.currentFacility = type;
    this.nextFacility = type;
  }

  public static void CloseFacilitiesScreen(Facility facilityType)
  {
    UI.GetInstance().topBar.gameObject.SetActive(true);
    Facilities3D.ScreenActive = false;
    switch (facilityType)
    {
      case Facility.ClubZone:
        UI.GetInstance().ChangeScreen(102);
        break;
      case Facility.YouthAcademy:
        UI.GetInstance().ChangeScreen(41);
        break;
      case Facility.Training:
        UI.GetInstance().ChangeScreen(13);
        break;
      case Facility.Scouting:
        UI.GetInstance().ChangeScreen(20);
        break;
    }
  }
}
