// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerRespawnProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerRespawnProfile : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerRespawnProfile playerRespawnProfile = (PlayerRespawnProfile) obj;
    writer.writer.Write(playerRespawnProfile.firstRespawnPlayerId);
    writer.Write<int>(playerRespawnProfile.orderedAssociationIds);
    writer.writer.Write(playerRespawnProfile.lastassocrespawn);
    writer.Write<PlayerNationalityProfile>(playerRespawnProfile.origprofile);
    writer.Write<int>(playerRespawnProfile.origsummary);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerRespawnProfile c = new PlayerRespawnProfile();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerRespawnProfile playerRespawnProfile = (PlayerRespawnProfile) c;
    playerRespawnProfile.firstRespawnPlayerId = reader.reader.ReadInt32();
    playerRespawnProfile.orderedAssociationIds = reader.ReadList<int>();
    playerRespawnProfile.lastassocrespawn = reader.reader.ReadInt32();
    playerRespawnProfile.origprofile = reader.Read3DArray<PlayerNationalityProfile>();
    playerRespawnProfile.origsummary = reader.Read2DArray<int>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerRespawnProfile()
    : base(typeof (PlayerRespawnProfile))
  {
  }
}
