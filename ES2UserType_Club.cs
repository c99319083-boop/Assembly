// Decompiled with JetBrains decompiler
// Type: ES2UserType_Club
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_Club : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    Club club = (Club) obj;
    writer.writer.Write(club.ID);
    writer.writer.Write((short) club.LeagueID);
    writer.writer.Write((byte) club.RGYBCode);
    writer.writer.Write(club.ManagerId);
    writer.writer.Write(club.TransferBudget);
    writer.writer.Write((int) club.Archetype);
    writer.writer.Write(club.Reputation);
    writer.writer.Write(club.CurrentFanbase);
    writer.writer.Write(club.Rivals.Count);
    foreach (short rival in club.Rivals)
      writer.writer.Write(rival);
    writer.writer.Write(club.BitterRivals.Count);
    foreach (short bitterRival in club.BitterRivals)
      writer.writer.Write(bitterRival);
    writer.writer.Write(club.RichOwners);
    writer.WriteDate(club.LastTransferOutDate);
    writer.WriteDate(club.LastTransferInDate);
    writer.WriteDate(club.LastLoanOutDate);
    writer.WriteDate(club.LastLoanInDate);
    writer.writer.Write(club.TeamFormation);
    writer.writer.Write(club.TacklingStyle);
    writer.writer.Write(club.Mentality);
    writer.writer.Write(club.PassingStyleID);
    writer.writer.Write(club.AttackingStyle);
    writer.writer.Write(club.TempoId);
    writer.writer.Write(club.PressingId);
    writer.writer.Write(club.Captain);
    writer.writer.Write(club.CoEfficient);
    writer.writer.Write(club.AvailableSquadNo.Count);
    foreach (byte num in club.AvailableSquadNo)
      writer.writer.Write(num);
    writer.writer.Write(club.transferTier);
    writer.Write<PlayerSquad>(club.squad);
    writer.writer.Write(club.TransferList.Count);
    foreach (int transfer in club.TransferList)
      writer.writer.Write(transfer);
    writer.writer.Write(club.MostSoughtAfterPlayers.List.Count);
    foreach (int num in club.MostSoughtAfterPlayers.List)
      writer.writer.Write(num);
    writer.writer.Write(club.WikiId);
    writer.writer.Write(club.Name);
    writer.writer.Write((int) club.Conference);
    writer.writer.Write((int) club.CountryDataId);
    writer.writer.Write((int) club.AssociationId);
    writer.writer.Write(club.StadiumDataId);
    writer.writer.Write(club.YearFounded);
    writer.Write<PhotoFileURL>(club.photoFile);
    writer.writer.Write(club.ShortName);
    writer.writer.Write(club.MediumName);
    writer.writer.Write(club.OrigFanbase);
    writer.writer.Write(club.OrigAverageRating);
    writer.writer.Write(club.KitID);
    writer.writer.Write(club.AwayKitID);
    writer.writer.Write(club.HomeColour1);
    writer.writer.Write(club.HomeColour2);
    writer.writer.Write(club.AwayColour1);
    writer.writer.Write(club.AwayColour2);
    writer.writer.Write(club.HomeShortsColour1);
    writer.writer.Write(club.HomeShortsColour2);
    writer.writer.Write(club.AwayShortsColour1);
    writer.writer.Write(club.AwayShortsColour2);
    writer.Write<TransferProfileData>(club.profile.OriginalProfile);
    writer.writer.Write(club.profile.Under21Profile.PlayerCount);
    writer.Write<FormString>(club.FormString);
    writer.writer.Write(club.RecordTransferInFee);
    writer.Write<ClubTransferAI>(club.TransferAI);
    writer.Write<int>(club.NumBigPlayersSold);
    writer.Write<int>(club.NumPlayersBought);
    writer.Write<int>(club.ConsecutiveWeeksRequiringTransfer);
  }

  public override object Read(ES2Reader reader)
  {
    Club c = new Club();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Club club = (Club) c;
    club.ID = reader.reader.ReadInt16();
    club.LeagueID = (eLeagueDataId) reader.reader.ReadInt16();
    club.RGYBCode = (RGYBCode) reader.reader.ReadByte();
    club.ManagerId = reader.reader.ReadInt32();
    club.TransferBudget = reader.reader.ReadInt32();
    club.Archetype = (ClubArchetype) reader.reader.ReadInt32();
    club.Reputation = reader.reader.ReadByte();
    club.CurrentFanbase = reader.reader.ReadInt32();
    int num1 = reader.reader.ReadInt32();
    club.Rivals.Capacity = num1;
    for (int index = 0; index < num1; ++index)
      club.Rivals.Add(reader.reader.ReadInt16());
    int num2 = reader.reader.ReadInt32();
    club.BitterRivals.Capacity = num2;
    for (int index = 0; index < num2; ++index)
      club.BitterRivals.Add(reader.reader.ReadInt16());
    club.RichOwners = reader.reader.ReadBoolean();
    club.LastTransferOutDate = reader.ReadDateTime();
    club.LastTransferInDate = reader.ReadDateTime();
    club.LastLoanOutDate = reader.ReadDateTime();
    club.LastLoanInDate = reader.ReadDateTime();
    club.TeamFormation = reader.reader.ReadByte();
    club.TacklingStyle = reader.reader.ReadByte();
    club.Mentality = reader.reader.ReadByte();
    club.PassingStyleID = reader.reader.ReadByte();
    club.AttackingStyle = reader.reader.ReadByte();
    club.TempoId = reader.reader.ReadByte();
    club.PressingId = reader.reader.ReadByte();
    club.Captain = reader.reader.ReadInt16();
    club.CoEfficient = reader.reader.ReadByte();
    int num3 = reader.reader.ReadInt32();
    club.AvailableSquadNo.Capacity = num3;
    for (int index = 0; index < num3; ++index)
      club.AvailableSquadNo.Add(reader.reader.ReadByte());
    club.transferTier = reader.reader.ReadByte();
    club.squad = reader.Read<PlayerSquad>();
    int num4 = reader.reader.ReadInt32();
    club.TransferList.Capacity = num4;
    for (int index = 0; index < num4; ++index)
      club.TransferList.Add(reader.reader.ReadInt32());
    int num5 = reader.reader.ReadInt32();
    club.MostSoughtAfterPlayers.List.Capacity = num5;
    for (int index = 0; index < num5; ++index)
      club.MostSoughtAfterPlayers.List.Add(reader.reader.ReadInt32());
    club.WikiId = reader.reader.ReadInt16();
    club.Name = reader.reader.ReadString();
    club.Conference = (LeagueConference) reader.reader.ReadInt32();
    club.CountryDataId = (CountryAssociationID) reader.reader.ReadInt32();
    club.AssociationId = (CountryAssociationID) reader.reader.ReadInt32();
    club.StadiumDataId = reader.reader.ReadInt16();
    club.YearFounded = reader.reader.ReadInt16();
    club.photoFile = reader.Read<PhotoFileURL>();
    club.ShortName = reader.reader.ReadString();
    club.MediumName = reader.reader.ReadString();
    club.OrigFanbase = reader.reader.ReadInt32();
    club.OrigAverageRating = reader.reader.ReadByte();
    club.KitID = reader.reader.ReadInt16();
    club.AwayKitID = reader.reader.ReadInt16();
    club.HomeColour1 = reader.reader.ReadString();
    club.HomeColour2 = reader.reader.ReadString();
    club.AwayColour1 = reader.reader.ReadString();
    club.AwayColour2 = reader.reader.ReadString();
    club.HomeShortsColour1 = reader.reader.ReadString();
    club.HomeShortsColour2 = reader.reader.ReadString();
    club.AwayShortsColour1 = reader.reader.ReadString();
    club.AwayShortsColour2 = reader.reader.ReadString();
    club.profile.OriginalProfile = reader.Read<TransferProfileData>();
    club.profile.Under21Profile.PlayerCount = reader.reader.ReadInt32();
    if (Save.saveVersion >= 9)
      club.FormString = reader.Read<FormString>();
    else if (Save.saveVersion >= 4)
      club.FormString.StringToCharArray(reader.reader.ReadString());
    if (Save.SaveVersion >= Save.SaveVersions.RecordTransferFee)
      club.RecordTransferInFee = reader.reader.ReadInt32();
    if (Save.SaveVersion >= Save.SaveVersions.TransferAI)
    {
      club.TransferAI = reader.Read<ClubTransferAI>();
      club.NumBigPlayersSold = reader.reader.ReadInt32();
      club.NumPlayersBought = reader.reader.ReadInt32();
      club.ConsecutiveWeeksRequiringTransfer = reader.reader.ReadInt32();
    }
    club.TransferAI.Setup(club.squad, FormationHelperFactory.GetFormationHelper(club.TeamFormation));
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_Club()
    : base(typeof (Club))
  {
  }
}
