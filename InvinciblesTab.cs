// Decompiled with JetBrains decompiler
// Type: InvinciblesTab
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class InvinciblesTab : MonoBehaviour
{
  private InvinciblesTabs parentScript;
  private bool isActive;
  private bool needsReseting;
  private float newXPos;
  private float newYPos;
  private Vector3 originalPos;

  private void OnEnable()
  {
    this.parentScript = this.transform.parent.GetComponent<InvinciblesTabs>();
    Transform child = this.transform.GetChild(0);
    this.originalPos = new Vector3(child.localPosition.x, child.localPosition.y, child.localPosition.z);
  }

  public void ToggleTab(bool active)
  {
    this.needsReseting = this.isActive;
    this.isActive = active;
    switch (this.parentScript.TabSwapType)
    {
      case InvinciblesTabs.SwapType.Colour:
        this.ChangeTabColour();
        break;
      case InvinciblesTabs.SwapType.Sprite:
        this.ChangeSprite();
        if (this.parentScript.moveableElements)
        {
          this.MoveChildElements();
          break;
        }
        break;
    }
    this.ChangeTextColour();
  }

  private void ChangeSprite()
  {
    this.GetComponent<Image>().color = Color.white;
    this.GetComponent<Image>().sprite = this.isActive ? this.parentScript.SelectedImage : this.parentScript.DeselectedImage;
  }

  private void ChangeTextColour()
  {
    this.transform.Find("Text").GetComponent<TextMeshProUGUI>().color = this.isActive ? this.parentScript.SelectedTextColour : this.parentScript.DeselectedTextColour;
  }

  private void ChangeTabColour()
  {
    this.GetComponent<Image>().sprite = this.parentScript.OriginalImage;
    this.GetComponent<Image>().color = this.isActive ? this.parentScript.SelectedColour : this.parentScript.DeselectedColour;
  }

  private void MoveChildElements()
  {
    int num = 0;
    foreach (Transform transform in this.transform)
    {
      if (this.isActive)
      {
        this.newXPos = transform.localPosition.x - this.parentScript.xPositionModifier;
        this.newYPos = transform.localPosition.y - this.parentScript.yPositionModifier;
        transform.localPosition = new Vector3(this.newXPos, this.newYPos, transform.localPosition.z);
      }
      else if (this.needsReseting)
      {
        this.newXPos = transform.localPosition.x + this.parentScript.xPositionModifier;
        this.newYPos = transform.localPosition.y + this.parentScript.yPositionModifier;
        transform.localPosition = new Vector3(this.newXPos, this.newYPos, transform.localPosition.z);
      }
      ++num;
    }
  }
}
