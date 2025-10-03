// Decompiled with JetBrains decompiler
// Type: ES2UserType_LoanReport
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_LoanReport : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    LoanReport loanReport = (LoanReport) obj;
    writer.writer.Write(loanReport.PlayerID);
    writer.writer.Write(loanReport.StartRating);
  }

  public override object Read(ES2Reader reader)
  {
    LoanReport c = new LoanReport();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    LoanReport loanReport = (LoanReport) c;
    loanReport.PlayerID = reader.reader.ReadInt32();
    loanReport.StartRating = reader.reader.ReadDouble();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_LoanReport()
    : base(typeof (LoanReport))
  {
  }
}
