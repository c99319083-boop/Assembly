// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerConcernsManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerConcernsManager : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerConcernsManager playerConcernsManager = (PlayerConcernsManager) obj;
    writer.Write<PlayerConcernPlayerForm>(playerConcernsManager.PlayerForm);
    writer.Write<PlayerConcernContractWage>(playerConcernsManager.ContractWage);
    writer.Write<PlayerConcernSquadStatus>(playerConcernsManager.ContractSquadStatus);
    writer.Write<PlayerConcernClubResults>(playerConcernsManager.ClubResults);
    writer.Write<PlayerConcernClubStatus>(playerConcernsManager.ClubStatus);
    writer.Write<PlayerConcernColourCode>(playerConcernsManager.ColourCode);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerConcernsManager c = new PlayerConcernsManager();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerConcernsManager playerConcernsManager = (PlayerConcernsManager) c;
    playerConcernsManager.PlayerForm = reader.Read<PlayerConcernPlayerForm>();
    playerConcernsManager.ContractWage = reader.Read<PlayerConcernContractWage>();
    playerConcernsManager.ContractSquadStatus = reader.Read<PlayerConcernSquadStatus>();
    playerConcernsManager.ClubResults = reader.Read<PlayerConcernClubResults>();
    playerConcernsManager.ClubStatus = reader.Read<PlayerConcernClubStatus>();
    playerConcernsManager.ColourCode = reader.Read<PlayerConcernColourCode>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerConcernsManager()
    : base(typeof (PlayerConcernsManager))
  {
  }
}
