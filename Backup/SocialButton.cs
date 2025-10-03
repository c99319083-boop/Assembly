// Decompiled with JetBrains decompiler
// Type: SocialButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class SocialButton : MonoBehaviour
{
  [SerializeField]
  private SocialButton.SocialPlatform socialPlatform;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickButton));
  }

  private void OnClickButton() => Application.OpenURL(this.GetSocialURL());

  private string GetSocialURL()
  {
    string socialUrl;
    switch (this.socialPlatform)
    {
      case SocialButton.SocialPlatform.Facebook:
        socialUrl = "https://www.facebook.com/InvinciblesGames/";
        break;
      case SocialButton.SocialPlatform.Instagram:
        socialUrl = "https://www.instagram.com/invinciblesgames/";
        break;
      case SocialButton.SocialPlatform.X:
        socialUrl = "https://x.com/InvncblsGames";
        break;
      case SocialButton.SocialPlatform.Discord:
        socialUrl = "http://discord.gg/invinciblesgames";
        break;
      case SocialButton.SocialPlatform.YouTube:
        socialUrl = "https://www.youtube.com/@InvinciblesGames/featured/";
        break;
      default:
        socialUrl = "";
        break;
    }
    return socialUrl;
  }

  private enum SocialPlatform
  {
    Facebook,
    Instagram,
    X,
    Discord,
    YouTube,
  }
}
