// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Schedule.CompetitionScheduleAggregateRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Schedule;

public class CompetitionScheduleAggregateRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text aggregateScoreText;
  [SerializeField]
  private TMP_Text penaltyScoreText;
  [SerializeField]
  private GameObject aggregateLabelCell;
  [SerializeField]
  private GameObject penaltyLabelCell;

  public void Populate(Fixture fixture)
  {
    FixtureHelper fixtureHelper = FixtureHelperFactory.GetFixtureHelper(fixture);
    this.aggregateLabelCell.SetActive(fixtureHelper.IsSecondLeg);
    this.aggregateScoreText.transform.gameObject.SetActive(fixtureHelper.IsSecondLeg);
    this.penaltyLabelCell.SetActive(fixture.HadPenalties);
    this.penaltyScoreText.transform.gameObject.SetActive(fixture.HadPenalties);
    if (fixtureHelper.IsSecondLeg)
    {
      Fixture2LegHelper fixture2LegHelper = new Fixture2LegHelper(fixture);
      this.aggregateScoreText.SetText("{0} - {1}", (float) fixture2LegHelper.awayInLeg1Aggregate, (float) fixture2LegHelper.homeInLeg1Aggregate);
    }
    if (fixture.HadPenalties)
      this.penaltyScoreText.SetText("{0} - {1}", (float) fixture.homePenalties, (float) fixture.awayPenalties);
    this.gameObject.SetActive(true);
  }
}
