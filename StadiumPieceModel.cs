// Decompiled with JetBrains decompiler
// Type: StadiumPieceModel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class StadiumPieceModel : MonoBehaviour
{
  public static StadiumPieceModel.QualityOption UseHighResCrowds;
  public bool isEmpty;
  [Space]
  public MeshRenderer[] seats;
  public MeshRenderer roof;
  public GameObject construction;
  public GameObject leftSupportParent;
  public GameObject rightSupport;
  public GameObject safetyEdgeLeft;
  public GameObject safetyEdgeRight;
  public GameObject floodlight;
  [Space]
  public bool showsAdverts;
  public MeshRenderer ads;
  [Space]
  public ParticleSystemRenderer[] crowd;
  [Space]
  public GameObject stewards;

  public void HideAllSupports(bool hideSafety = false)
  {
    if ((Object) this.leftSupportParent == (Object) null)
      return;
    int num = 2;
    if (hideSafety)
      num = 0;
    for (int index = num; index < this.leftSupportParent.transform.childCount; ++index)
      this.leftSupportParent.transform.GetChild(index).gameObject.SetActive(false);
  }

  public void SetRoofState(bool shouldRoofBeActive)
  {
    this.roof.gameObject.SetActive(shouldRoofBeActive);
    if ((Object) this.leftSupportParent != (Object) null)
      this.leftSupportParent.gameObject.SetActive(shouldRoofBeActive);
    if (!((Object) this.rightSupport != (Object) null))
      return;
    this.rightSupport.gameObject.SetActive(shouldRoofBeActive);
  }

  public delegate bool QualityOption();
}
