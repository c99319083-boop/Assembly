// Decompiled with JetBrains decompiler
// Type: ES2UserType_InvestorObjective
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_InvestorObjective : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    InvestorObjective investorObjective = (InvestorObjective) obj;
    writer.writer.Write(investorObjective.InitialInvestment);
    writer.writer.Write(investorObjective.CompletionReward);
    writer.writer.Write(investorObjective.InvestorName);
    writer.writer.Write(investorObjective.InvestorImage);
    writer.Write<ClubObjectivesList>(investorObjective.Objectives);
  }

  public override object Read(ES2Reader reader)
  {
    InvestorObjective c = new InvestorObjective();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    InvestorObjective investorObjective = (InvestorObjective) c;
    investorObjective.InitialInvestment = reader.reader.ReadInt32();
    investorObjective.CompletionReward = reader.reader.ReadInt32();
    investorObjective.InvestorName = reader.reader.ReadString();
    investorObjective.InvestorImage = reader.reader.ReadString();
    investorObjective.Objectives = reader.Read<ClubObjectivesList>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_InvestorObjective()
    : base(typeof (InvestorObjective))
  {
  }
}
