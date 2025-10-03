// Decompiled with JetBrains decompiler
// Type: ChangeScreenCupDrawCommand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ChangeScreenCupDrawCommand : ChangeScreenCommand
{
  public override int ScreenID { get; } = 36;

  public Cup Cup { get; }

  public ChangeScreenCupDrawCommand(Cup cup) => this.Cup = cup;

  public override void Execute() => UI.GetInstance().ChangeScreen(this.ScreenID, (object) this.Cup);
}
