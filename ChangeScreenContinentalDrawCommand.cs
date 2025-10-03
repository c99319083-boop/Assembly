// Decompiled with JetBrains decompiler
// Type: ChangeScreenContinentalDrawCommand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen;

#nullable disable
public class ChangeScreenContinentalDrawCommand : ChangeScreenCommand
{
  public override int ScreenID { get; } = 36;

  public Competition ContinentalComp { get; }

  public ChangeScreenContinentalDrawCommand(Competition continentalComp)
  {
    this.ContinentalComp = continentalComp;
  }

  public override void Execute()
  {
    global::UI.GetInstance().ChangeScreen(this.ScreenID, (object) new CompetitionScreenAutoSelectData(this.ContinentalComp.ID, false));
  }
}
