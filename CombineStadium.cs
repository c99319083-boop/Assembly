// Decompiled with JetBrains decompiler
// Type: CombineStadium
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
public class CombineStadium : MonoBehaviour
{
  private int framesWaited;
  private int framesToWait;
  private bool stadiumCombined;
  private int x;
  private int y;

  private void Update()
  {
    if (this.stadiumCombined)
      return;
    if (this.framesWaited < this.framesToWait)
    {
      ++this.framesWaited;
    }
    else
    {
      this.CombineAllStadium();
      this.stadiumCombined = true;
    }
  }

  private void CombineAllStadium()
  {
    ArrayList searchList = new ArrayList();
    ArrayList arrayList = new ArrayList();
    MeshFilter[] componentsInChildren = this.gameObject.GetComponentsInChildren<MeshFilter>();
    for (int index = 0; index < this.transform.childCount; ++index)
      this.transform.GetChild(index).gameObject.SetActive(false);
    foreach (MeshFilter meshFilter in componentsInChildren)
    {
      MeshRenderer component = meshFilter.GetComponent<MeshRenderer>();
      if ((bool) (Object) component && (bool) (Object) meshFilter.sharedMesh && component.sharedMaterials.Length == meshFilter.sharedMesh.subMeshCount)
      {
        for (int index1 = 0; index1 < meshFilter.sharedMesh.subMeshCount; ++index1)
        {
          int index2 = this.Contains(searchList, component.sharedMaterials[index1].name);
          if (index2 == -1)
          {
            searchList.Add((object) component.sharedMaterials[index1]);
            index2 = searchList.Count - 1;
          }
          arrayList.Add((object) new ArrayList());
          (arrayList[index2] as ArrayList).Add((object) new CombineInstance()
          {
            transform = component.transform.localToWorldMatrix,
            subMeshIndex = index1,
            mesh = meshFilter.sharedMesh
          });
        }
      }
    }
    Mesh[] meshArray = new Mesh[searchList.Count];
    CombineInstance[] combine = new CombineInstance[searchList.Count];
    for (int index = 0; index < searchList.Count; ++index)
    {
      CombineInstance[] array = (arrayList[index] as ArrayList).ToArray(typeof (CombineInstance)) as CombineInstance[];
      meshArray[index] = new Mesh();
      meshArray[index].CombineMeshes(array, true, true);
      combine[index] = new CombineInstance();
      combine[index].mesh = meshArray[index];
      combine[index].subMeshIndex = 0;
    }
    GameObject gameObject = new GameObject("All Stadium");
    gameObject.transform.SetParent(this.transform);
    gameObject.layer = componentsInChildren[0].gameObject.layer;
    MeshRenderer meshRenderer = (MeshRenderer) gameObject.AddComponent(typeof (MeshRenderer));
    MeshFilter meshFilter1 = (MeshFilter) gameObject.AddComponent(typeof (MeshFilter));
    meshFilter1.sharedMesh = new Mesh();
    meshFilter1.sharedMesh.CombineMeshes(combine, false, false);
    Material[] array1 = searchList.ToArray(typeof (Material)) as Material[];
    meshRenderer.sharedMaterials = array1;
  }

  private int Contains(ArrayList searchList, string searchName)
  {
    for (int index = 0; index < searchList.Count; ++index)
    {
      if (((Object) searchList[index]).name == searchName)
        return index;
    }
    return -1;
  }
}
