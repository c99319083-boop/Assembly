// Decompiled with JetBrains decompiler
// Type: PlayerProfileAttriutesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
public class PlayerProfileAttriutesScreen : MonoBehaviour
{
  [Header("Overall Rating")]
  [SerializeField]
  private RatingIcon overallRating;
  [SerializeField]
  private ProgressionBar overallRatingProgress;
  [Header("Overall Potential")]
  [SerializeField]
  private GameObject potentialPanel;
  [SerializeField]
  private PlayerPotential potential;
  [SerializeField]
  private TMP_Text developingText;
  private AttrOpts opts = new AttrOpts();
  private PlayerData playerData;
  private PlayerAttributes attributes;

  public void DrawAttributesTab(PlayerData data)
  {
    this.playerData = data;
    this.opts.SetDefaultAttrOpts();
    this.attributes = Attribs.GetAttributesForDisplay(this.playerData, this.opts);
    this.DrawTopPanel();
    this.DrawTechnicalAttributes();
    this.DrawPhysicalAttributes();
    this.DrawMentalAttributes();
  }

  private void DrawTopPanel()
  {
    this.DrawCurrentRating();
    if ((int) this.playerData.ClubId == (int) Game.GetCurrentUserClubID())
    {
      this.potential.Populate(this.playerData);
      this.potentialPanel.gameObject.SetActive(true);
      this.developingText.text = this.playerData.RatingState.GetTranslation();
    }
    else
      this.potentialPanel.gameObject.SetActive(false);
  }

  private void DrawCurrentRating()
  {
    this.overallRating.Populate((float) this.playerData.DisplayRating);
    this.overallRatingProgress.Populate(0.0f, (float) (this.playerData.DisplayRatingPrecise - Math.Truncate(this.playerData.DisplayRatingPrecise)), 1f);
  }

  private void DrawTechnicalAttributes()
  {
    Dictionary<int, KeyValuePair<string, float>> data = new Dictionary<int, KeyValuePair<string, float>>();
    foreach (int index in AttributesFunctions.GetTechnicalAttributesDisplayOrder(this.attributes.isKeeper))
    {
      if ((double) this.attributes.attrsDisplay[index] != 0.0)
        data.Add(index, new KeyValuePair<string, float>(Attribs.attributeIdToFullName(index, this.attributes.isKeeper), this.attributes.attrsDisplay[index]));
    }
    this.DrawAttributeRows(this.transform.Find("Attributes/Technical/AttributeGrid"), data);
  }

  private void DrawPhysicalAttributes()
  {
    Dictionary<int, KeyValuePair<string, float>> data = new Dictionary<int, KeyValuePair<string, float>>();
    foreach (int index in AttributesFunctions.GetPhysicalAttributesDisplayOrder(this.attributes.isKeeper))
    {
      if ((double) this.attributes.attrsDisplay[index] != 0.0)
        data.Add(index, new KeyValuePair<string, float>(Attribs.attributeIdToFullName(index, this.attributes.isKeeper), this.attributes.attrsDisplay[index]));
    }
    this.DrawAttributeRows(this.transform.Find("Attributes/Physical/AttributeGrid"), data);
  }

  private void DrawMentalAttributes()
  {
    Dictionary<int, KeyValuePair<string, float>> data = new Dictionary<int, KeyValuePair<string, float>>();
    foreach (int index in AttributesFunctions.GetMentalAttributesDisplayOrder(this.attributes.isKeeper))
    {
      if ((double) this.attributes.attrsDisplay[index] != 0.0)
        data.Add(index, new KeyValuePair<string, float>(Attribs.attributeIdToFullName(index, this.attributes.isKeeper), this.attributes.attrsDisplay[index]));
    }
    this.DrawAttributeRows(this.transform.Find("Attributes/Mental/AttributeGrid"), data);
  }

  private void DrawAttributeRows(Transform panel, Dictionary<int, KeyValuePair<string, float>> data)
  {
    int index = 0;
    foreach (KeyValuePair<string, float> data1 in data.Values)
    {
      this.DrawRow(panel.GetChild(index), data1);
      ++index;
    }
    this.DisableUnusedRows(panel, index);
  }

  private void DrawRow(Transform row, KeyValuePair<string, float> data)
  {
    row.Find("Cell0/Text").GetComponent<TextMeshProUGUI>().text = data.Key;
    row.Find("Cell1/Image/PlayerProfileAtribute/PlayerRating").GetComponent<RatingIcon>().Populate((float) (int) data.Value);
    row.Find("Cell1/Image/PlayerProfileAtribute/ProgressBarCircle").GetComponent<ProgressionBar>().Populate(0.0f, data.Value, 100f);
  }

  private void DisableUnusedRows(Transform panel, int index)
  {
    int childCount = panel.childCount;
    for (int index1 = index; index1 < childCount; ++index1)
      panel.GetChild(index1).gameObject.SetActive(false);
  }
}
