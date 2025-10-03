// Decompiled with JetBrains decompiler
// Type: ES2UserType_ClubTransferTierBoost
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ClubTransferTierBoost : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ClubTransferTierBoost transferTierBoost = (ClubTransferTierBoost) obj;
    writer.writer.Write(transferTierBoost.ClubId);
    writer.WriteDate(transferTierBoost.TerminationDate);
    writer.writer.Write(transferTierBoost.PlayersToSign);
    writer.writer.Write(transferTierBoost.PlayersToRelease);
  }

  public override object Read(ES2Reader reader)
  {
    ClubTransferTierBoost c = new ClubTransferTierBoost();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ClubTransferTierBoost transferTierBoost = (ClubTransferTierBoost) c;
    transferTierBoost.ClubId = reader.reader.ReadInt16();
    transferTierBoost.TerminationDate = reader.ReadDateTime();
    transferTierBoost.PlayersToSign = reader.reader.ReadInt32();
    transferTierBoost.PlayersToRelease = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ClubTransferTierBoost()
    : base(typeof (ClubTransferTierBoost))
  {
  }
}
