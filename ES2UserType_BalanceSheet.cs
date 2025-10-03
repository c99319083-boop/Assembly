// Decompiled with JetBrains decompiler
// Type: ES2UserType_BalanceSheet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_BalanceSheet : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    BalanceSheet balanceSheet = (BalanceSheet) obj;
    writer.WriteDate(balanceSheet.Date);
    writer.writer.Write(balanceSheet.PlayerWages);
    writer.writer.Write(balanceSheet.SeasonTicketReceipts);
    writer.writer.Write(balanceSheet.TVRevenue);
    writer.writer.Write(balanceSheet.Sponsor);
    writer.writer.Write(balanceSheet.Merchandise);
    writer.writer.Write(balanceSheet.Hospitality);
    writer.writer.Write(balanceSheet.GateReceipts);
    writer.writer.Write(balanceSheet.CashInjection);
    writer.writer.Write(balanceSheet.TransfersIn);
    writer.writer.Write(balanceSheet.PrizeMoney);
    writer.writer.Write(balanceSheet.OtherIncome);
    writer.writer.Write(balanceSheet.GroundMaintenance);
    writer.writer.Write(balanceSheet.TransfersOut);
    writer.writer.Write(balanceSheet.OtherOutgoings);
    writer.writer.Write(balanceSheet.StaffWages);
    writer.writer.Write(balanceSheet.TrainingGround);
    writer.writer.Write(balanceSheet.YouthAcademy);
    writer.writer.Write(balanceSheet.Administration);
    writer.writer.Write(balanceSheet.Overheads);
  }

  public override object Read(ES2Reader reader)
  {
    BalanceSheet c = new BalanceSheet();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    BalanceSheet balanceSheet = (BalanceSheet) c;
    balanceSheet.Date = reader.ReadDateTime();
    balanceSheet.PlayerWages = reader.reader.ReadDouble();
    balanceSheet.SeasonTicketReceipts = reader.reader.ReadDouble();
    balanceSheet.TVRevenue = reader.reader.ReadDouble();
    balanceSheet.Sponsor = reader.reader.ReadDouble();
    balanceSheet.Merchandise = reader.reader.ReadDouble();
    balanceSheet.Hospitality = reader.reader.ReadDouble();
    balanceSheet.GateReceipts = reader.reader.ReadDouble();
    balanceSheet.CashInjection = reader.reader.ReadDouble();
    balanceSheet.TransfersIn = reader.reader.ReadDouble();
    balanceSheet.PrizeMoney = reader.reader.ReadDouble();
    balanceSheet.OtherIncome = reader.reader.ReadDouble();
    balanceSheet.GroundMaintenance = reader.reader.ReadDouble();
    balanceSheet.TransfersOut = reader.reader.ReadDouble();
    balanceSheet.OtherOutgoings = reader.reader.ReadDouble();
    balanceSheet.StaffWages = reader.reader.ReadDouble();
    balanceSheet.TrainingGround = reader.reader.ReadDouble();
    balanceSheet.YouthAcademy = reader.reader.ReadDouble();
    balanceSheet.Administration = reader.reader.ReadDouble();
    balanceSheet.Overheads = reader.reader.ReadDouble();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_BalanceSheet()
    : base(typeof (BalanceSheet))
  {
  }
}
