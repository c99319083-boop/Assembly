// Decompiled with JetBrains decompiler
// Type: ContinentImageController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class ContinentImageController : MonoBehaviour
{
  private static ContinentImageController instance;
  private Sprite missingCountryFlag;

  public static ContinentImageController GetInstance() => ContinentImageController.instance;

  private void Awake()
  {
    if ((Object) ContinentImageController.instance == (Object) null)
    {
      ContinentImageController.instance = this;
      Object.DontDestroyOnLoad((Object) this);
    }
    else
    {
      if (!((Object) ContinentImageController.instance != (Object) this))
        return;
      Object.Destroy((Object) this.gameObject);
    }
  }

  private void Start() => this.SetDefaultContinentImage();

  private void SetDefaultContinentImage()
  {
    this.missingCountryFlag = Resources.Load<Sprite>("defaultcountry");
  }
}
