// Decompiled with JetBrains decompiler
// Type: SaveGame
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class SaveGame : MonoBehaviour
{
  private bool saveWaiting;
  private bool saveBegan;
  private Button saveButton;
  private float cooldown = 5f;
  private float remainingCooldown;
  private bool coolingDown;

  private void Start()
  {
    this.saveButton = this.transform.GetComponent<Button>();
    this.saveButton.onClick.RemoveAllListeners();
    this.saveButton.onClick.AddListener((UnityAction) (() =>
    {
      if (this.coolingDown)
        return;
      Save.SaveData();
      this.remainingCooldown = this.cooldown;
      this.coolingDown = true;
      this.saveButton.interactable = false;
    }));
  }

  private void Update()
  {
    if (!this.coolingDown)
      return;
    if ((double) this.remainingCooldown > 0.0)
    {
      this.remainingCooldown -= Time.deltaTime;
    }
    else
    {
      this.saveButton.interactable = true;
      this.coolingDown = false;
    }
  }
}
