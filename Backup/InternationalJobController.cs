// Decompiled with JetBrains decompiler
// Type: InternationalJobController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class InternationalJobController : MonoBehaviour
{
  public static System.Action OnTakeInternationalJob;

  public static bool DisableUserSacking { get; set; }

  public static void TakeInternationalJob()
  {
    System.Action internationalJob = InternationalJobController.OnTakeInternationalJob;
    if (internationalJob == null)
      return;
    internationalJob();
  }

  public void TakeInternationalJob(CountryAssociationID associationId)
  {
    InternationalController.Instance.UserTakeInternationalJob(associationId);
    InternationalJobController.TakeInternationalJob();
    Messages.DeleteByTemplateID(MessageId.IntManagementJobOffers);
    UI.SwitchMode(GameMode.International);
    Save.SaveData();
  }
}
