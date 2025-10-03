// Decompiled with JetBrains decompiler
// Type: TacticInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TacticInfo
{
  public int[] plyix = new int[18];
  public int[] fitness = new int[18];
  public int numsubsmade;
  private SubOffInfo[] subOffArr;
  public int numinj;
  public PlayerOffInfo[] injinfo = new PlayerOffInfo[12];
  public int numreds;
  public PlayerOffInfo[] redinfo = new PlayerOffInfo[12];
  public int numreds_opp;
  public int formationid;
  public int tacklingstyle = 3;
  public int mentality = 3;
  public int passingstyleid = 2;
  public int attackingstyle = 1;
  public int tempoid = 2;
  public int pressingid = 2;
  public bool counterattack;
  public bool menbehindball;
  public bool tightmarking;
  public bool playoffside;
  public bool useplaymaker;
  public bool usetargetman;
  public int captain;
  public int penaltytaker;
  public int deadballtakerleft;
  public int cornertakerleft;
  public int playmaker;
  public int targetman;
  public int workRate = 2;
  public int FormationFluidity = 2;
  public int buildUpPlay = 2;
  public bool sweeperKeeper;
  public int timeWasting = 2;
  public byte width;
  public byte backline;
  public byte creativity;
  public byte attforwards;
  public byte attmidfielders;
  public byte attwingers;
  public int[] plyrinst = new int[11];
  public int[] playerRoles = new int[11];
  public int changedesc;

  public SubOffInfo[] subsmade
  {
    get
    {
      if (this.subOffArr == null)
        this.subOffArr = new SubOffInfo[NumberOfSubs.GetMaxSubsInGame()];
      return this.subOffArr;
    }
  }

  public TacticInfo()
  {
    for (int index = 0; index < this.subsmade.Length; ++index)
      this.subsmade[index] = new SubOffInfo();
    for (int index = 0; index < this.injinfo.Length; ++index)
      this.injinfo[index] = new PlayerOffInfo();
    for (int index = 0; index < this.redinfo.Length; ++index)
      this.redinfo[index] = new PlayerOffInfo();
  }
}
