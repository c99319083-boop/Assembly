// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TraitPreviewPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class TraitPreviewPanel : MonoBehaviour
{
  [Header("Info UI")]
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private Image traitIcon;
  [SerializeField]
  private TMP_Text benefitValue;
  [Header("Action UI")]
  [SerializeField]
  private PurchaseButton purchaseButton;
  [SerializeField]
  private GameObject lockedIndicator;
  [SerializeField]
  private GameObject purchasedIndicator;
  [Header("Components")]
  [SerializeField]
  private Animation animations;
  private ManagerTraitData trait;
  private int level;

  private void Awake()
  {
    this.purchaseButton.onClick.AddListener(new UnityAction(this.OnClickPurchaseButton));
  }

  public void Populate(ManagerTraitData trait, int level)
  {
    this.trait = trait;
    this.level = level;
    this.traitIcon.enabled = (Object) trait != (Object) null;
    if ((Object) trait == (Object) null)
    {
      this.PopulateUnknownTrait();
    }
    else
    {
      ManagerTraitLevelData levelData = trait.GetLevelData(level);
      this.title.SetTextTranslated(levelData.Title);
      this.description.SetTextTranslated(levelData.Description);
      this.traitIcon.sprite = trait.Icon;
      this.benefitValue.SetText(trait.GetBenefitText(level));
      bool flag1 = ManagerTraitsController.Instance.TraitIsAvailable(trait, level);
      bool flag2 = ManagerTraitsController.Instance.UserHasTraitAndLevel(trait.TraitId, level);
      this.purchaseButton.Populate(levelData.Cost);
      this.purchaseButton.gameObject.SetActive(flag1 && !flag2);
      this.lockedIndicator.SetActive(!flag1);
      this.purchasedIndicator.SetActive(flag2);
      this.animations.Play();
    }
  }

  private void PopulateUnknownTrait()
  {
    this.title.SetTextTranslated("unknown");
    this.description.SetText("-");
    this.traitIcon.sprite = (Sprite) null;
    this.benefitValue.SetText("-");
    this.purchaseButton.gameObject.SetActive(false);
  }

  private void OnClickPurchaseButton()
  {
    UnlockedManagerTraitData trait;
    int cost = this.trait.GetLevelData(ManagerTraitsController.Instance.TryGetTrait(this.trait.TraitId, out trait) ? trait.NextLevel : 1).Cost;
    if (CustomerDataController.Instance.TraitsBalance >= cost)
    {
      ManagerTraitsController.Instance.TryPurchaseTrait(this.trait, cost);
      this.purchaseButton.gameObject.SetActive(false);
      this.purchasedIndicator.SetActive(true);
    }
    else
      Helpers.ShowToast(Translation.GetText("not-enough-manager-points"));
  }
}
