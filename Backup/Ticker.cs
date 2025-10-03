// Decompiled with JetBrains decompiler
// Type: Ticker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
public class Ticker : MonoBehaviour
{
  [SerializeField]
  [Range(20f, 100f)]
  private float scrollSpeed = 40f;
  [SerializeField]
  protected RectTransform rectOne;
  [SerializeField]
  protected RectTransform rectTwo;
  private float yPosition;

  protected virtual void Awake() => this.yPosition = this.rectOne.anchoredPosition.y;

  private void Update()
  {
    this.rectOne.Translate(this.scrollSpeed * Time.deltaTime * Vector3.left);
    this.rectTwo.Translate(this.scrollSpeed * Time.deltaTime * Vector3.left);
    if ((double) this.rectOne.anchoredPosition.x < 0.0)
      this.RepositionBehindOtherUIElement(this.rectOne, this.rectTwo);
    if ((double) this.rectTwo.anchoredPosition.x >= 0.0)
      return;
    this.RepositionBehindOtherUIElement(this.rectTwo, this.rectOne);
  }

  private void AlignYPosition(RectTransform rectTransform)
  {
    if ((double) rectTransform.anchoredPosition.y == (double) this.yPosition)
      return;
    rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, this.yPosition);
  }

  private void RepositionBehindOtherUIElement(RectTransform rectToPosition, RectTransform otherRect)
  {
    float x = otherRect.anchoredPosition.x + rectToPosition.sizeDelta.x;
    rectToPosition.anchoredPosition = new Vector2(x, this.yPosition);
  }

  protected void AssignStartPositions() => this.StartCoroutine(this.AssignStartPositionRoutine());

  private IEnumerator AssignStartPositionRoutine()
  {
    yield return (object) new WaitForSeconds(0.25f);
    this.RepositionBehindOtherUIElement(this.rectTwo, this.rectOne);
    this.AlignYPosition(this.rectOne);
    this.AlignYPosition(this.rectTwo);
  }
}
