// Decompiled with JetBrains decompiler
// Type: ChangeScreenMatchPreviewCommand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ChangeScreenMatchPreviewCommand : ChangeScreenCommand
{
  public override int ScreenID { get; } = 34;

  public int[] HomeLineup { get; }

  public int[] AwayLineup { get; }

  public ChangeScreenMatchPreviewCommand()
  {
    this.HomeLineup = Game.instance.g_tm[0].lineup;
    this.AwayLineup = Game.instance.g_tm[1].lineup;
  }

  public override void Execute() => UI.GetInstance().ChangeScreen(this.ScreenID);
}
