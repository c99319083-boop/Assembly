// Decompiled with JetBrains decompiler
// Type: BallMaterialSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class BallMaterialSelector : MonoBehaviour
{
  private static Material bundesligaBall;
  private static Mesh bundesligaBallMesh;
  private static bool bundesligaBallLoaded;

  private void Awake()
  {
    if (!Language.IsGerman)
      return;
    if (!BallMaterialSelector.bundesligaBallLoaded)
    {
      BallMaterialSelector.bundesligaBall = Resources.Load<Material>("Balls/BundesligaBall2021");
      BallMaterialSelector.bundesligaBallMesh = Resources.Load<GameObject>("Balls/BundesligaBallMesh").GetComponent<MeshFilter>().sharedMesh;
      BallMaterialSelector.bundesligaBallLoaded = true;
    }
    this.GetComponent<MeshRenderer>().sharedMaterial = BallMaterialSelector.bundesligaBall;
    this.GetComponent<MeshFilter>().sharedMesh = BallMaterialSelector.bundesligaBallMesh;
  }
}
