// Decompiled with JetBrains decompiler
// Type: DataPackListFetchAll
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Threading.Tasks;

#nullable disable
public class DataPackListFetchAll : DataPackListFetch
{
  protected override async void GetResults() => await this.GetNamePackList();

  private async Task GetNamePackList()
  {
    DataPackListFetchAll packListFetchAll = this;
    await AjaxRequest.SimplePost(new Dictionary<string, object>()
    {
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
        (object) packListFetchAll.paginationStart
      }
    }, new AjaxRequestUnityWebRequestCallback(((DataPackListFetch) packListFetchAll).HandleGetCallback), AjaxRequest.DataTitles.datapacksRetrieve);
  }
}
