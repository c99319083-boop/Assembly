// Decompiled with JetBrains decompiler
// Type: PromotionData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Threading.Tasks;
using UnityEngine;

#nullable disable
[Serializable]
public class PromotionData
{
  private static PromotionData instance;
  public bool ModalActive;
  public bool MainMenuActive;
  public string ModalImageFilePath;
  public string MainMenuImageFilePath;
  public string ModalExternalLink;
  public string MainMenuExternalLink;
  public bool IsPreOrder;

  public static PromotionData Instance
  {
    get
    {
      if (PromotionData.instance == null || RemoteConfig.UseEditorRemoteConfig)
      {
        if (RemoteConfig.RemoteConfigReady)
        {
          PromotionData.instance = RemoteConfig.GetJSON<PromotionData>(RemoteKeys.PromotionObject, "{\"ModalActive\":false,\"MainMenuActive\":false,\"ModalImageFilePath\":\"\",\"MainMenuImageFilePath\":\"\",\"ModalExternalLink\":\"\",\"MainMenuExternalLink\":\"\",\"IsPreOrder\":false}");
          return PromotionData.instance;
        }
        PromotionData.instance = new PromotionData();
      }
      return PromotionData.instance;
    }
  }

  public static Sprite MainMenuSprite { get; private set; }

  public static Sprite ModalSprite { get; private set; }

  public Sprite GetAppStoreIcon()
  {
    string countryCode = PlayerPrefs.GetString("PrefLang", "en").Substring(0, 2);
    return this.IsPreOrder ? this.GetPreRegIcon(countryCode) : this.GetDownloadNowIcon(countryCode);
  }

  private Sprite GetPreRegIcon(string countryCode)
  {
    return Resources.Load<Sprite>("App Store Badges/Pre-Reg Android/pre-register-google-play_" + countryCode);
  }

  private Sprite GetDownloadNowIcon(string countryCode)
  {
    return Resources.Load<Sprite>("App Store Badges/Android/download-google-play_" + countryCode);
  }

  public static async Task CachePromotionAssets()
  {
    PromotionData promotionData = PromotionData.Instance;
    if (promotionData.MainMenuActive && (UnityEngine.Object) PromotionData.MainMenuSprite == (UnityEngine.Object) null)
      PromotionData.MainMenuSprite = await RemoteTexture.CreateSpriteFromFilePath(promotionData.MainMenuImageFilePath, "crossPromo_mainMenu");
    if (!promotionData.ModalActive)
      promotionData = (PromotionData) null;
    else if (!((UnityEngine.Object) PromotionData.ModalSprite == (UnityEngine.Object) null))
    {
      promotionData = (PromotionData) null;
    }
    else
    {
      PromotionData.ModalSprite = await RemoteTexture.CreateSpriteFromFilePath(promotionData.ModalImageFilePath, "crossPromo_modal");
      promotionData = (PromotionData) null;
    }
  }
}
