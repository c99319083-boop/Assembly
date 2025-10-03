// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SM_Dropdown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class SM_Dropdown : TMP_Dropdown
{
  public string sortingLayer;
  public UnityEvent<Transform> onItemCreated;
  private GameObject dropdownList;
  private Transform content;
  private GameObject blocker;

  protected override GameObject CreateDropdownList(GameObject template)
  {
    this.dropdownList = base.CreateDropdownList(template);
    if (!string.IsNullOrEmpty(this.sortingLayer))
      this.dropdownList.GetComponent<Canvas>().sortingLayerID = SortingLayer.NameToID(this.sortingLayer);
    this.content = this.dropdownList.transform.Find("Viewport/Content");
    return this.dropdownList;
  }

  protected override GameObject CreateBlocker(Canvas rootCanvas)
  {
    this.blocker = base.CreateBlocker(rootCanvas);
    if (!string.IsNullOrEmpty(this.sortingLayer))
      this.blocker.GetComponent<Canvas>().sortingLayerID = SortingLayer.NameToID(this.sortingLayer);
    this.blocker.AddComponent<LayoutElement>().ignoreLayout = true;
    this.blocker.GetComponent<RectTransform>().StretchToParent();
    this.LoopDropdownItems();
    return this.blocker;
  }

  private void LoopDropdownItems()
  {
    foreach (Transform transform in this.content)
    {
      if (transform.GetSiblingIndex() != 0)
        this.onItemCreated.Invoke(transform);
    }
  }
}
