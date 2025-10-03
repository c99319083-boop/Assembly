// Decompiled with JetBrains decompiler
// Type: DataPackListFetchSearch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

#nullable disable
public class DataPackListFetchSearch : DataPackListFetch
{
  private string searchText;

  protected override async void GetResults() => await this.Search();

  public void SetSearchText(string searchText) => this.searchText = searchText;

  private async Task Search()
  {
    DataPackListFetchSearch packListFetchSearch = this;
    if (packListFetchSearch.searchText.Length >= 4)
      await AjaxRequest.SimplePost(new Dictionary<string, object>()
      {
        {
          "search",
          (object) packListFetchSearch.searchText
        },
        {
          "limit",
          (object) 20
        },
        {
          "orderby",
          (object) "desc"
        },
        {
          "userid",
          (object) DataPackController.instance.DataPackUserId
        },
        {
          "start",
          (object) packListFetchSearch.paginationStart
        }
      }, new AjaxRequestUnityWebRequestCallback(((DataPackListFetch) packListFetchSearch).HandleGetCallback), AjaxRequest.DataTitles.datapacksSearch);
    else
      Helpers.ShowToast(Regex.Replace(Translation.GetText("enter-valid-name"), "\\{3\\}", (byte) 4.ToString()));
  }
}
