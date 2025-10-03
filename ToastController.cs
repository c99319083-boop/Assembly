// Decompiled with JetBrains decompiler
// Type: ToastController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class ToastController : MonoBehaviour
{
  [SerializeField]
  private Toast toast;
  [SerializeField]
  private SaveToast saveToast;

  public static ToastController Instance { get; private set; }

  private void Awake()
  {
    if ((Object) ToastController.Instance == (Object) null)
    {
      ToastController.Instance = this;
      Object.DontDestroyOnLoad((Object) this.gameObject);
    }
    else
      Object.Destroy((Object) this.gameObject);
  }

  public void ShowToast(string text) => this.toast.ShowToast(text);

  public void ShowSaveToast(string translationKey) => this.saveToast.ShowSaveToast(translationKey);

  public void ShowSaveToastDone() => this.saveToast.ShowSaveToastDone();

  public void ShowSaveToastFailed() => this.saveToast.ShowSaveToastFailed();
}
