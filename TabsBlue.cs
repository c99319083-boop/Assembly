// Decompiled with JetBrains decompiler
// Type: TabsBlue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class TabsBlue : MonoBehaviour
{
  public Color tabSelectedColour;
  public Color unSelectedColour;
  public Color textSelectedColour;
  public Color textunSelectedColour;
  public bool useDefaultSelectedTextCol = true;
  public bool useDefaultUnSelectedTextCol = true;
  public Image getActiveImage;
  public Image getInactiveImage;
  public List<GameObject> tabs = new List<GameObject>();
  public GameObject defaultTab;

  public void SetToDefaultTab() => this.TabSelected(this.defaultTab);

  public void SetTabSelectedTextColour(GameObject tab)
  {
    if (this.useDefaultSelectedTextCol)
      this.SetTabTextColour(tab, Helpers.HexToColour("ACD2F8"));
    else
      this.SetTabTextColour(tab, this.textSelectedColour);
  }

  public void SetTabUnselectedTextColour(GameObject tab)
  {
    if (this.useDefaultSelectedTextCol)
      this.SetTabTextColour(tab, (Color) new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte) 100));
    else
      this.SetTabTextColour(tab, this.textunSelectedColour);
  }

  public void SetTabTextColour(GameObject tab, Color colour)
  {
    foreach (Transform transform in tab.transform)
    {
      if (!(transform.name == "IGNORE"))
      {
        if ((Object) transform.GetComponent<TextMeshProUGUI>() != (Object) null)
          transform.GetComponent<TextMeshProUGUI>().color = colour;
        if ((Object) transform.GetComponent<TextMeshProUGUI>() != (Object) null)
          transform.GetComponent<TextMeshProUGUI>().color = colour;
      }
    }
  }

  public void TabSelected(GameObject tabPressed)
  {
    for (int index = 0; index < this.tabs.Count; ++index)
    {
      if ((Object) this.tabs[index] == (Object) tabPressed)
      {
        if ((bool) (Object) this.tabs[index].GetComponent<Image>())
          this.tabs[index].GetComponent<Image>().color = this.tabSelectedColour;
        this.SetTabSelectedTextColour(this.tabs[index]);
      }
      else
      {
        if ((bool) (Object) this.tabs[index].GetComponent<Image>())
          this.tabs[index].GetComponent<Image>().color = this.unSelectedColour;
        this.SetTabUnselectedTextColour(this.tabs[index]);
      }
    }
  }

  public void TabSelectedIndex(int tabIndex)
  {
    GameObject tab = this.tabs[tabIndex];
    for (int index = 0; index < this.tabs.Count; ++index)
    {
      if ((Object) this.tabs[index] == (Object) tab)
      {
        this.tabs[index].GetComponent<Image>().color = this.tabSelectedColour;
        this.SetTabSelectedTextColour(this.tabs[index]);
      }
      else
      {
        this.tabs[index].GetComponent<Image>().color = this.unSelectedColour;
        this.SetTabUnselectedTextColour(this.tabs[index]);
      }
    }
  }

  public void SelectTab(GameObject tab)
  {
    if ((bool) (Object) tab.GetComponent<Image>())
      tab.GetComponent<Image>().color = this.tabSelectedColour;
    this.SetTabSelectedTextColour(tab);
  }

  public void UnselectTab(GameObject tab)
  {
    if ((bool) (Object) tab.GetComponent<Image>())
      tab.GetComponent<Image>().color = this.unSelectedColour;
    this.SetTabUnselectedTextColour(tab);
  }

  public void SetTabStatus(GameObject tab, bool isSelected)
  {
    if (isSelected)
      this.SelectTab(tab);
    else
      this.UnselectTab(tab);
  }

  public void AddTab(GameObject toAdd)
  {
    if (this.tabs.Contains(toAdd))
      return;
    this.tabs.Add(toAdd);
  }

  public void RemoveTab(GameObject toRemove)
  {
    if (!this.tabs.Contains(toRemove))
      return;
    this.tabs.Remove(toRemove);
  }
}
