// Decompiled with JetBrains decompiler
// Type: ES2UserType_TransferProfileData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_TransferProfileData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    TransferProfileData transferProfileData = (TransferProfileData) obj;
    writer.Write<AverageValue>(transferProfileData.averageAge);
    writer.writer.Write(transferProfileData.NumPlayers);
    writer.writer.Write(transferProfileData.NumberPlayersLoanedIn);
    writer.writer.Write(transferProfileData.NumberPlayersLoanedOut);
    writer.Write<TransferProfileItem>(transferProfileData.FirstTeamProfile);
    writer.Write<TransferProfileItem>(transferProfileData.SquadProfile);
    writer.Write<TransferProfileItem>(transferProfileData.Top25Profile);
    writer.Write<RatingBanding>(transferProfileData.RatingBandingGroup.Band(eRatingBanding._60_69));
    writer.Write<RatingBanding>(transferProfileData.RatingBandingGroup.Band(eRatingBanding._70_79));
    writer.Write<RatingBanding>(transferProfileData.RatingBandingGroup.Band(eRatingBanding._80_84));
    writer.Write<RatingBanding>(transferProfileData.RatingBandingGroup.Band(eRatingBanding._85_89));
    writer.Write<RatingBanding>(transferProfileData.RatingBandingGroup.Band(eRatingBanding._90_94));
    writer.Write<RatingBanding>(transferProfileData.RatingBandingGroup.Band(eRatingBanding._95_99));
  }

  public override object Read(ES2Reader reader)
  {
    TransferProfileData c = new TransferProfileData();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    TransferProfileData transferProfileData = (TransferProfileData) c;
    transferProfileData.averageAge = reader.Read<AverageValue>();
    transferProfileData.NumPlayers = reader.reader.ReadInt16();
    transferProfileData.NumberPlayersLoanedIn = reader.reader.ReadInt16();
    transferProfileData.NumberPlayersLoanedOut = reader.reader.ReadInt16();
    transferProfileData.FirstTeamProfile = reader.Read<TransferProfileItem>();
    transferProfileData.SquadProfile = reader.Read<TransferProfileItem>();
    transferProfileData.Top25Profile = reader.Read<TransferProfileItem>();
    transferProfileData.RatingBandingGroup.CopyBand(eRatingBanding._60_69, reader.Read<RatingBanding>());
    transferProfileData.RatingBandingGroup.CopyBand(eRatingBanding._70_79, reader.Read<RatingBanding>());
    transferProfileData.RatingBandingGroup.CopyBand(eRatingBanding._80_84, reader.Read<RatingBanding>());
    transferProfileData.RatingBandingGroup.CopyBand(eRatingBanding._85_89, reader.Read<RatingBanding>());
    transferProfileData.RatingBandingGroup.CopyBand(eRatingBanding._90_94, reader.Read<RatingBanding>());
    transferProfileData.RatingBandingGroup.CopyBand(eRatingBanding._95_99, reader.Read<RatingBanding>());
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_TransferProfileData()
    : base(typeof (TransferProfileData))
  {
  }
}
