// Decompiled with JetBrains decompiler
// Type: InternalAdModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public abstract class InternalAdModal : MonoBehaviour
{
  [SerializeField]
  private int ModalCooldownDuration = 5;
  [SerializeField]
  protected Button closeButton;
  [SerializeField]
  protected TMP_Text closeText;

  protected virtual void Awake() => this.StartCoroutine(this.CloseAdCooldown());

  private IEnumerator CloseAdCooldown()
  {
    this.closeButton.gameObject.SetActive(false);
    for (int i = this.ModalCooldownDuration; i > 0; --i)
    {
      this.closeText.SetText("{0}", (float) i);
      yield return (object) new WaitForSeconds(1f);
    }
    this.closeText.SetText(string.Empty);
    this.closeButton.gameObject.SetActive(true);
  }
}
