// Decompiled with JetBrains decompiler
// Type: ES2UserType_ManagedAssociation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System;

#nullable disable
public class ES2UserType_ManagedAssociation : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ManagedAssociation managedAssociation = (ManagedAssociation) obj;
    writer.writer.Write((int) managedAssociation.AssociationID);
    writer.Write<cTactics>(managedAssociation.CurrentTactics);
    writer.Write<int, InternationalPlayerStatusInfo>(managedAssociation.PlayerStatus);
    writer.writer.Write(managedAssociation.RequiresSquadSelection);
    writer.writer.Write(managedAssociation.AssignedInitialTactics);
  }

  public override object Read(ES2Reader reader)
  {
    ManagedAssociation c = new ManagedAssociation();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ManagedAssociation managedAssociation = (ManagedAssociation) c;
    managedAssociation.AssociationID = (CountryAssociationID) reader.reader.ReadInt32();
    managedAssociation.CurrentTactics = reader.Read<cTactics>();
    managedAssociation.PlayerStatus = reader.ReadDictionary<int, InternationalPlayerStatusInfo>();
    managedAssociation.RequiresSquadSelection = reader.reader.ReadBoolean();
    if (Save.saveVersion >= 5)
      managedAssociation.AssignedInitialTactics = reader.reader.ReadBoolean();
    else
      managedAssociation.AssignedInitialTactics = true;
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ManagedAssociation()
    : base(typeof (ManagedAssociation))
  {
  }
}
