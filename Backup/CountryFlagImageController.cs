// Decompiled with JetBrains decompiler
// Type: CountryFlagImageController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class CountryFlagImageController : MonoBehaviour
{
  private const string DefaultSpriteId = "Default";
  private static CountryFlagImageController instance;
  private Dictionary<string, Sprite> countryFlags = new Dictionary<string, Sprite>();

  public static CountryFlagImageController GetInstance() => CountryFlagImageController.instance;

  public Sprite GetFlagImage(string key)
  {
    if (!this.countryFlags.ContainsKey(key))
    {
      this.SetFlagImage(key);
      if (!this.countryFlags.ContainsKey(key))
        throw new IndexOutOfRangeException("ImageController.GetCountryFlag - key = " + key);
    }
    return this.countryFlags[key];
  }

  private void SetFlagImage(string KeyToLoad)
  {
    Sprite sprite = Resources.Load<Sprite>("COUNTRYFLAGS/flag" + KeyToLoad);
    this.countryFlags.Add(KeyToLoad, sprite);
  }

  public Sprite GetDefaultSprite()
  {
    if (!this.countryFlags.ContainsKey("Default"))
      this.countryFlags.Add("Default", Resources.Load<Sprite>("COUNTRYFLAGS/defaultcountry"));
    return this.countryFlags["Default"];
  }

  private void Awake()
  {
    if ((UnityEngine.Object) CountryFlagImageController.instance == (UnityEngine.Object) null)
    {
      CountryFlagImageController.instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    }
    else
    {
      if (!((UnityEngine.Object) CountryFlagImageController.instance != (UnityEngine.Object) this))
        return;
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
  }
}
