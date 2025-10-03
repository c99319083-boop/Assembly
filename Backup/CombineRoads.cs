// Decompiled with JetBrains decompiler
// Type: CombineRoads
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using PathCreation.Examples;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class CombineRoads : MonoBehaviour
{
  private int framesWaited;
  private int framesToWait = 3;
  private bool roadsCombined;
  private float[] roadWidths = new float[2]{ 0.5f, 0.75f };
  private List<MeshFilter>[] roadMeshes = new List<MeshFilter>[2]
  {
    new List<MeshFilter>(),
    new List<MeshFilter>()
  };
  private KeyValuePair<bool, Material>[] roadMaterials = new KeyValuePair<bool, Material>[2];
  private int x;
  private int y;

  private void Update()
  {
    if (this.roadsCombined)
      return;
    if (this.framesWaited < this.framesToWait)
    {
      ++this.framesWaited;
    }
    else
    {
      this.CombineAllRoads();
      this.roadsCombined = true;
    }
  }

  private void CombineAllRoads()
  {
    RoadMeshCreator[] componentsInChildren = this.GetComponentsInChildren<RoadMeshCreator>(true);
    for (this.x = 0; this.x < componentsInChildren.Length; ++this.x)
    {
      RoadMeshCreator roadMeshCreator = componentsInChildren[this.x];
      for (this.y = 0; this.y < this.roadWidths.Length; ++this.y)
      {
        if ((double) this.roadWidths[this.y] == (double) roadMeshCreator.roadWidth)
        {
          this.roadMeshes[this.y].Add(roadMeshCreator.transform.parent.GetComponentInChildren<MeshFilter>(true));
          if (!this.roadMaterials[this.y].Key)
            this.roadMaterials[this.y] = new KeyValuePair<bool, Material>(true, roadMeshCreator.roadMaterial);
          roadMeshCreator.transform.parent.gameObject.SetActive(false);
        }
      }
    }
    for (this.x = 0; this.x < this.roadMeshes.Length; ++this.x)
    {
      GameObject gameObject = new GameObject("Road " + this.roadWidths[this.x].ToString());
      gameObject.transform.SetParent(this.transform);
      MeshRenderer meshRenderer = (MeshRenderer) gameObject.AddComponent(typeof (MeshRenderer));
      MeshFilter meshFilter = (MeshFilter) gameObject.AddComponent(typeof (MeshFilter));
      CombineInstance[] combine = new CombineInstance[this.roadMeshes[this.x].Count];
      for (int index = 0; index < this.roadMeshes[this.x].Count; ++index)
      {
        combine[index].mesh = this.roadMeshes[this.x][index].sharedMesh;
        combine[index].transform = this.roadMeshes[this.x][index].transform.localToWorldMatrix;
      }
      Mesh mesh = new Mesh();
      mesh.CombineMeshes(combine, true);
      meshFilter.sharedMesh = mesh;
      meshRenderer.sharedMaterial = this.roadMaterials[this.x].Value;
    }
  }
}
