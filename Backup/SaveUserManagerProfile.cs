// Decompiled with JetBrains decompiler
// Type: SaveUserManagerProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
internal class SaveUserManagerProfile
{
  private Coroutine currentCoroutine;
  private int numberOfCalls;

  internal void TriggerOnce()
  {
    if (this.currentCoroutine == null)
      this.currentCoroutine = CustomerDataController.Instance.StartCoroutine(this.TriggerOnceCoroutine());
    ++this.numberOfCalls;
  }

  private IEnumerator TriggerOnceCoroutine()
  {
    yield return (object) 0;
    CustomerDataController.Instance.SaveUserManagerProfile(new AjaxRequestUnityWebRequestCallback(CustomerDataController.Instance.SaveUserDataCallback));
    this.Reset();
  }

  private void Reset()
  {
    this.currentCoroutine = (Coroutine) null;
    this.numberOfCalls = 0;
  }
}
