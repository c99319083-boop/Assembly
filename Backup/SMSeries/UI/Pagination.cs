// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Pagination
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class Pagination : MonoBehaviour
{
  [SerializeField]
  private Button previousPageButton;
  [SerializeField]
  private Button nextPageButton;
  [SerializeField]
  private TMP_Text currentPageText;
  private int numberOfPages;
  private int maxItemsPerPage;
  private int currentPage;

  public Action<int, int> OnPageChanged { get; set; }

  public void Populate(int itemCount, int maxItemsPerPage)
  {
    this.currentPage = 0;
    this.maxItemsPerPage = maxItemsPerPage;
    this.numberOfPages = (int) Math.Ceiling((double) itemCount / (double) maxItemsPerPage);
    this.SetText();
    this.SetInteractableState();
  }

  public void PagePrevious()
  {
    --this.currentPage;
    this.ChangePage();
  }

  public void PageNext()
  {
    ++this.currentPage;
    this.ChangePage();
  }

  private void ChangePage()
  {
    int num1 = this.currentPage * this.maxItemsPerPage;
    int num2 = this.maxItemsPerPage * (this.currentPage + 1);
    Action<int, int> onPageChanged = this.OnPageChanged;
    if (onPageChanged != null)
      onPageChanged(num1, num2);
    this.SetInteractableState();
    this.SetText();
  }

  private void SetText()
  {
    if (this.numberOfPages > 0)
      this.currentPageText.text = $"{this.currentPage + 1}/{this.numberOfPages}";
    else
      this.currentPageText.text = "-";
  }

  private void SetInteractableState()
  {
    this.previousPageButton.interactable = this.currentPage > 0;
    this.nextPageButton.interactable = this.currentPage < this.numberOfPages - 1;
  }
}
