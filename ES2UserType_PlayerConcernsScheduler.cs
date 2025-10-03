// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerConcernsScheduler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerConcernsScheduler : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerConcernsScheduler concernsScheduler = (PlayerConcernsScheduler) obj;
    writer.Write<ConcernsTriggerClubResults>(concernsScheduler.concernsTriggerClubResults);
    writer.Write<ConcernsTriggerClubStatus>(concernsScheduler.concernsTriggerClubStatus);
    writer.Write<ConcernsTriggerColourCode>(concernsScheduler.concernsTriggerColourCode);
    writer.Write<ConcernsTriggerContractWage>(concernsScheduler.concernsTriggerContractWage);
    writer.Write<ConcernsTriggerGameTime>(concernsScheduler.concernsTriggerGameTime);
    writer.Write<ConcernsTriggerPlayerForm>(concernsScheduler.concernsTriggerPlayerForm);
    writer.Write<ConcernsTriggerSquadStatus>(concernsScheduler.concernsTriggerSquadStatus);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerConcernsScheduler c = new PlayerConcernsScheduler();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerConcernsScheduler concernsScheduler = (PlayerConcernsScheduler) c;
    concernsScheduler.concernsTriggerClubResults = reader.Read<ConcernsTriggerClubResults>();
    concernsScheduler.concernsTriggerClubStatus = reader.Read<ConcernsTriggerClubStatus>();
    concernsScheduler.concernsTriggerColourCode = reader.Read<ConcernsTriggerColourCode>();
    concernsScheduler.concernsTriggerContractWage = reader.Read<ConcernsTriggerContractWage>();
    concernsScheduler.concernsTriggerGameTime = reader.Read<ConcernsTriggerGameTime>();
    concernsScheduler.concernsTriggerPlayerForm = reader.Read<ConcernsTriggerPlayerForm>();
    concernsScheduler.concernsTriggerSquadStatus = reader.Read<ConcernsTriggerSquadStatus>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerConcernsScheduler()
    : base(typeof (PlayerConcernsScheduler))
  {
  }
}
