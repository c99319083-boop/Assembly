// Decompiled with JetBrains decompiler
// Type: ES2UserType_Transfer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_Transfer : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    Transfer transfer = (Transfer) obj;
    writer.writer.Write((int) transfer.Type);
    writer.WriteDate(transfer.Date);
    writer.writer.Write(transfer.PlayerId);
    writer.writer.Write(transfer.ClubBidFromId);
    writer.writer.Write(transfer.ClubBidToId);
    writer.writer.Write(transfer.Amount);
    writer.writer.Write(transfer.SeasonId);
  }

  public override object Read(ES2Reader reader)
  {
    Transfer c = new Transfer();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Transfer transfer = (Transfer) c;
    transfer.Type = (eType) reader.reader.ReadInt32();
    transfer.Date = reader.ReadDateTime();
    transfer.PlayerId = reader.reader.ReadInt32();
    transfer.ClubBidFromId = reader.reader.ReadInt16();
    transfer.ClubBidToId = reader.reader.ReadInt16();
    transfer.Amount = reader.reader.ReadInt32();
    transfer.SeasonId = reader.reader.ReadString();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_Transfer()
    : base(typeof (Transfer))
  {
  }
}
