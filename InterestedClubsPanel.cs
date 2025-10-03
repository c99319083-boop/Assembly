// Decompiled with JetBrains decompiler
// Type: InterestedClubsPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class InterestedClubsPanel : MonoBehaviour
{
  private const int MaxRows = 6;
  private Transform rowPanel;
  private List<Club> interestedClubs = new List<Club>();

  public void SetupPanel(List<Club> clubs)
  {
    this.rowPanel = this.transform.Find("RowPanel");
    this.CreateInterestedClubsList(clubs);
    this.DrawClubRows();
  }

  private void CreateInterestedClubsList(List<Club> clubs)
  {
    for (int index = 0; index < clubs.Count; ++index)
    {
      if (!this.interestedClubs.Contains(clubs[index]))
        this.interestedClubs.Add(clubs[index]);
    }
  }

  private void DrawClubRows()
  {
    this.ClearRows();
    for (int index = 0; index < this.interestedClubs.Count; ++index)
    {
      if (index < 6)
        this.DrawRow(this.interestedClubs[index], this.rowPanel.transform.Find("ClubRow" + index.ToString()));
    }
  }

  private void ClearRows()
  {
    for (int index = 0; index < this.rowPanel.childCount; ++index)
      this.rowPanel.transform.Find("ClubRow" + index.ToString()).gameObject.SetActive(false);
  }

  private void DrawRow(Club club, Transform row)
  {
    row.gameObject.SetActive(true);
    ImageController.GetInstance().LoadImage((int) club.ID, row.transform.Find("Badge").GetComponent<Image>(), ImageType.Club);
    row.transform.Find("Name").GetComponent<TextMeshProUGUI>().text = club.GetName();
  }
}
