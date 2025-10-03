// Decompiled with JetBrains decompiler
// Type: Assets.Stadium.HoardingLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Assets.Stadium;

public static class HoardingLoader
{
  private const string pathToMat = "PitchHoardingSM";
  private const string texInShaderName = "Texture2D_D6A3D20F";

  public static void LoadHoardingTexture(GameObject[] stadiumSections)
  {
    Texture2D texture2D = (Texture2D) Resources.Load("PitchHoardingSM");
    for (int index = 0; index < stadiumSections.Length; ++index)
    {
      StadiumPieceModel componentInChildren = stadiumSections[index].gameObject.GetComponentInChildren<StadiumPieceModel>();
      if ((Object) componentInChildren.ads != (Object) null)
        componentInChildren.ads.GetComponent<MeshRenderer>().material.SetTexture("Texture2D_D6A3D20F", (Texture) texture2D);
    }
    GameObject.Find("Hoardings").GetComponent<MeshRenderer>().material.SetTexture("Texture2D_D6A3D20F", (Texture) texture2D);
  }
}
