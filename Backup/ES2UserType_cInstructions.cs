// Decompiled with JetBrains decompiler
// Type: ES2UserType_cInstructions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System;

#nullable disable
public class ES2UserType_cInstructions : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    cTactics.Instructions instructions = (cTactics.Instructions) obj;
    writer.writer.Write(instructions.formationid);
    writer.writer.Write(instructions.attackingstyle.value);
    writer.writer.Write(instructions.counterattack);
    writer.writer.Write(instructions.menbehindball);
    writer.writer.Write(instructions.mentality.value);
    writer.writer.Write(instructions.passingstyleid.value);
    writer.writer.Write(instructions.playoffside);
    writer.writer.Write(instructions.pressingid.value);
    writer.writer.Write(instructions.tacklingstyle.value);
    writer.writer.Write(instructions.tempoid.value);
    writer.writer.Write(instructions.tightmarking);
    writer.writer.Write(instructions.useplaymaker);
    writer.writer.Write(instructions.usetargetman);
    writer.Write<int>(instructions.plyrinst);
    int[] numArray = new int[instructions.playerRoles.Length];
    for (int index = 0; index < instructions.playerRoles.Length; ++index)
      numArray[index] = instructions.playerRoles[index].value;
    writer.Write<int>(numArray);
    writer.writer.Write(instructions.attforwards.value);
    writer.writer.Write(instructions.attmidfielders.value);
    writer.writer.Write(instructions.attwingers.value);
    writer.writer.Write(instructions.width.value);
    writer.writer.Write(instructions.backline.value);
    writer.writer.Write(instructions.creativity.value);
    writer.writer.Write(instructions.captain.value);
    writer.writer.Write(instructions.penaltytaker.value);
    writer.writer.Write(instructions.deadballtakerleft.value);
    writer.writer.Write(instructions.deadballtakerright.value);
    writer.writer.Write(instructions.cornertakerleft.value);
    writer.writer.Write(instructions.cornertakerright.value);
    writer.writer.Write(instructions.captainid);
    writer.writer.Write(instructions.penaltytakerid);
    writer.writer.Write(instructions.deadballtakerleftid);
    writer.writer.Write(instructions.deadballtakerrightid);
    writer.writer.Write(instructions.cornertakerleftid);
    writer.writer.Write(instructions.cornertakerrightid);
    writer.writer.Write(instructions.workrateid.value);
    writer.writer.Write(instructions.formationFluidityid.value);
    writer.writer.Write(instructions.attbuildupplay.value);
    writer.writer.Write(instructions.timewasting.value);
    writer.writer.Write(instructions.sweeperKeeper);
  }

  public override object Read(ES2Reader reader)
  {
    cTactics.Instructions c = new cTactics.Instructions();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    cTactics.Instructions instructions = (cTactics.Instructions) c;
    instructions.formationid = reader.reader.ReadByte();
    instructions.attackingstyle.value = reader.reader.ReadByte();
    instructions.counterattack = reader.reader.ReadBoolean();
    instructions.menbehindball = reader.reader.ReadBoolean();
    instructions.mentality.value = reader.reader.ReadByte();
    instructions.passingstyleid.value = reader.reader.ReadByte();
    instructions.playoffside = reader.reader.ReadBoolean();
    instructions.pressingid.value = reader.reader.ReadByte();
    instructions.tacklingstyle.value = reader.reader.ReadByte();
    instructions.tempoid.value = reader.reader.ReadByte();
    instructions.tightmarking = reader.reader.ReadBoolean();
    instructions.useplaymaker = reader.reader.ReadBoolean();
    instructions.usetargetman = reader.reader.ReadBoolean();
    instructions.plyrinst = reader.ReadArray<int>();
    int[] numArray = reader.ReadArray<int>();
    for (int index = 0; index < numArray.Length; ++index)
      instructions.playerRoles[index] = new cTactics.TacticsRole(numArray[index]);
    instructions.attforwards.value = reader.reader.ReadByte();
    instructions.attmidfielders.value = reader.reader.ReadByte();
    instructions.attwingers.value = reader.reader.ReadByte();
    instructions.width.value = reader.reader.ReadByte();
    instructions.backline.value = reader.reader.ReadByte();
    instructions.creativity.value = reader.reader.ReadByte();
    instructions.captain.value = reader.reader.ReadByte();
    instructions.penaltytaker.value = reader.reader.ReadByte();
    instructions.deadballtakerleft.value = reader.reader.ReadByte();
    instructions.deadballtakerright.value = reader.reader.ReadByte();
    instructions.cornertakerleft.value = reader.reader.ReadByte();
    instructions.cornertakerright.value = reader.reader.ReadByte();
    instructions.captainid = reader.reader.ReadInt32();
    instructions.penaltytakerid = reader.reader.ReadInt32();
    instructions.deadballtakerleftid = reader.reader.ReadInt32();
    instructions.deadballtakerrightid = reader.reader.ReadInt32();
    instructions.cornertakerleftid = reader.reader.ReadInt32();
    instructions.cornertakerrightid = reader.reader.ReadInt32();
    instructions.workrateid.value = reader.reader.ReadByte();
    instructions.formationFluidityid.value = reader.reader.ReadByte();
    instructions.attbuildupplay.value = reader.reader.ReadByte();
    instructions.timewasting.value = reader.reader.ReadByte();
    instructions.sweeperKeeper = reader.reader.ReadBoolean();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_cInstructions()
    : base(typeof (cTactics.Instructions))
  {
  }
}
