// Decompiled with JetBrains decompiler
// Type: ES2UserType_AssociationSeasonLogList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_AssociationSeasonLogList : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    AssociationSeasonLogList associationSeasonLogList = (AssociationSeasonLogList) obj;
    writer.Write<SeasonLog>(associationSeasonLogList.List);
  }

  public override object Read(ES2Reader reader)
  {
    AssociationSeasonLogList c = new AssociationSeasonLogList();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ((AssociationSeasonLogList) c).List = reader.ReadList<SeasonLog>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_AssociationSeasonLogList()
    : base(typeof (AssociationSeasonLogList))
  {
  }
}
