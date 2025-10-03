// Decompiled with JetBrains decompiler
// Type: DataPackClasses.Rootobject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace DataPackClasses;

public class Rootobject
{
  public Playerdata[] PlayerData { get; set; }

  public Clubdata[] ClubData { get; set; }

  public Leaguedata[] LeagueData { get; set; }

  public Cupdata[] CupData { get; set; }

  public Stadiumdata[] StadiumData { get; set; }

  public Managerdata[] ManagerData { get; set; }

  public DataPackClasses.InternationalData[] InternationalData { get; set; }

  public DataPackClasses.InternationalCupData[] InternationalCupData { get; set; }
}
