// Decompiled with JetBrains decompiler
// Type: DataPackListFetch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using SMSeries.UI;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

#nullable disable
public abstract class DataPackListFetch : MonoBehaviour
{
  protected const int MaxFetchFails = 3;
  [SerializeField]
  private DataPackListPanel dataPackListPanel;
  [SerializeField]
  private Pagination pagination;
  [SerializeField]
  protected DataPackFailPanel failPanel;
  protected int numFetchFails;
  protected int paginationStart;
  private bool resetPagination;

  private void OnEnable()
  {
    this.pagination.OnPageChanged += new Action<int, int>(this.OnPageChanged);
  }

  private void OnDisable()
  {
    this.pagination.OnPageChanged -= new Action<int, int>(this.OnPageChanged);
  }

  protected abstract void GetResults();

  public void InitGetResults()
  {
    this.resetPagination = true;
    this.paginationStart = 0;
    global::UI.GetInstance().ShowGenericLoading();
    this.GetResults();
  }

  protected void HandleGetCallback(UnityWebRequest response)
  {
    global::UI.GetInstance().HideGenericLoading();
    this.ShowHidePaginationSpinner(false);
    if (response.result == UnityWebRequest.Result.Success)
      this.HandleSuccessfulResponse(response.downloadHandler.text);
    else
      this.HandleBadResponse();
  }

  protected void HandleSuccessfulResponse(string jsonString)
  {
    JObject jobject = JObject.Parse(jsonString);
    JArray jsonArray = JArray.Parse(jobject["datapacks"].ToString());
    if (this.resetPagination)
    {
      this.pagination.Populate(int.Parse(jobject["total"].ToString()), 20);
      this.resetPagination = false;
    }
    this.dataPackListPanel.DrawDataPackList(jsonArray);
    this.ShowHideFailPanel(false);
  }

  private void HandleBadResponse()
  {
    this.ShowHideFailPanel(true);
    if (this.numFetchFails++ < 3)
      this.failPanel.ShowPackListRetryPanel(new UnityAction(this.RetryGet));
    else
      this.failPanel.ShowDefaultPackFallbackPanel();
  }

  protected void ShowHideFailPanel(bool show)
  {
    this.dataPackListPanel.SetActive(!show);
    this.failPanel.SetActive(show);
  }

  private void RetryGet()
  {
    this.ShowHideFailPanel(false);
    this.GetResults();
  }

  private void OnPageChanged(int startIndex, int endIndex)
  {
    this.paginationStart = startIndex;
    this.ShowHidePaginationSpinner(true);
    this.GetResults();
  }

  private void ShowHidePaginationSpinner(bool show)
  {
    this.pagination.transform.Find("spinner").gameObject.SetActive(show);
    this.pagination.transform.Find("Text").gameObject.SetActive(!show);
  }
}
