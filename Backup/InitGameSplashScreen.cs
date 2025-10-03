// Decompiled with JetBrains decompiler
// Type: InitGameSplashScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System.Collections;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;

#nullable disable
public class InitGameSplashScreen : MonoBehaviour
{
  public static InitGameSplashScreen Instance;

  private void Start() => this.StartCoroutine(this.InitGame());

  private void SetupDummyCustomer()
  {
    InitGameSplashScreen.InitialiseFlag.FirebaseDone = true;
    InitGameSplashScreen.InitialiseFlag.FirebaseAuthDone = true;
    InitGameSplashScreen.InitialiseFlag.AnimationDone = true;
    JObject parsedResult = JObject.Parse(Resources.Load<TextAsset>("DummyCustomerData").text);
    CustomerDataController.Instance.FillCustomerData(parsedResult);
  }

  public void Awake()
  {
    this.GetComponent<Animation>().Play();
    if ((Object) InitGameSplashScreen.Instance == (Object) null)
    {
      Object.DontDestroyOnLoad((Object) this.transform.gameObject);
      InitGameSplashScreen.Instance = this;
    }
    else
      Object.Destroy((Object) this.transform.gameObject);
  }

  public IEnumerator InitGame()
  {
    while (!InitGameSplashScreen.InitialiseFlag.ATTDone)
      yield return (object) new WaitForSeconds(0.2f);
    this.InitUnityIAP();
    InitGameSplashScreen.InitialiseFlag.FirebaseDone = true;
    SteamAuthenticationController.ValidateUser();
  }

  private async void InitUnityIAP()
  {
    await UnityServices.InitializeAsync(new InitializationOptions().SetEnvironmentName("production"));
  }

  public void SetAnimationDone() => InitGameSplashScreen.InitialiseFlag.AnimationDone = true;

  public static class InitialiseFlag
  {
    public static bool ATTDone;
    public static bool FirebaseDone;
    public static bool FirebaseAuthDone;
    public static bool AnimationDone;

    public static bool InitialisingDone()
    {
      return InitGameSplashScreen.InitialiseFlag.ATTDone && InitGameSplashScreen.InitialiseFlag.FirebaseDone && InitGameSplashScreen.InitialiseFlag.FirebaseAuthDone && InitGameSplashScreen.InitialiseFlag.AnimationDone;
    }
  }
}
