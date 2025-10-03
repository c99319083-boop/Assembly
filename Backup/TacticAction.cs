// Decompiled with JetBrains decompiler
// Type: TacticAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TacticAction
{
  public int[] plyix = new int[18];
  public int[] plyrinst = new int[11];
  public int[] playerRoles = new int[11];
  public int formationid;
  public byte captain;
  public byte penaltytaker;
  public byte deadballtakerleft;
  public byte deadballtakerright;
  public byte cornertakerleft;
  public byte cornertakerright;
  public byte passingstyleid;
  public byte mentality;
  public byte tacklingstyle;
  public byte targetman;
  public byte playmaker;
  public byte pressingid;
  public byte tempoid;
  public byte attackingstyle;
  public bool counterattack;
  public bool menbehindball;
  public bool tightmarking;
  public bool playoffside;
  public bool useplaymaker;
  public bool usetargetman;
  public byte WorkRate = 2;
  public byte FormationFluidity = 2;
  public byte BuildupPlay = 2;
  public bool SweeperKeeper;
  public byte TimeWasting = 2;
  public byte width;
  public byte backline;
  public byte creativity;
  public byte attforwards;
  public byte attmidfielders;
  public byte attwingers;

  public TacticAction()
  {
  }

  public TacticAction(int squadSize) => this.plyix = new int[squadSize];
}
