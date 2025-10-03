// Decompiled with JetBrains decompiler
// Type: ES2UserType_InternationalController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_InternationalController : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    InternationalController internationalController = (InternationalController) obj;
    writer.Write<ManagedAssociation>(internationalController.ManagedAssociation);
    writer.Write<int, InternationalPlayer>(internationalController.PlayerController.InternationalPlayers);
    writer.Write<int>(internationalController.PlayerController.InternationalRetiree);
    writer.Write<int, InternationalManager>(internationalController.ManagerController.InternationalManagers);
    writer.Write<InternationalManagerHiringScheduler>(internationalController.ManagerController.HiringScheduler);
  }

  public override object Read(ES2Reader reader)
  {
    InternationalController c = new InternationalController();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    InternationalController internationalController = (InternationalController) c;
    internationalController.ManagedAssociation = reader.Read<ManagedAssociation>();
    internationalController.PlayerController.InternationalPlayers = reader.ReadDictionary<int, InternationalPlayer>();
    internationalController.PlayerController.InternationalRetiree = reader.ReadList<int>();
    internationalController.ManagerController.InternationalManagers = reader.ReadDictionary<int, InternationalManager>();
    internationalController.ManagerController.HiringScheduler = reader.Read<InternationalManagerHiringScheduler>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_InternationalController()
    : base(typeof (InternationalController))
  {
  }
}
