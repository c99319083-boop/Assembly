// Decompiled with JetBrains decompiler
// Type: CombineFacilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class CombineFacilities : MonoBehaviour
{
  private bool housesCombined;

  private void Start()
  {
    if (this.housesCombined)
      return;
    this.CombineAllTrees();
    this.housesCombined = true;
  }

  private void CombineAllTrees()
  {
    MeshFilter[] componentsInChildren = this.GetComponentsInChildren<MeshFilter>(true);
    if (componentsInChildren.Length == 0)
      return;
    for (int index = 0; index < this.transform.childCount; ++index)
    {
      GameObject gameObject = this.transform.GetChild(index).gameObject;
      if (gameObject.tag != "ConstructionAssets")
        gameObject.SetActive(false);
    }
    GameObject gameObject1 = new GameObject("All Facilities");
    gameObject1.transform.SetParent(this.transform);
    MeshRenderer meshRenderer = gameObject1.AddComponent<MeshRenderer>();
    MeshFilter meshFilter = gameObject1.AddComponent<MeshFilter>();
    CombineInstance[] combine = new CombineInstance[componentsInChildren.Length];
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if ((Object) componentsInChildren[index] != (Object) null && (Object) componentsInChildren[index].sharedMesh != (Object) null)
      {
        combine[index].mesh = componentsInChildren[index].sharedMesh;
        combine[index].transform = componentsInChildren[index].transform.localToWorldMatrix;
      }
    }
    Mesh mesh = new Mesh();
    mesh.CombineMeshes(combine, true);
    meshFilter.sharedMesh = mesh;
    if (!((Object) componentsInChildren[0] != (Object) null))
      return;
    meshRenderer.sharedMaterial = componentsInChildren[0].GetComponent<MeshRenderer>().sharedMaterial;
  }
}
