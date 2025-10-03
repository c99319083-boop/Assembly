// Decompiled with JetBrains decompiler
// Type: KitLoadingTester
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class KitLoadingTester : MonoBehaviour
{
  public static KitLoadingTester instance;
  private LicencedKitData.KitData data;
  public List<Color> allColors = new List<Color>();

  public LicencedKitData.KitData lastLoaded
  {
    set
    {
      this.data = value;
      this.allColors = new List<Color>();
      this.allColors.Add(this.data.shirtPrimaryColour);
      this.allColors.Add(this.data.shirtSecondaryColour);
      this.allColors.Add(this.data.shortsColour);
      this.allColors.Add(this.data.socksColour);
    }
  }

  private void Awake()
  {
    if ((Object) KitLoadingTester.instance == (Object) null)
    {
      KitLoadingTester.instance = this;
      Object.DontDestroyOnLoad((Object) this.gameObject);
    }
    else
      Object.Destroy((Object) this.gameObject);
  }
}
