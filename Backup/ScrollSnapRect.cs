// Decompiled with JetBrains decompiler
// Type: ScrollSnapRect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Image))]
[RequireComponent(typeof (Mask))]
[RequireComponent(typeof (ScrollRect))]
public class ScrollSnapRect : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IEndDragHandler,
  IDragHandler
{
  private const int AutomaticThresholdWithoutUserInteractionSeconds = 5;
  private const int FastSwipeThresholdDistance = 100;
  public const float DecelerationRate = 10f;
  public int skipDurationSeconds = 10;
  private ScrollRect scrollRectComponent;
  private RectTransform scrollRectRect;
  private RectTransform container;
  private List<Vector2> pagePositions = new List<Vector2>();
  private int currentPage;
  private bool lerp;
  private Vector2 lerpTo;
  private bool dragging;
  private Vector2 startPosition;
  private DateTime lastTouched;
  private float timeSinceLastSkip;
  private Transform dotsParent;
  private bool initialised;

  public void Setup(Transform dotsParent, int displayInterval)
  {
    this.dotsParent = dotsParent;
    this.skipDurationSeconds = displayInterval;
    this.scrollRectComponent = this.GetComponent<ScrollRect>();
    this.scrollRectRect = this.transform.parent.GetComponent<RectTransform>();
    this.container = this.scrollRectComponent.content;
  }

  public void Init()
  {
    this.initialised = false;
    this.ShowCurrentDot();
    this.lerp = false;
    this.lastTouched = DateTime.UtcNow.AddHours(-1.0);
    this.StartCoroutine(this.Populate());
  }

  private IEnumerator Populate()
  {
    yield return (object) new WaitForEndOfFrame();
    this.SetPagePositions();
    this.SetStartingPage();
    this.initialised = true;
  }

  private void Update()
  {
    if (!this.initialised)
      return;
    this.timeSinceLastSkip += Time.deltaTime;
    if ((double) this.timeSinceLastSkip > (double) this.skipDurationSeconds)
    {
      this.timeSinceLastSkip = 0.0f;
      this.NextScreenAutomatic();
    }
    if (this.lerp)
    {
      this.container.anchoredPosition = Vector2.Lerp(this.container.anchoredPosition, this.lerpTo, Mathf.Min(10f * Time.deltaTime, 1f));
      if ((double) Vector2.SqrMagnitude(this.container.anchoredPosition - this.lerpTo) < 0.25)
      {
        this.container.anchoredPosition = this.lerpTo;
        this.lerp = false;
        this.scrollRectComponent.velocity = Vector2.zero;
      }
    }
    if (Input.touchCount <= 0 && !Input.GetMouseButtonDown(0))
      return;
    this.UserTouchDetected();
  }

  private void SetPagePositions()
  {
    int width = (int) this.scrollRectRect.rect.width;
    int x = width * this.container.childCount;
    this.container.sizeDelta = new Vector2((float) x, 0.0f);
    this.container.anchoredPosition = new Vector2((float) (x / 2), 0.0f);
    this.pagePositions.Clear();
    float spacing = this.transform.Find("Units").GetComponent<HorizontalLayoutGroup>().spacing;
    for (int index = 0; index < this.container.childCount; ++index)
    {
      RectTransform component = this.container.GetChild(index).GetComponent<RectTransform>();
      float num = index != 0 ? spacing : 0.0f;
      Vector2 vector2_1 = new Vector2((float) index * ((float) width + num), 0.0f);
      Vector2 vector2_2 = vector2_1;
      component.anchoredPosition = vector2_2;
      this.pagePositions.Add(-vector2_1);
    }
  }

  private void SetStartingPage()
  {
    this.container.anchoredPosition = Vector2.zero;
    this.currentPage = 0;
  }

  private void LerpToPage(int pageIndex)
  {
    pageIndex = Mathf.Clamp(pageIndex, 0, this.container.childCount - 1);
    if (this.pagePositions == null || this.pagePositions.Count <= 0)
    {
      CrashReportLogging.Log($"LerpToPage - Attempting Lerp when pagePositions is null or empty. Null = {this.pagePositions == null}");
    }
    else
    {
      if (pageIndex < 0 || pageIndex >= this.pagePositions.Count)
      {
        CrashReportLogging.Log($"LerpToPage - Invalid Index. Index: {pageIndex} | Position Count: {this.pagePositions.Count}");
        pageIndex = 0;
      }
      this.lerpTo = this.pagePositions[pageIndex];
      this.lerp = true;
      this.currentPage = pageIndex;
      this.ShowCurrentDot();
    }
  }

  private void ShowCurrentDot()
  {
    if (!((UnityEngine.Object) this.dotsParent != (UnityEngine.Object) null))
      return;
    for (int index = 0; index < this.dotsParent.childCount; ++index)
    {
      this.dotsParent.GetChild(index).Find("Active").gameObject.SetActive(index == this.currentPage);
      this.dotsParent.GetChild(index).Find("Inactive").gameObject.SetActive(index != this.currentPage);
    }
  }

  public void ResetToFirstScreen() => this.LerpToPage(0);

  public void NextScreenAutomatic()
  {
    bool flag = (DateTime.UtcNow - this.lastTouched).TotalSeconds < 5.0;
    if (((this.dragging ? 1 : (this.lerp ? 1 : 0)) | (flag ? 1 : 0)) != 0)
      return;
    this.LerpToPage(this.currentPage == this.container.childCount - 1 ? 0 : this.currentPage + 1);
  }

  public void NextScreen() => this.LerpToPage(this.currentPage + 1);

  public void PreviousScreen() => this.LerpToPage(this.currentPage - 1);

  private int GetNearestPage()
  {
    Vector2 anchoredPosition = this.container.anchoredPosition;
    float num1 = float.MaxValue;
    int nearestPage = this.currentPage;
    for (int index = 0; index < this.pagePositions.Count; ++index)
    {
      float num2 = Vector2.SqrMagnitude(anchoredPosition - this.pagePositions[index]);
      if ((double) num2 < (double) num1)
      {
        num1 = num2;
        nearestPage = index;
      }
    }
    return nearestPage;
  }

  public void UserTouchDetected() => this.lastTouched = DateTime.UtcNow;

  public void OnBeginDrag(PointerEventData aEventData)
  {
    this.lerp = false;
    this.dragging = false;
    this.UserTouchDetected();
  }

  public void OnEndDrag(PointerEventData aEventData)
  {
    float f = this.startPosition.x - this.container.anchoredPosition.x;
    if ((double) Mathf.Abs(f) > 100.0)
    {
      if ((double) f > 0.0)
        this.NextScreen();
      else
        this.PreviousScreen();
    }
    else
      this.LerpToPage(this.GetNearestPage());
    this.dragging = false;
    this.UserTouchDetected();
  }

  public void OnDrag(PointerEventData aEventData)
  {
    if (!this.dragging)
    {
      this.dragging = true;
      this.startPosition = this.container.anchoredPosition;
    }
    this.UserTouchDetected();
  }
}
