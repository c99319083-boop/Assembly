// Decompiled with JetBrains decompiler
// Type: ES2_FormationPosData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ES2_FormationPosData : ES2Type
{
  public override void Write(object data, ES2Writer writer)
  {
    ME.Data.FormationPosData formationPosData = (ME.Data.FormationPosData) data;
    writer.writer.Write(formationPosData.pos[0]);
    writer.writer.Write(formationPosData.pos[1]);
    writer.writer.Write(formationPosData.defaultInstructions.Count);
    for (int index = 0; index < formationPosData.defaultInstructions.Count; ++index)
      writer.writer.Write((int) formationPosData.defaultInstructions[index]);
  }

  public override object Read(ES2Reader reader)
  {
    ME.Data.FormationPosData formationPosData;
    if (Save.saveVersion >= 2 || Save.buildVersion == "0.6.0" || Save.buildVersion == "0.6.1")
    {
      formationPosData = new ME.Data.FormationPosData(reader.reader.ReadInt32(), reader.reader.ReadInt32());
      int num = reader.reader.ReadInt32();
      formationPosData.defaultInstructions = new List<ME.Data.FormationData.PlayerRoles>();
      for (int index = 0; index < num; ++index)
        formationPosData.defaultInstructions.Add((ME.Data.FormationData.PlayerRoles) reader.reader.ReadInt32());
    }
    else
    {
      formationPosData = new ME.Data.FormationPosData();
      formationPosData.pos = reader.ReadArray<int>();
    }
    return (object) formationPosData;
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2_FormationPosData()
    : base(typeof (FormationPosData))
  {
  }
}
