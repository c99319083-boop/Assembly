// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.BalancePanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public abstract class BalancePanel : MonoBehaviour
{
  [SerializeField]
  private ShopProducts.ProductType productType;
  [SerializeField]
  private Animation animations;
  [SerializeField]
  private GameObject purchaseAnimation;
  [SerializeField]
  protected TMP_Text balance;
  [SerializeField]
  protected float animationDuration = 1f;
  protected float animationTimer;
  protected float cachedBalance = -1f;
  protected float targetBalance;
  protected bool isAnimating;

  protected virtual void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickPanel));
  }

  protected virtual void OnEnable()
  {
    ShopController.OnPurchaseProcessed += new Action<string>(this.OnPurchaseProcessed);
    ShopController.OnNonInAppPurchaseProcessed += new Action<string>(this.OnPurchaseProcessed);
  }

  protected virtual void OnDisable()
  {
    ShopController.OnPurchaseProcessed -= new Action<string>(this.OnPurchaseProcessed);
    ShopController.OnNonInAppPurchaseProcessed -= new Action<string>(this.OnPurchaseProcessed);
  }

  protected virtual void Update()
  {
    if (!this.isAnimating)
      return;
    this.animationTimer += Time.deltaTime;
    float t = Mathf.Clamp01(this.animationTimer / this.animationDuration);
    this.SetTextFormatted(Mathf.RoundToInt(Mathf.Lerp(this.cachedBalance, this.targetBalance, t)));
    if ((double) t < 1.0)
      return;
    this.cachedBalance = this.targetBalance;
    this.isAnimating = false;
  }

  private void OnPurchaseProcessed(string productId)
  {
    if (!this.IsValidProductType(ShopProducts.GetProductType(productId)))
      return;
    this.purchaseAnimation.SetActive(true);
  }

  private bool IsValidProductType(ShopProducts.ProductType productType)
  {
    bool flag;
    switch (this.productType)
    {
      case ShopProducts.ProductType.Gold:
      case ShopProducts.ProductType.CashToken:
      case ShopProducts.ProductType.Boosts:
        flag = productType == this.productType || productType == ShopProducts.ProductType.Bundle || productType == ShopProducts.ProductType.GiveawayRedeemAll;
        break;
      default:
        flag = productType == this.productType;
        break;
    }
    return flag;
  }

  protected abstract void OnClickPanel();

  protected void SetText(string format, int value)
  {
    this.animations.Play();
    this.balance.SetText(format, (float) value);
  }

  protected void SetText(string format, int value1, int value2)
  {
    this.animations.Play();
    this.balance.SetText(format, (float) value1, (float) value2);
  }

  protected void SetText(string text)
  {
    this.animations.Play();
    this.balance.SetText(text);
  }

  protected abstract void SetTextFormatted(int value);

  protected abstract void OnBalanceChanged();

  protected void SetValues(float latestBalance)
  {
    if ((double) this.cachedBalance < 0.0)
    {
      this.cachedBalance = latestBalance;
      this.targetBalance = latestBalance;
      this.SetTextFormatted((int) latestBalance);
    }
    else
    {
      if ((double) latestBalance == (double) this.targetBalance)
        return;
      this.cachedBalance = this.isAnimating ? (float) Mathf.RoundToInt(Mathf.Lerp(this.cachedBalance, this.targetBalance, this.animationTimer / this.animationDuration)) : this.targetBalance;
      this.targetBalance = latestBalance;
      this.animationTimer = 0.0f;
      this.isAnimating = true;
    }
  }
}
