// Decompiled with JetBrains decompiler
// Type: ES2UserType_LoanBid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_LoanBid : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    LoanBid loanBid = (LoanBid) obj;
    writer.writer.Write((int) loanBid.Type);
    writer.WriteDate(loanBid.Date);
    writer.writer.Write(loanBid.PlayerId);
    writer.writer.Write(loanBid.ClubBidFromId);
    writer.writer.Write(loanBid.ClubBidToId);
    writer.writer.Write(loanBid.Amount);
    writer.writer.Write((int) loanBid.Processed);
    writer.writer.Write(loanBid.Duration);
    if (loanBid.Contract != null)
    {
      writer.writer.Write(false);
      writer.Write<ContractInfo>(loanBid.Contract);
    }
    else
      writer.writer.Write(true);
  }

  public override object Read(ES2Reader reader)
  {
    LoanBid c = new LoanBid();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    LoanBid loanBid = (LoanBid) c;
    loanBid.Type = (eType) reader.reader.ReadInt32();
    loanBid.Date = reader.ReadDateTime();
    loanBid.PlayerId = reader.reader.ReadInt32();
    loanBid.ClubBidFromId = reader.reader.ReadInt16();
    loanBid.ClubBidToId = reader.reader.ReadInt16();
    loanBid.Amount = reader.reader.ReadInt32();
    loanBid.Processed = (eBidStatus) reader.reader.ReadInt32();
    loanBid.Duration = reader.reader.ReadInt16();
    if (reader.reader.ReadBoolean())
      loanBid.Contract = (ContractInfo) null;
    else
      loanBid.Contract = reader.Read<ContractInfo>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_LoanBid()
    : base(typeof (LoanBid))
  {
  }
}
