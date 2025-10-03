// Decompiled with JetBrains decompiler
// Type: InvinciblesTabs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class InvinciblesTabs : MonoBehaviour
{
  [SerializeField]
  public Sprite SelectedImage;
  [SerializeField]
  public Sprite DeselectedImage;
  [SerializeField]
  public Sprite OriginalImage;
  [SerializeField]
  public Color SelectedTextColour;
  [SerializeField]
  public Color DeselectedTextColour;
  [SerializeField]
  public Color SelectedColour;
  [SerializeField]
  public Color DeselectedColour;
  [SerializeField]
  public float xPositionModifier;
  [SerializeField]
  public float yPositionModifier;
  [SerializeField]
  public bool moveableElements;
  [SerializeField]
  public InvinciblesTabs.SwapType TabSwapType;
  private List<Transform> tabs = new List<Transform>();

  private void Start()
  {
    this.SetupTabsList();
    this.SetupTabs();
  }

  private void SetupTabs() => this.SelectTab(0);

  private void SetupTabsList()
  {
    for (int index = 0; index < this.transform.childCount; ++index)
      this.tabs.Add(this.transform.GetChild(index));
  }

  public void SelectTab(int tabIndex)
  {
    int num = 0;
    foreach (Transform transform in this.transform)
    {
      if (transform.gameObject.activeSelf)
        transform.GetComponent<InvinciblesTab>().ToggleTab(num == tabIndex);
      ++num;
    }
  }

  public enum SwapType
  {
    Colour,
    Sprite,
  }

  public enum MovementType
  {
    Static,
    MoveWith,
  }
}
