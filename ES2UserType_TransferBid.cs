// Decompiled with JetBrains decompiler
// Type: ES2UserType_TransferBid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_TransferBid : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    TransferBid transferBid = (TransferBid) obj;
    writer.writer.Write((int) transferBid.Type);
    writer.WriteDate(transferBid.Date);
    writer.writer.Write(transferBid.PlayerId);
    writer.writer.Write(transferBid.ClubBidFromId);
    writer.writer.Write(transferBid.ClubBidToId);
    writer.writer.Write(transferBid.Amount);
    writer.writer.Write((int) transferBid.Processed);
    writer.writer.Write(transferBid.NegotiationCount);
    if (transferBid.ContractInfo != null)
    {
      writer.writer.Write(false);
      writer.Write<ContractInfo>(transferBid.ContractInfo);
    }
    else
      writer.writer.Write(true);
    writer.writer.Write(transferBid.SuggestedAmount);
  }

  public override object Read(ES2Reader reader)
  {
    TransferBid c = new TransferBid();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    TransferBid transferBid = (TransferBid) c;
    transferBid.Type = (eType) reader.reader.ReadInt32();
    transferBid.Date = reader.ReadDateTime();
    transferBid.PlayerId = reader.reader.ReadInt32();
    transferBid.ClubBidFromId = reader.reader.ReadInt16();
    transferBid.ClubBidToId = reader.reader.ReadInt16();
    transferBid.Amount = reader.reader.ReadInt32();
    transferBid.Processed = (eBidStatus) reader.reader.ReadInt32();
    transferBid.NegotiationCount = reader.reader.ReadInt16();
    transferBid.ContractInfo = !reader.reader.ReadBoolean() ? reader.Read<ContractInfo>() : (ContractInfo) null;
    transferBid.SuggestedAmount = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_TransferBid()
    : base(typeof (TransferBid))
  {
  }
}
