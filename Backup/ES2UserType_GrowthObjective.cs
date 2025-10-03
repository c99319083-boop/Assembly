// Decompiled with JetBrains decompiler
// Type: ES2UserType_GrowthObjective
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_GrowthObjective : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    GrowthObjective growthObjective = (GrowthObjective) obj;
    writer.writer.Write(growthObjective.PercentageAmount);
    writer.writer.Write(growthObjective.AmountNeeded);
    writer.writer.Write(growthObjective.CurrentAmount);
    writer.writer.Write(growthObjective.ID);
    writer.writer.Write(growthObjective.Name);
    writer.writer.Write((int) growthObjective.ObjType);
    writer.writer.Write((int) growthObjective.Length);
    writer.writer.Write((int) growthObjective.SubType);
    writer.writer.Write(growthObjective.StartSeasonID);
    writer.writer.Write(growthObjective.EndSeasonID);
    writer.writer.Write(growthObjective.Completed);
    writer.writer.Write(growthObjective.Failed);
    writer.writer.Write(growthObjective.Claimed);
  }

  public override object Read(ES2Reader reader)
  {
    GrowthObjective c = new GrowthObjective();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    GrowthObjective growthObjective = (GrowthObjective) c;
    growthObjective.PercentageAmount = reader.reader.ReadSingle();
    growthObjective.AmountNeeded = reader.reader.ReadDouble();
    growthObjective.CurrentAmount = reader.reader.ReadDouble();
    growthObjective.ID = reader.reader.ReadInt32();
    growthObjective.Name = reader.reader.ReadString();
    growthObjective.ObjType = (ClubObjectiveType) reader.reader.ReadInt32();
    growthObjective.Length = (ClubObjectiveLength) reader.reader.ReadInt32();
    growthObjective.SubType = (ClubObjectiveSubType) reader.reader.ReadInt32();
    growthObjective.StartSeasonID = reader.reader.ReadInt32();
    growthObjective.EndSeasonID = reader.reader.ReadInt32();
    growthObjective.Completed = reader.reader.ReadBoolean();
    growthObjective.Failed = reader.reader.ReadBoolean();
    if (Save.SaveVersion < Save.SaveVersions.ObjectivesClaiming)
      return;
    growthObjective.Claimed = reader.reader.ReadBoolean();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_GrowthObjective()
    : base(typeof (GrowthObjective))
  {
  }
}
