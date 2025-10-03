// Decompiled with JetBrains decompiler
// Type: DataPackModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class DataPackModal : MonoBehaviour
{
  [SerializeField]
  private Button createPackButton;
  [SerializeField]
  private Button defaultPackBtn;
  [SerializeField]
  private TMP_Text dataPackDisclaimerText;
  [Header("Pagination Bars")]
  [SerializeField]
  private Pagination paginationAll;
  [SerializeField]
  private Pagination paginationSearch;
  [Header("Search Data Pack Panel")]
  [SerializeField]
  private TMP_InputField searchBar;
  [SerializeField]
  private Button searchBtn;
  [SerializeField]
  private Button resetSearchBtn;
  private DataPackListFetchAll dataPacksFetchAll;
  private DataPackListFetchSearch dataPacksFetchSearch;

  private void Awake()
  {
    AnalyticsController.LogEvent("visitDataPack");
    this.dataPacksFetchAll = this.GetComponent<DataPackListFetchAll>();
    this.dataPacksFetchSearch = this.GetComponent<DataPackListFetchSearch>();
    this.InitUI();
  }

  public void DrawDataPackModal(bool isClosable)
  {
    this.MakeDataPackModalUncloseable(!isClosable);
    this.dataPacksFetchAll.InitGetResults();
  }

  private void InitUI()
  {
    this.DrawDefaultDataPackButton();
    this.DrawCreateDataPackButton();
    this.DrawDataPackDisclaimerText();
    this.DrawSearchBar();
  }

  private void MakeDataPackModalUncloseable(bool isUnclosable)
  {
    this.transform.Find("Container/TopPanel/CloseBtn").gameObject.SetActive(!isUnclosable);
  }

  private void DrawSearchBar()
  {
    this.searchBar.onValueChanged.AddListener(new UnityAction<string>(this.SearchOnChanged));
    this.searchBtn.onClick.AddListener(new UnityAction(this.SearchOnClick));
    this.resetSearchBtn.onClick.AddListener(new UnityAction(this.ClearSearchAndDisplayTopPacks));
  }

  private void CreateDataPackOnClick()
  {
    ModalController.Instance().ShowCreateDataPackModal().OnCreateDataPackSuccess += new System.Action(((DataPackListFetch) this.dataPacksFetchAll).InitGetResults);
  }

  private void SearchOnChanged(string textValue)
  {
    this.searchBtn.interactable = textValue.Length >= 4;
  }

  private void SearchOnClick()
  {
    this.dataPacksFetchSearch.SetSearchText(this.searchBar.GetComponent<TMP_InputField>().text);
    this.dataPacksFetchSearch.InitGetResults();
    this.paginationAll.gameObject.SetActive(false);
    this.paginationSearch.gameObject.SetActive(true);
  }

  private void ClearSearchAndDisplayTopPacks()
  {
    if (!(this.searchBar.text != string.Empty))
      return;
    this.searchBar.text = string.Empty;
    this.dataPacksFetchAll.InitGetResults();
    this.paginationAll.gameObject.SetActive(true);
    this.paginationSearch.gameObject.SetActive(false);
  }

  private void DrawDefaultDataPackButton()
  {
    this.defaultPackBtn.GetComponentInChildren<TMP_Text>().text = Translation.GetText("defaultpack");
    this.defaultPackBtn.onClick.AddListener(new UnityAction(DataPackController.instance.SetPackToDefaultPack));
  }

  private void DrawCreateDataPackButton()
  {
    this.createPackButton.GetComponentInChildren<TMP_Text>().text = Translation.TemplateReplace(Translation.GetText("create-datapack"), new Dictionary<string, string>()
    {
      {
        "Data Pack",
        Translation.GetText("datapack")
      }
    });
    this.createPackButton.onClick.AddListener(new UnityAction(this.CreateDataPackOnClick));
  }

  private void DrawDataPackDisclaimerText()
  {
    this.dataPackDisclaimerText.text = Translation.TemplateReplace(Translation.GetText("data-pack-info2"), new Dictionary<string, string>()
    {
      {
        "Data Pack",
        Translation.GetText("datapack")
      },
      {
        "Soccer Manager",
        "Soccer Manager"
      }
    });
    this.dataPackDisclaimerText.text += "\n";
    this.dataPackDisclaimerText.text += Translation.TemplateReplace(Translation.GetText("data-pack-info3"), new Dictionary<string, string>()
    {
      {
        "Data Pack",
        Translation.GetText("datapack")
      }
    });
  }
}
