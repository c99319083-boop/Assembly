// Decompiled with JetBrains decompiler
// Type: MobileInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
internal class MobileInput : MonoBehaviour
{
  private bool inputDetected;
  private Vector2 firstPressCoords;
  private Vector2 thisFramePos;
  private Vector2 lastFramePos;
  private Vector2 tempPressPosMouse;
  private Vector2 tempSwipeMouse;
  private float pressDistance;
  private float touchDeadzone = 15f;
  private int lockDirection;
  private const int CONST_NO_LOCK = 0;
  private const int CONST_LOCK_VERTICAL = 1;
  private const int CONST_LOCK_HORIZONTAL = 2;
  public RectTransform sliderRect;
  private Vector2 screenVelocity;
  private float friction = 0.8f;
  private float snapToX;
  private float currentX;
  private float currentY;
  private float percentageToNextScreen;
  private float t;
  private float swipeThreshold = 3f;
  private float snapTime = 0.4f;
  public int currentScreen;
  private bool beingMoved;
  public bool useTouch;
  private Touch touch;
  private UI ui;

  private void Start() => this.ui = GameObject.Find("UI").GetComponent<UI>();

  private void Update() => this.Swipe();

  public void Swipe()
  {
    if (Input.GetMouseButtonDown(0) && !this.inputDetected)
    {
      this.useTouch = false;
      this.firstPressCoords = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
      this.inputDetected = true;
      this.lockDirection = 0;
    }
    if (this.inputDetected)
    {
      this.thisFramePos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
      this.pressDistance = Vector2.Distance(this.firstPressCoords, this.thisFramePos);
      if (this.lockDirection == 0)
      {
        if ((double) this.pressDistance > (double) this.touchDeadzone)
        {
          this.tempPressPosMouse = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
          this.tempSwipeMouse = new Vector2(this.tempPressPosMouse.x - this.firstPressCoords.x, this.tempPressPosMouse.y - this.firstPressCoords.y);
          this.tempSwipeMouse.Normalize();
          if (((double) this.tempSwipeMouse.y > 0.0 || (double) this.tempSwipeMouse.y < 0.0) && (double) this.tempSwipeMouse.x > -0.5 && (double) this.tempSwipeMouse.x < 0.5)
            this.lockDirection = 1;
          if (((double) this.tempSwipeMouse.x > 0.0 || (double) this.tempSwipeMouse.x < 0.0) && (double) this.tempSwipeMouse.y > -0.5 && (double) this.tempSwipeMouse.y < 0.5)
          {
            this.beingMoved = true;
            this.lockDirection = 2;
          }
        }
      }
      else if (this.lockDirection == 2)
      {
        float x = this.lastFramePos.x - this.thisFramePos.x;
        this.sliderRect.localPosition = this.sliderRect.localPosition - new Vector3(x, 0.0f, 0.0f);
        this.screenVelocity = new Vector2(x, 0.0f);
        this.screenVelocity *= Mathf.Pow(this.friction, Time.deltaTime);
        this.currentX = this.sliderRect.localPosition.x;
        this.t = 0.0f;
        this.percentageToNextScreen = (float) ((double) (this.snapToX - this.currentX) / (double) this.sliderRect.rect.width * 100.0);
      }
      this.lastFramePos = this.thisFramePos;
    }
    if (Input.GetMouseButtonUp(0))
      this.ScreenReleased();
    if (this.beingMoved)
      return;
    this.UpdateScreenPosition();
  }

  private void ScreenReleased()
  {
    this.inputDetected = false;
    this.beingMoved = false;
    this.useTouch = false;
    if ((double) this.screenVelocity.x > (double) this.swipeThreshold || (double) this.percentageToNextScreen > 50.0)
    {
      if (this.currentScreen == this.sliderRect.transform.childCount - 1 - 1)
        this.MoveToScreen(this.currentScreen);
      else
        this.MoveToScreen(this.currentScreen + 1);
    }
    if ((double) this.screenVelocity.x < -(double) this.swipeThreshold || (double) this.percentageToNextScreen < -50.0)
    {
      if (this.currentScreen == 0)
        this.MoveToScreen(this.currentScreen);
      else
        this.MoveToScreen(this.currentScreen - 1);
    }
    this.percentageToNextScreen = 0.0f;
    this.screenVelocity = Vector2.zero;
  }

  public void MoveToScreen(int screenVal)
  {
    this.snapToX = (float) (1920 * screenVal * -1);
    this.currentX = this.sliderRect.localPosition.x;
    this.t = 0.0f;
    this.currentScreen = screenVal;
  }

  private void UpdateScreenPosition()
  {
    this.sliderRect.localPosition = Vector3.Lerp(new Vector3(this.currentX, this.currentY, 0.0f), new Vector3(this.snapToX, this.currentY, 0.0f), this.t);
    if ((double) this.t >= 1.0)
      return;
    this.t += Time.deltaTime / this.snapTime;
  }
}
