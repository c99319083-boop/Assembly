// Decompiled with JetBrains decompiler
// Type: ES2UserType_ContractInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ContractInfo : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ContractInfo contractInfo = (ContractInfo) obj;
    writer.writer.Write(contractInfo.Wage);
    writer.writer.Write(contractInfo.SigningFee);
    writer.writer.Write(contractInfo.DemandedWages);
    writer.writer.Write(contractInfo.NegotiationCount);
    writer.writer.Write(contractInfo.ContractLength);
    writer.WriteDate(contractInfo.ExpiryDate);
    writer.writer.Write((int) contractInfo.SquadStatus);
  }

  public override object Read(ES2Reader reader)
  {
    ContractInfo c = new ContractInfo();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ContractInfo contractInfo = (ContractInfo) c;
    contractInfo.Wage = reader.reader.ReadInt32();
    contractInfo.SigningFee = reader.reader.ReadInt32();
    contractInfo.DemandedWages = reader.reader.ReadInt32();
    contractInfo.NegotiationCount = reader.reader.ReadInt16();
    contractInfo.ContractLength = reader.reader.ReadByte();
    contractInfo.ExpiryDate = reader.ReadDateTime();
    contractInfo.SquadStatus = (ePlayerSquadStatus) reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ContractInfo()
    : base(typeof (ContractInfo))
  {
  }
}
