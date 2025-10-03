// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerConcernsManagedClub
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Linq;

#nullable disable
public class ES2UserType_PlayerConcernsManagedClub : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerConcernsManagedClub concernsManagedClub = (PlayerConcernsManagedClub) obj;
    writer.Write<PlayerConcernPlayerFormExtra>(concernsManagedClub.PlayerFormExtra);
    writer.Write<PlayerConcernGameTime>(concernsManagedClub.PlayerGameTime);
    writer.writer.Write(concernsManagedClub.ManagerRelationship.Concern);
    writer.Write<PlayerConcernSquadStatusExtra>(concernsManagedClub.ContractSquadStatusExtra);
    writer.Write<EventMoraleModifier>(concernsManagedClub.MoraleModifiers);
    writer.writer.Write(concernsManagedClub.PlayerMemory.RefusalCount);
    writer.writer.Write(concernsManagedClub.PlayerMemory.BrokenPromiseCount);
    writer.Write<int>(concernsManagedClub.PlayerMemory.PastEvents.ToList<int>());
    writer.Write<int, DateTime>(concernsManagedClub.ConcernUnpauseDate);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerConcernsManagedClub c = new PlayerConcernsManagedClub();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerConcernsManagedClub data = (PlayerConcernsManagedClub) c;
    data.PlayerFormExtra = reader.Read<PlayerConcernPlayerFormExtra>();
    data.PlayerGameTime = reader.Read<PlayerConcernGameTime>();
    data.ManagerRelationship.Concern = reader.reader.ReadSByte();
    data.ContractSquadStatusExtra = reader.Read<PlayerConcernSquadStatusExtra>();
    data.MoraleModifiers = reader.ReadList<EventMoraleModifier>();
    data.PlayerMemory.RefusalCount = reader.reader.ReadInt32();
    data.PlayerMemory.BrokenPromiseCount = reader.reader.ReadInt32();
    reader.ReadList<int>().ForEach((Action<int>) (x => data.PlayerMemory.PastEvents.Enqueue(x)));
    data.ConcernUnpauseDate = reader.ReadDictionary<int, DateTime>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerConcernsManagedClub()
    : base(typeof (PlayerConcernsManagedClub))
  {
  }
}
