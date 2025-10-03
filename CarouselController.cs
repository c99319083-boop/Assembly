// Decompiled with JetBrains decompiler
// Type: CarouselController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class CarouselController : MonoBehaviour
{
  [SerializeField]
  private Transform unitContainer;
  [SerializeField]
  private Transform units;
  [SerializeField]
  private Transform dots;
  [SerializeField]
  private GameObject dotPrefab;
  private ScrollSnapRect scrollSnapper;
  private bool markedDirty;
  private int displayInterval;
  [Header("Buttons")]
  [SerializeField]
  private Button previousButton;
  [SerializeField]
  private Button nextButton;

  private void Awake()
  {
    this.previousButton.onClick.AddListener(new UnityAction(this.OnClickPreviousButton));
    this.nextButton.onClick.AddListener(new UnityAction(this.OnClickNextButton));
  }

  private void OnEnable()
  {
    if (!this.markedDirty)
      return;
    this.Populate(this.displayInterval);
    this.markedDirty = false;
  }

  private void OnClickPreviousButton() => this.scrollSnapper.PreviousScreen();

  private void OnClickNextButton() => this.scrollSnapper.NextScreen();

  public void Populate(int displayInterval)
  {
    this.displayInterval = displayInterval;
    if (this.gameObject.activeInHierarchy)
      this.StartCoroutine(this.CalculateCarouselSize());
    else
      this.markedDirty = true;
    this.dots.DestroyAllChildren();
    if (this.units.childCount > 1)
    {
      this.scrollSnapper = this.unitContainer.GetOrAddComponent<ScrollSnapRect>();
      this.scrollSnapper.Setup(this.dots, displayInterval);
      for (int index = 0; index < this.units.childCount; ++index)
        Object.Instantiate<GameObject>(this.dotPrefab, this.dots);
      if (this.gameObject.activeInHierarchy)
        this.scrollSnapper.Init();
    }
    this.unitContainer.GetComponent<ScrollRect>().enabled = this.units.childCount > 1;
    this.previousButton.gameObject.SetActive(this.units.childCount > 1);
    this.nextButton.gameObject.SetActive(this.units.childCount > 1);
  }

  private IEnumerator CalculateCarouselSize()
  {
    CarouselController carouselController = this;
    yield return (object) new WaitForEndOfFrame();
    foreach (Transform unit in carouselController.units)
    {
      LayoutElement layoutElement;
      if (!unit.TryGetComponent<LayoutElement>(out layoutElement))
        layoutElement = unit.gameObject.AddComponent<LayoutElement>();
      layoutElement.preferredWidth = carouselController.transform.GetComponent<RectTransform>().rect.width;
      layoutElement.enabled = false;
      yield return (object) new WaitForEndOfFrame();
      layoutElement.enabled = true;
      layoutElement = (LayoutElement) null;
    }
  }
}
