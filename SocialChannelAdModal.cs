// Decompiled with JetBrains decompiler
// Type: SocialChannelAdModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class SocialChannelAdModal : InternalAdModal
{
  public static bool canTransition;
  [Header("Social Buttons")]
  [SerializeField]
  private Button facebookBtn;
  [SerializeField]
  private Button instagramBtn;
  [SerializeField]
  private Button twitterBtn;
  [SerializeField]
  private Button youtubeBtn;
  [SerializeField]
  private Button discordBtn;

  protected override void Awake()
  {
    base.Awake();
    this.DrawSocialButtons();
  }

  public void DrawSocialButtons()
  {
    this.facebookBtn.onClick.AddListener(new UnityAction(this.OnClickFacebookButton));
    this.twitterBtn.onClick.AddListener(new UnityAction(this.OnClickTwitterButton));
    this.instagramBtn.onClick.AddListener(new UnityAction(this.OnClickInstagramButton));
    this.youtubeBtn.onClick.AddListener(new UnityAction(this.OnClickYouTubeButton));
    this.discordBtn.onClick.AddListener(new UnityAction(this.OnClickDiscordButton));
  }

  private void OnClickFacebookButton()
  {
    Save.SaveData();
    AnalyticsController.LogEvent("socialButtonFacebook");
    this.StartCoroutine(this.OpenSocialMediaPage("http://socm.io/sm19fblike"));
  }

  private void OnClickTwitterButton()
  {
    Save.SaveData();
    AnalyticsController.LogEvent("socialButtonX");
    this.StartCoroutine(this.OpenSocialMediaPage("https://www.twitter.com/SoccerManager"));
  }

  private void OnClickInstagramButton()
  {
    Save.SaveData();
    AnalyticsController.LogEvent("socialButtonInstagram");
    this.StartCoroutine(this.OpenSocialMediaPage("https://www.instagram.com/soccermanagergames/?hl=en"));
  }

  private void OnClickYouTubeButton()
  {
    Save.SaveData();
    AnalyticsController.LogEvent("socialButtonYoutube");
    this.StartCoroutine(this.OpenSocialMediaPage("https://www.youtube.com/channel/UCeFFbS4jp0p0na6r-afGWlQ"));
  }

  private void OnClickDiscordButton()
  {
    Save.SaveData();
    AnalyticsController.LogEvent("socialButtonDiscord");
    this.StartCoroutine(this.OpenSocialMediaPage("https://discord.com/invite/VJfYaCRq9b"));
  }

  private IEnumerator OpenSocialMediaPage(string URL)
  {
    while (!SocialChannelAdModal.canTransition)
      yield return (object) null;
    Application.OpenURL(URL);
    SocialChannelAdModal.canTransition = false;
  }
}
