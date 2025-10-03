// Decompiled with JetBrains decompiler
// Type: ME.AssManPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;

#nullable disable
namespace ME;

public class AssManPlayer
{
  public int id;
  public int lineupNum;
  public string shortName;
  public FormationData.TacticalPos position;

  public AssManPlayer(int id, int lineupNum, string shortName, FormationData.TacticalPos position)
  {
    this.id = id;
    this.lineupNum = lineupNum;
    this.shortName = shortName;
    this.position = position;
  }
}
