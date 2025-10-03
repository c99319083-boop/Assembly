// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.NewsFeed.NewsFeedDataEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Publishing.NewsFeed;

public class NewsFeedDataEntry
{
  public long Date { get; set; }

  public string Title { get; set; }

  public string ImageURL { get; set; }

  public string LinkURL { get; set; }

  public int BoxType { get; set; }

  public string Category { get; set; }
}
