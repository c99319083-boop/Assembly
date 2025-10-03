// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ObjectivesModalDailyRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.UI;

public class ObjectivesModalDailyRow : ObjectivesModalRow
{
  public override void Populate(ClubObjectivesData datum)
  {
    base.Populate(datum);
    this.UpdateIconAmountText(datum);
  }

  private void UpdateIconAmountText(ClubObjectivesData datum)
  {
    this.iconText.SetText("x{0}", (float) datum.GetRequiredAmount());
    this.iconText.transform.parent.gameObject.SetActive(this.ShouldShowIconAmount(datum));
  }

  private bool ShouldShowIconAmount(ClubObjectivesData datum)
  {
    return datum.SubType != ClubObjectiveSubType.DailyScoutAssignmentContinent;
  }
}
