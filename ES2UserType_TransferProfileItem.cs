// Decompiled with JetBrains decompiler
// Type: ES2UserType_TransferProfileItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_TransferProfileItem : ES2Type
{
  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public override void Write(object obj, ES2Writer writer)
  {
    TransferProfileItem transferProfileItem = (TransferProfileItem) obj;
    writer.Write<AverageValue>(transferProfileItem.AverageTotalAge);
    writer.Write<AverageValue>(transferProfileItem.AverageTotalPotential);
    writer.Write<AverageValue>(transferProfileItem.AverageTotalRating);
  }

  public override object Read(ES2Reader reader)
  {
    TransferProfileItem c = new TransferProfileItem();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    TransferProfileItem transferProfileItem = (TransferProfileItem) c;
    transferProfileItem.AverageTotalAge = reader.Read<AverageValue>();
    transferProfileItem.AverageTotalPotential = reader.Read<AverageValue>();
    transferProfileItem.AverageTotalRating = reader.Read<AverageValue>();
  }

  public ES2UserType_TransferProfileItem()
    : base(typeof (TransferProfileItem))
  {
  }
}
