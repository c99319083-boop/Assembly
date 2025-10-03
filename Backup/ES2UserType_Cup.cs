// Decompiled with JetBrains decompiler
// Type: ES2UserType_Cup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_Cup : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    Cup cup = (Cup) obj;
    writer.writer.Write((int) cup.AssocID);
    writer.writer.Write(cup.NumRounds);
    writer.writer.Write(cup.CurrentRound);
    writer.writer.Write(cup.DrawIsDue);
    writer.writer.Write(cup.InCup.Count);
    foreach (short num in cup.InCup)
      writer.writer.Write(num);
    writer.Write<Turn>(cup.Turn);
    writer.WriteDate(cup.HideCurrentRoundUntil);
    writer.writer.Write(cup.CupOrderIndex);
    if (cup.LogoFilename == null)
      writer.writer.Write("NULL");
    else
      writer.writer.Write(cup.LogoFilename);
    if (cup.Name == null)
      writer.writer.Write("Cup");
    else
      writer.writer.Write(cup.Name);
    writer.writer.Write(cup.CupRating);
    writer.writer.Write(cup.NumTeamsPerRound.Count);
    foreach (byte num in cup.NumTeamsPerRound)
      writer.writer.Write(num);
    writer.Write<byte, byte>(cup.LeagueTeamsForRound);
    writer.Write<byte, byte>(cup.ByesForRound);
    writer.Write<byte, byte>(cup.LegsForRound);
    writer.Write<byte, bool>(cup.ExtraTimeForRound);
    writer.writer.Write(cup.TeamsLeftToJoin.Count);
    foreach (CupTeamsInfo cupTeamsInfo in cup.TeamsLeftToJoin)
    {
      writer.writer.Write(cupTeamsInfo.ContinentalQualified);
      writer.writer.Write(cupTeamsInfo.Division);
      writer.writer.Write(cupTeamsInfo.LeaguePos);
      writer.writer.Write(cupTeamsInfo.ClubId);
    }
    writer.Write<byte, byte>(cup.ContinentalTeamsForRound);
    writer.writer.Write(cup.CurrentTurnIx);
    writer.writer.Write(cup.CupDataID);
    writer.Write<byte, string>(cup.RoundNames);
    writer.Write<short, short>(cup.Honours);
  }

  public override object Read(ES2Reader reader)
  {
    Cup c = new Cup();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Cup cup = (Cup) c;
    cup.AssocID = (CountryAssociationID) reader.reader.ReadInt32();
    cup.NumRounds = reader.reader.ReadByte();
    cup.CurrentRound = reader.reader.ReadByte();
    cup.DrawIsDue = reader.reader.ReadBoolean();
    int num1 = reader.reader.ReadInt32();
    cup.InCup.Capacity = num1;
    for (int index = 0; index < num1; ++index)
      cup.InCup.Add(reader.reader.ReadInt16());
    cup.Turn = reader.ReadList<Turn>();
    cup.HideCurrentRoundUntil = reader.ReadDateTime();
    cup.CupOrderIndex = reader.reader.ReadInt32();
    cup.LogoFilename = reader.reader.ReadString();
    if (cup.LogoFilename == "NULL")
      cup.LogoFilename = (string) null;
    cup.Name = reader.reader.ReadString();
    cup.CupRating = reader.reader.ReadInt32();
    int num2 = reader.reader.ReadInt32();
    cup.NumTeamsPerRound.Capacity = num2;
    for (int index = 0; index < num2; ++index)
      cup.NumTeamsPerRound.Add(reader.reader.ReadByte());
    cup.LeagueTeamsForRound = reader.ReadDictionary<byte, byte>();
    cup.ByesForRound = reader.ReadDictionary<byte, byte>();
    cup.LegsForRound = reader.ReadDictionary<byte, byte>();
    cup.ExtraTimeForRound = reader.ReadDictionary<byte, bool>();
    int num3 = reader.reader.ReadInt32();
    for (int index = 0; index < num3; ++index)
      cup.TeamsLeftToJoin.Add(new CupTeamsInfo()
      {
        ContinentalQualified = reader.reader.ReadByte(),
        Division = reader.reader.ReadByte(),
        LeaguePos = reader.reader.ReadByte(),
        ClubId = reader.reader.ReadInt16()
      });
    cup.ContinentalTeamsForRound = reader.ReadDictionary<byte, byte>();
    cup.CurrentTurnIx = reader.reader.ReadByte();
    cup.CupDataID = reader.reader.ReadInt32();
    cup.RoundNames = reader.ReadDictionary<byte, string>();
    cup.Honours = reader.ReadDictionary<short, short>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_Cup()
    : base(typeof (Cup))
  {
  }
}
