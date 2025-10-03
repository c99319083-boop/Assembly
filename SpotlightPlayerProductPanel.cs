// Decompiled with JetBrains decompiler
// Type: SpotlightPlayerProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class SpotlightPlayerProductPanel : MonoBehaviour
{
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private TMP_Text defaultPrice;
  [SerializeField]
  private TMP_Text spotlightPrice;
  [Header("Confirm Panel")]
  [SerializeField]
  private TMP_Text confirmText;
  [SerializeField]
  private Button confirmButton;
  [SerializeField]
  private Button closeButton;
  private Animator animator;
  private Toggle toggle;
  private PlayerData playerData;
  private SpotlightController.PlayerSignType signType;

  private void Awake()
  {
    this.animator = this.GetComponent<Animator>();
    this.toggle = this.GetComponent<Toggle>();
    this.toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleConfirmPanel));
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnConfirmPurchase));
    this.closeButton.onClick.AddListener(new UnityAction(this.OnCloseConfirmPanel));
  }

  private void OnDisable() => this.toggle.isOn = false;

  public void Populate(PlayerData playerData, SpotlightController.PlayerSignType signType)
  {
    this.playerData = playerData;
    this.signType = signType;
    this.defaultPrice.SetText(string.Format("{0:#,###0}", (object) Player.GetCreditPlayerValue(playerData.ValueForShop)));
    this.spotlightPrice.SetText(string.Format("{0:#,###0}", (object) Player.GetCreditPlayerValueSpotlight(playerData.ValueForShop)));
    this.confirmText.SetText(playerData.ShortName);
    this.playerCard.Populate(playerData);
  }

  private void OnConfirmPurchase()
  {
    SpotlightController.Instance.SignPlayer(this.playerData, this.signType, true);
  }

  private void OnCloseConfirmPanel() => this.toggle.isOn = false;

  private void OnToggleConfirmPanel(bool enable) => this.animator.SetBool("IsOpen", enable);
}
