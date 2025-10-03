// Decompiled with JetBrains decompiler
// Type: ProgressBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ProgressBar : MonoBehaviour
{
  private RectTransform rectTransContainer;
  private RectTransform progBarRectTrans;
  private Image[] barFillImage;
  private float containerWidth;
  private Vector2 containerSize;
  public float previousAmount;
  public float currentAmount;
  public float targetAmount;
  public float maxAmount = 1f;
  public bool progBarFilling;
  private float progress;
  public float timeToComplete = 1.5f;

  private void Awake()
  {
    this.rectTransContainer = this.gameObject.GetComponent<RectTransform>();
    this.containerSize = this.rectTransContainer.sizeDelta;
    this.containerWidth = this.rectTransContainer.rect.width;
    this.progBarRectTrans = this.gameObject.transform.GetChild(0).GetComponent<RectTransform>();
    this.barFillImage = new Image[this.gameObject.transform.childCount];
    for (int index = 0; index < this.gameObject.transform.childCount; ++index)
    {
      this.barFillImage[index] = this.gameObject.transform.GetChild(index).GetComponent<Image>();
      if ((Object) this.barFillImage[index] != (Object) null)
      {
        this.barFillImage[index].type = Image.Type.Filled;
        this.barFillImage[index].fillMethod = Image.FillMethod.Horizontal;
        this.barFillImage[index].fillAmount = 0.0f;
      }
    }
    this.progBarRectTrans.anchorMax = new Vector2(0.5f, 0.5f);
    this.progBarRectTrans.anchorMin = new Vector2(0.5f, 0.5f);
    this.progBarRectTrans.pivot = new Vector2(0.5f, 0.5f);
    this.progBarRectTrans.anchoredPosition = new Vector2(0.0f, 0.0f);
    this.progBarRectTrans.sizeDelta = this.rectTransContainer.sizeDelta;
  }

  private void Update()
  {
    if (!this.progBarFilling)
    {
      if ((double) this.targetAmount == (double) this.previousAmount)
        return;
      this.StartFilling();
    }
    else
    {
      if ((double) this.timeToComplete == 0.0)
        this.progress = 1f;
      else
        this.progress += Mathf.Max(Time.deltaTime, 0.032f) / this.timeToComplete;
      if ((double) this.progress >= 1.0)
      {
        this.progBarFilling = false;
        this.previousAmount = this.targetAmount;
        this.progress = 1f;
      }
      this.currentAmount = Mathf.Lerp(this.previousAmount / this.maxAmount, this.targetAmount / this.maxAmount, (float) (1.0 - 0.5 * (1.0 + (double) Mathf.Cos(3.14f * this.progress))));
      for (int index = 0; index < this.gameObject.transform.childCount; ++index)
      {
        if ((Object) this.barFillImage[index] != (Object) null)
          this.barFillImage[index].fillAmount = this.currentAmount;
      }
    }
  }

  public void StartFilling()
  {
    this.progBarFilling = true;
    this.progress = 0.0f;
  }

  public void InstantUnfill()
  {
    for (int index = 0; index < this.gameObject.transform.childCount; ++index)
    {
      this.barFillImage[index] = this.gameObject.transform.GetChild(index).GetComponent<Image>();
      if ((Object) this.barFillImage[index] != (Object) null)
        this.barFillImage[index].fillAmount = 0.0f;
    }
    this.progress = 0.0f;
    this.previousAmount = 0.0f;
    this.currentAmount = 0.0f;
    this.targetAmount = 0.0f;
  }

  public void SetBarColor(Color c)
  {
    for (int index = 0; index < this.gameObject.transform.childCount; ++index)
    {
      this.barFillImage[index] = this.gameObject.transform.GetChild(index).GetComponent<Image>();
      if ((Object) this.barFillImage[index] != (Object) null)
        this.barFillImage[index].color = c;
    }
  }
}
