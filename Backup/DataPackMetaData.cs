// Decompiled with JetBrains decompiler
// Type: DataPackMetaData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class DataPackMetaData
{
  public int DataPackID { get; set; }

  public string DataPackURL { get; set; }

  public string DataPackName { get; set; }

  public int Rating { get; set; }

  public DataPackMetaData(Dictionary<string, object> dataItem)
  {
    this.DataPackID = Convert.ToInt32(dataItem["FootballDatapacksID"]);
    this.DataPackURL = dataItem["DatapackURL"].ToString();
    this.DataPackName = dataItem["DatapackName"].ToString();
    this.Rating = Convert.ToInt32(dataItem[nameof (Rating)]);
  }
}
