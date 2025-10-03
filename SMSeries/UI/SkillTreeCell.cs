// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SkillTreeCell
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class SkillTreeCell : MonoBehaviour
{
  public Action<ManagerTraitData, int> OnCellSelected;
  [Header("Trait Values")]
  [SerializeField]
  private TraitId traitType;
  [SerializeField]
  [Range(1f, 10f)]
  private int level;
  [Header("Components")]
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  private Toggle toggle;
  [Header("Trait State Panels")]
  [SerializeField]
  private Transform traitPanel;
  [SerializeField]
  private GameObject availablePanel;
  [SerializeField]
  private GameObject lockedPanel;
  [SerializeField]
  private GameObject unlockedPanel;
  [Header("Icons")]
  [SerializeField]
  private List<Image> traitIcons;
  private ManagerTraitData trait;
  [Header("Animation")]
  [SerializeField]
  private Animation animations;
  [SerializeField]
  private AnimationClip purchaseAnimation;

  public TraitId TraitId => this.traitType;

  public int Level => this.level;

  private void Awake()
  {
    EventManager.Instance.Subscribe<OnMangerTraitPurchasedEvent>(new Action<OnMangerTraitPurchasedEvent>(this.OnMangerTraitPurchased));
    this.toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnClickCell));
  }

  private void OnDestroy()
  {
    EventManager.Instance.Unsubscribe<OnMangerTraitPurchasedEvent>(new Action<OnMangerTraitPurchasedEvent>(this.OnMangerTraitPurchased));
  }

  private void OnEnable()
  {
    if (!this.toggle.isOn)
      return;
    this.OnClickCell(true);
  }

  private void OnMangerTraitPurchased(OnMangerTraitPurchasedEvent eventArgs)
  {
    if ((UnityEngine.Object) this.trait == (UnityEngine.Object) null || eventArgs.ManagerTrait.TraitId != this.trait.TraitId || eventArgs.Level != this.Level)
      return;
    this.animations.Play(this.purchaseAnimation.name);
  }

  public void Populate(ManagerTraitData trait, int level)
  {
    this.trait = trait;
    for (int index = 0; index < this.traitIcons.Count; ++index)
      this.traitIcons[index].sprite = trait.Icon;
    this.canvasGroup.alpha = 1f;
    bool flag1 = ManagerTraitsController.Instance.TraitIsAvailable(trait, level);
    bool flag2 = ManagerTraitsController.Instance.UserHasTraitAndLevel(trait.TraitId, level);
    this.availablePanel.SetActive(flag1 && !flag2);
    this.lockedPanel.SetActive(!flag1);
    this.unlockedPanel.SetActive(flag1 & flag2);
    if (this.Level <= 1 || ManagerTraitsController.Instance.UserHasTrait(trait.TraitId))
      return;
    this.availablePanel.SetActive(false);
    this.lockedPanel.SetActive(true);
  }

  public void Select() => this.toggle.isOn = true;

  public void SetLocked()
  {
    this.availablePanel.SetActive(false);
    this.lockedPanel.SetActive(true);
    this.unlockedPanel.SetActive(false);
  }

  public void ResetForAnimation() => this.traitPanel.localScale = (Vector3) Vector2.zero;

  public void PlayAnimation() => this.animations.Play();

  public void Disable() => this.canvasGroup.alpha = 0.0f;

  private void OnClickCell(bool enable)
  {
    if (!enable)
      return;
    Action<ManagerTraitData, int> onCellSelected = this.OnCellSelected;
    if (onCellSelected == null)
      return;
    onCellSelected(this.trait, this.level);
  }
}
