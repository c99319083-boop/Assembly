// Decompiled with JetBrains decompiler
// Type: DynamicSizeUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

#nullable disable
public class DynamicSizeUI : MonoBehaviour
{
  [SerializeField]
  private List<DynamicSizeUI.DynamicSizeData> dynamicSizeData;
  private RectTransform rectTransform;
  private DynamicSizeUI.DynamicSizeData bestMatch;
  private bool dimensionChange;

  public List<DynamicSizeUI.DynamicSizeData> DynamicSizeDatas => this.dynamicSizeData;

  public RectTransform RectTransform
  {
    get
    {
      if ((UnityEngine.Object) this.rectTransform == (UnityEngine.Object) null)
        this.rectTransform = this.GetComponent<RectTransform>();
      return this.rectTransform;
    }
  }

  private void OnRectTransformDimensionsChange() => this.dimensionChange = true;

  private void Update()
  {
    if (!this.dimensionChange)
      return;
    this.dimensionChange = false;
    float parentWidth = this.RectTransform.rect.width;
    float parentHeight = this.RectTransform.rect.height;
    Vector2 maxSize = new Vector2(parentWidth, parentHeight);
    this.dynamicSizeData.Sort((Comparison<DynamicSizeUI.DynamicSizeData>) ((a, b) =>
    {
      Vector2 threshold1 = a.GetThreshold(maxSize);
      Vector2 threshold2 = b.GetThreshold(maxSize);
      return (Mathf.Abs(parentWidth - threshold1.x) + Mathf.Abs(parentHeight - threshold1.y)).CompareTo(Mathf.Abs(parentWidth - threshold2.x) + Mathf.Abs(parentHeight - threshold2.y));
    }));
    this.bestMatch = this.dynamicSizeData[0];
    this.bestMatch.RectTransform.StretchToParent();
    foreach (DynamicSizeUI.DynamicSizeData dynamicSizeData in this.dynamicSizeData)
      dynamicSizeData.ToggleUI(dynamicSizeData == this.bestMatch);
  }

  [ContextMenu("Set Threshold Sizes")]
  public void SetThresholdSizes()
  {
    for (int index = 0; index < this.dynamicSizeData.Count; ++index)
      this.dynamicSizeData[index].SetThresholdSize();
  }

  [DebuggerDisplay("{UI.name} - {threshold}")]
  [Serializable]
  public class DynamicSizeData
  {
    [SerializeField]
    private RectTransform rectTransform;
    [SerializeField]
    private Vector2 threshold;
    [SerializeField]
    private bool isActive;

    public RectTransform RectTransform => this.rectTransform;

    public Vector2 GetThreshold(Vector2 maxSize)
    {
      return this.threshold * Mathf.Min(maxSize.x / this.threshold.x, maxSize.y / this.threshold.y);
    }

    public void ToggleUI(bool enable)
    {
      this.rectTransform.gameObject.SetActive(enable);
      this.isActive = enable;
    }

    public void SetThresholdSize()
    {
      Rect rect = this.rectTransform.rect;
      double width = (double) rect.width;
      rect = this.rectTransform.rect;
      double height = (double) rect.height;
      this.threshold = new Vector2((float) width, (float) height);
    }
  }
}
