// Decompiled with JetBrains decompiler
// Type: ES2UserType_LoanReturn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_LoanReturn : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    LoanReturn loanReturn = (LoanReturn) obj;
    writer.writer.Write((int) loanReturn.Type);
    writer.WriteDate(loanReturn.Date);
    writer.writer.Write(loanReturn.PlayerId);
    writer.writer.Write(loanReturn.ClubBidFromId);
    writer.writer.Write(loanReturn.ClubBidToId);
    writer.writer.Write(loanReturn.Amount);
    writer.WriteDate(loanReturn.ReturnDate);
  }

  public override object Read(ES2Reader reader)
  {
    LoanReturn c = new LoanReturn();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    LoanReturn loanReturn = (LoanReturn) c;
    loanReturn.Type = (eType) reader.reader.ReadInt32();
    loanReturn.Date = reader.ReadDateTime();
    loanReturn.PlayerId = reader.reader.ReadInt32();
    loanReturn.ClubBidFromId = reader.reader.ReadInt16();
    loanReturn.ClubBidToId = reader.reader.ReadInt16();
    loanReturn.Amount = reader.reader.ReadInt32();
    loanReturn.ReturnDate = reader.ReadDateTime();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_LoanReturn()
    : base(typeof (LoanReturn))
  {
  }
}
