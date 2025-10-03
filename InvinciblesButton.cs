// Decompiled with JetBrains decompiler
// Type: InvinciblesButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class InvinciblesButton : Button
{
  public Transform textTransform;
  public float xPositionModifier;
  public float yPositionModifier;
  public float newXPos;
  public float newYPos;

  private new void Start() => this.textTransform = this.transform.Find("Text");

  public override void OnPointerDown(PointerEventData eventData)
  {
    base.OnPointerDown(eventData);
    this.MoveChildElements(true);
  }

  public override void OnPointerUp(PointerEventData eventData)
  {
    base.OnPointerUp(eventData);
    this.MoveChildElements(false);
  }

  private void MoveChildElements(bool buttonPressed)
  {
    for (int index = 0; index < this.transform.childCount; ++index)
    {
      Transform child = this.transform.GetChild(index);
      if (buttonPressed)
      {
        this.newXPos = child.localPosition.x - this.xPositionModifier;
        this.newYPos = child.localPosition.y - this.yPositionModifier;
        child.localPosition = new Vector3(this.newXPos, this.newYPos, child.localPosition.z);
      }
      else
      {
        this.newXPos = child.localPosition.x + this.xPositionModifier;
        this.newYPos = child.localPosition.y + this.yPositionModifier;
        child.localPosition = new Vector3(this.newXPos, this.newYPos, child.localPosition.z);
      }
    }
  }
}
