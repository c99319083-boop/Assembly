// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerStatusInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerStatusInfo : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerStatusInfo playerStatusInfo = (PlayerStatusInfo) obj;
    writer.writer.Write(playerStatusInfo.shirtNum);
    writer.writer.Write(playerStatusInfo.Fitness);
    writer.writer.Write(playerStatusInfo.moraleBoost);
    writer.WriteDate(playerStatusInfo.moraleBoostDate);
    writer.writer.Write(playerStatusInfo.firstTeam);
    writer.writer.Write(playerStatusInfo.RetirementWarned);
    writer.WriteDate(playerStatusInfo.lastBidDate);
    writer.writer.Write(playerStatusInfo.IsInstantPurchase);
    writer.Write<PlayerTeamCohesion>(playerStatusInfo.Cohesion);
    writer.Write<PlayerConcernsManagedClub>(playerStatusInfo.Concerns);
    writer.writer.Write((int) playerStatusInfo.ExpectedSquadStatus);
    writer.writer.Write(playerStatusInfo.AbsentFromSquad);
    writer.WriteDate(playerStatusInfo.LastEventDate);
    writer.writer.Write(playerStatusInfo.PreTrainingFitness);
    writer.writer.Write(playerStatusInfo.PreTrainingCohesion);
    writer.writer.Write(playerStatusInfo.PreTrainingRating);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerStatusInfo c = new PlayerStatusInfo();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerStatusInfo playerStatusInfo = (PlayerStatusInfo) c;
    playerStatusInfo.shirtNum = reader.reader.ReadByte();
    playerStatusInfo.Fitness = reader.reader.ReadByte();
    if (Save.saveVersion <= 9)
    {
      int num = (int) reader.reader.ReadByte();
    }
    playerStatusInfo.moraleBoost = reader.reader.ReadByte();
    playerStatusInfo.moraleBoostDate = reader.ReadDateTime();
    playerStatusInfo.firstTeam = reader.reader.ReadBoolean();
    playerStatusInfo.RetirementWarned = reader.reader.ReadBoolean();
    playerStatusInfo.lastBidDate = reader.ReadDateTime();
    playerStatusInfo.IsInstantPurchase = reader.reader.ReadBoolean();
    playerStatusInfo.Cohesion = reader.Read<PlayerTeamCohesion>();
    playerStatusInfo.Concerns = reader.Read<PlayerConcernsManagedClub>();
    playerStatusInfo.ExpectedSquadStatus = (ePlayerSquadStatus) reader.reader.ReadInt32();
    playerStatusInfo.AbsentFromSquad = reader.reader.ReadBoolean();
    playerStatusInfo.LastEventDate = reader.ReadDateTime();
    if (Save.SaveVersion < Save.SaveVersions.TrainingReports)
      return;
    playerStatusInfo.PreTrainingFitness = reader.reader.ReadByte();
    playerStatusInfo.PreTrainingCohesion = reader.reader.ReadInt32();
    playerStatusInfo.PreTrainingRating = reader.reader.ReadDouble();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerStatusInfo()
    : base(typeof (PlayerStatusInfo))
  {
  }
}
