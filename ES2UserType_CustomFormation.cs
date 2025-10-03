// Decompiled with JetBrains decompiler
// Type: ES2UserType_CustomFormation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System;

#nullable disable
public class ES2UserType_CustomFormation : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    CustomFormation customFormation = (CustomFormation) obj;
    writer.writer.Write(customFormation.Name);
    writer.Write<ME.Data.FormationPosData>(customFormation.Formation);
    writer.Write<cTactics.Instructions>(customFormation.Instructions);
  }

  public override object Read(ES2Reader reader)
  {
    CustomFormation c = new CustomFormation();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    CustomFormation customFormation = (CustomFormation) c;
    customFormation.Name = reader.reader.ReadString();
    customFormation.Formation = reader.ReadArray<ME.Data.FormationPosData>();
    customFormation.Instructions = reader.Read<cTactics.Instructions>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_CustomFormation()
    : base(typeof (CustomFormation))
  {
  }
}
