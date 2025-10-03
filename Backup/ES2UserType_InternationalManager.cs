// Decompiled with JetBrains decompiler
// Type: ES2UserType_InternationalManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_InternationalManager : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    InternationalManager internationalManager = (InternationalManager) obj;
    writer.writer.Write(internationalManager.ManagerID);
    writer.writer.Write((int) internationalManager.TeamID);
    writer.writer.Write((int) internationalManager.Status);
    writer.writer.Write(internationalManager.GamesInTrouble);
    writer.writer.Write(internationalManager.BoardConfidence);
  }

  public override object Read(ES2Reader reader)
  {
    InternationalManager c = new InternationalManager();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    InternationalManager internationalManager = (InternationalManager) c;
    internationalManager.ManagerID = reader.reader.ReadInt32();
    internationalManager.TeamID = (CountryAssociationID) reader.reader.ReadInt32();
    internationalManager.Status = (ManagerStatus) reader.reader.ReadInt32();
    internationalManager.GamesInTrouble = reader.reader.ReadInt32();
    internationalManager.BoardConfidence = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_InternationalManager()
    : base(typeof (InternationalManager))
  {
  }
}
