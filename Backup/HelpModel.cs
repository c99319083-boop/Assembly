// Decompiled with JetBrains decompiler
// Type: HelpModel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class HelpModel
{
  private static HelpModel _instance;

  public TicketData ticketData { get; set; }

  public bool isTicketOpen() => this.ticketData != null && this.ticketData.Status != 3;

  public static HelpModel GetInstance()
  {
    if (HelpModel._instance != null)
      return HelpModel._instance;
    HelpModel._instance = new HelpModel();
    return HelpModel._instance;
  }
}
