// Decompiled with JetBrains decompiler
// Type: ES2UserType_FinancialObjective
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_FinancialObjective : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    FinancialObjective financialObjective = (FinancialObjective) obj;
    writer.writer.Write(financialObjective.PercentageAmount);
    writer.writer.Write(financialObjective.AmountNeeded);
    writer.writer.Write(financialObjective.CurrentAmount);
    writer.writer.Write(financialObjective.ID);
    writer.writer.Write(financialObjective.Name);
    writer.writer.Write((int) financialObjective.ObjType);
    writer.writer.Write((int) financialObjective.Length);
    writer.writer.Write((int) financialObjective.SubType);
    writer.writer.Write(financialObjective.StartSeasonID);
    writer.writer.Write(financialObjective.EndSeasonID);
    writer.writer.Write(financialObjective.Completed);
    writer.writer.Write(financialObjective.Failed);
    writer.writer.Write(financialObjective.Claimed);
  }

  public override object Read(ES2Reader reader)
  {
    FinancialObjective c = new FinancialObjective();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    FinancialObjective financialObjective = (FinancialObjective) c;
    financialObjective.PercentageAmount = reader.reader.ReadSingle();
    financialObjective.AmountNeeded = reader.reader.ReadDouble();
    financialObjective.CurrentAmount = reader.reader.ReadDouble();
    financialObjective.ID = reader.reader.ReadInt32();
    financialObjective.Name = reader.reader.ReadString();
    financialObjective.ObjType = (ClubObjectiveType) reader.reader.ReadInt32();
    financialObjective.Length = (ClubObjectiveLength) reader.reader.ReadInt32();
    financialObjective.SubType = (ClubObjectiveSubType) reader.reader.ReadInt32();
    financialObjective.StartSeasonID = reader.reader.ReadInt32();
    financialObjective.EndSeasonID = reader.reader.ReadInt32();
    financialObjective.Completed = reader.reader.ReadBoolean();
    financialObjective.Failed = reader.reader.ReadBoolean();
    if (Save.SaveVersion < Save.SaveVersions.ObjectivesClaiming)
      return;
    financialObjective.Claimed = reader.reader.ReadBoolean();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_FinancialObjective()
    : base(typeof (FinancialObjective))
  {
  }
}
