// Decompiled with JetBrains decompiler
// Type: ES2UserType_PendingTransfer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PendingTransfer : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PendingTransfer pendingTransfer = (PendingTransfer) obj;
    writer.writer.Write((int) pendingTransfer.Type);
    writer.WriteDate(pendingTransfer.Date);
    writer.writer.Write(pendingTransfer.PlayerId);
    writer.writer.Write(pendingTransfer.ClubBidFromId);
    writer.writer.Write(pendingTransfer.ClubBidToId);
    writer.writer.Write(pendingTransfer.Amount);
    if (pendingTransfer.contractInfo != null)
    {
      writer.writer.Write(false);
      writer.Write<ContractInfo>(pendingTransfer.contractInfo);
    }
    else
      writer.writer.Write(true);
  }

  public override object Read(ES2Reader reader)
  {
    PendingTransfer c = new PendingTransfer();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PendingTransfer pendingTransfer = (PendingTransfer) c;
    pendingTransfer.Type = (eType) reader.reader.ReadInt32();
    pendingTransfer.Date = reader.ReadDateTime();
    pendingTransfer.PlayerId = reader.reader.ReadInt32();
    pendingTransfer.ClubBidFromId = reader.reader.ReadInt16();
    pendingTransfer.ClubBidToId = reader.reader.ReadInt16();
    pendingTransfer.Amount = reader.reader.ReadInt32();
    if (reader.reader.ReadBoolean())
      pendingTransfer.contractInfo = (ContractInfo) null;
    else
      pendingTransfer.contractInfo = reader.Read<ContractInfo>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PendingTransfer()
    : base(typeof (PendingTransfer))
  {
  }
}
