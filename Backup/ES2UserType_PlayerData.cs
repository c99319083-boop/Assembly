// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerData playerData = (PlayerData) obj;
    writer.writer.Write(playerData.StartRating);
    writer.writer.Write(playerData.CacheRating);
    writer.WriteDate(playerData.RespawnDate);
    writer.writer.Write(playerData.IsRespawned);
    writer.writer.Write(playerData.WikiId);
    writer.writer.Write((int) playerData.Status);
    writer.writer.Write(playerData.ClubId);
    writer.writer.Write(playerData.LoanParentClubId);
    writer.WriteDate(playerData.LastTransferDate);
    writer.writer.Write(playerData.PendingTransferExists);
    writer.writer.Write(playerData.StartInDecline);
    writer.writer.Write((int) playerData.SquadStatus);
    writer.writer.Write(playerData.SquadNo);
    if (playerData.Status != ePlayerStatus.RETIRED)
    {
      writer.Write<PlayerHiddenAttributes>(playerData.HiddenAttributes);
      writer.Write<PlayerConcernsManager>(playerData.Concerns);
      writer.Write<PlayerCareerStats>(playerData.CareerStats);
      writer.WriteDate(playerData.Contract.ExpiryDate);
      writer.writer.Write(playerData.Contract.Wage);
    }
    writer.writer.Write(playerData.Position);
    writer.writer.Write(playerData.PreferredPosition);
    writer.writer.Write(playerData.Description);
    writer.writer.Write(playerData.Foot);
    writer.writer.Write(playerData.Height);
    writer.writer.Write(playerData.Weight);
    writer.writer.Write(playerData.SupposedPotential);
    writer.writer.Write(playerData.GeneratedPotential);
    writer.writer.Write((byte) playerData.RGYBCode);
    writer.writer.Write(playerData.HairColour);
    writer.writer.Write(playerData.HairStyle);
    writer.writer.Write(playerData.SkinColour);
    writer.writer.Write(playerData.FacialHair);
    writer.writer.Write(playerData.AttributesRankVotes);
    writer.writer.Write(playerData.AttributesRank);
    writer.writer.Write(playerData.Id);
    writer.writer.Write(playerData.Forename);
    writer.writer.Write(playerData.Surname);
    writer.writer.Write((int) playerData.CountryDataId);
    writer.WriteDate(playerData.DateOfBirth);
    writer.writer.Write(playerData.photoFileName.UrlId);
    writer.writer.Write(playerData.photoFileName.FileName);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerData c = new PlayerData(true);
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerData playerData = (PlayerData) c;
    playerData.StartRating = reader.reader.ReadByte();
    playerData.CacheRating = reader.reader.ReadByte();
    playerData.RespawnDate = reader.ReadDateTime();
    playerData.IsRespawned = reader.reader.ReadBoolean();
    playerData.WikiId = reader.reader.ReadInt32();
    playerData.Status = (ePlayerStatus) reader.reader.ReadInt32();
    playerData.ClubId = reader.reader.ReadInt16();
    playerData.LoanParentClubId = reader.reader.ReadInt16();
    playerData.LastTransferDate = reader.ReadDateTime();
    playerData.PendingTransferExists = reader.reader.ReadBoolean();
    playerData.StartInDecline = reader.reader.ReadBoolean();
    playerData.SquadStatus = (ePlayerSquadStatus) reader.reader.ReadInt32();
    playerData.SquadNo = reader.reader.ReadByte();
    if (playerData.Status != ePlayerStatus.RETIRED)
    {
      playerData.HiddenAttributes = reader.Read<PlayerHiddenAttributes>();
      playerData.Concerns = reader.Read<PlayerConcernsManager>();
      playerData.CareerStats = reader.Read<PlayerCareerStats>();
      playerData.Contract = new PlayerContract()
      {
        ExpiryDate = reader.ReadDateTime(),
        Wage = reader.reader.ReadInt32()
      };
    }
    playerData.Position = reader.reader.ReadInt32();
    playerData.PreferredPosition = reader.reader.ReadInt32();
    playerData.Description = reader.reader.ReadByte();
    playerData.Foot = reader.reader.ReadByte();
    playerData.Height = reader.reader.ReadByte();
    playerData.Weight = reader.reader.ReadByte();
    playerData.SupposedPotential = reader.reader.ReadByte();
    playerData.GeneratedPotential = reader.reader.ReadByte();
    playerData.RGYBCode = (RGYBCode) reader.reader.ReadByte();
    playerData.HairColour = reader.reader.ReadByte();
    playerData.HairStyle = reader.reader.ReadByte();
    playerData.SkinColour = reader.reader.ReadByte();
    playerData.FacialHair = reader.reader.ReadByte();
    playerData.AttributesRankVotes = reader.reader.ReadByte();
    playerData.AttributesRank = reader.reader.ReadString();
    playerData.Id = reader.reader.ReadInt32();
    playerData.Forename = reader.reader.ReadString();
    playerData.Surname = reader.reader.ReadString();
    playerData.CountryDataId = (CountryAssociationID) reader.reader.ReadInt32();
    playerData.DateOfBirth = reader.ReadDateTime();
    playerData.photoFileName.UrlId = reader.reader.ReadInt32();
    playerData.photoFileName.FileName = reader.reader.ReadString();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerData()
    : base(typeof (PlayerData))
  {
  }
}
