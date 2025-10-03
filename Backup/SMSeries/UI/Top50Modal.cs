// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Top50Modal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class Top50Modal : MonoBehaviour
{
  [SerializeField]
  private GameObject helperRow;
  private AwardsContainerList AwardsList;
  private AwardType awardType;
  private string seasonID;

  public void Populate(AwardType type)
  {
    this.awardType = type;
    this.seasonID = Game.instance.g_season.SeasonID;
    this.GetAwardsList();
    this.PopulatePlayerRows();
  }

  private void GetAwardsList()
  {
    if (this.awardType == AwardType.Goal50)
    {
      this.AwardsList = App.instance.Goal50Awards(this.seasonID);
      if (this.AwardsList.List.Count == 0)
        this.AwardsList = App.instance.Goal50Awards(Season.GetPreviousSeasonID(this.seasonID));
    }
    else
    {
      this.AwardsList = App.instance.NxGnU19Awards(this.seasonID);
      if (this.AwardsList.List.Count == 0)
        this.AwardsList = App.instance.NxGnU19Awards(Season.GetPreviousSeasonID(this.seasonID));
    }
    if (this.AwardsList.List.Count <= 50)
      return;
    this.AwardsList.List.RemoveRange(49, this.AwardsList.List.Count - 50);
  }

  private void PopulatePlayerRows()
  {
    for (int index = 0; index < this.AwardsList.List.Count; ++index)
      Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent).GetComponent<Top50PlayerRow>().Populate(index + 1, this.AwardsList.List[index]);
    this.helperRow.SetActive(false);
  }
}
