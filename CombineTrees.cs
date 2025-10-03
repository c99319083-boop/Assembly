// Decompiled with JetBrains decompiler
// Type: CombineTrees
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class CombineTrees : MonoBehaviour
{
  private int framesWaited;
  private int framesToWait = 1;
  private bool treesCombined;

  private void Update()
  {
    if (this.treesCombined)
      return;
    if (this.framesWaited < this.framesToWait)
    {
      ++this.framesWaited;
    }
    else
    {
      this.CombineAllTrees();
      this.treesCombined = true;
    }
  }

  private void CombineAllTrees()
  {
    MeshFilter[] componentsInChildren = this.GetComponentsInChildren<MeshFilter>(true);
    for (int index = 0; index < this.transform.childCount; ++index)
      this.transform.GetChild(index).gameObject.SetActive(false);
    GameObject gameObject = new GameObject("All Trees");
    gameObject.transform.SetParent(this.transform);
    MeshRenderer meshRenderer = (MeshRenderer) gameObject.AddComponent(typeof (MeshRenderer));
    MeshFilter meshFilter = (MeshFilter) gameObject.AddComponent(typeof (MeshFilter));
    CombineInstance[] combine = new CombineInstance[componentsInChildren.Length];
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      combine[index].mesh = componentsInChildren[index].sharedMesh;
      combine[index].transform = componentsInChildren[index].transform.localToWorldMatrix;
    }
    Mesh mesh = new Mesh();
    mesh.CombineMeshes(combine, true);
    meshFilter.sharedMesh = mesh;
    meshRenderer.sharedMaterial = componentsInChildren[0].GetComponent<MeshRenderer>().sharedMaterial;
  }
}
