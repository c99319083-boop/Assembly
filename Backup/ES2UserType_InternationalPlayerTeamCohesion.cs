// Decompiled with JetBrains decompiler
// Type: ES2UserType_InternationalPlayerTeamCohesion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_InternationalPlayerTeamCohesion : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    InternationalPlayerTeamCohesion playerTeamCohesion = (InternationalPlayerTeamCohesion) obj;
    writer.writer.Write(playerTeamCohesion.RGYBAmount);
    writer.writer.Write(playerTeamCohesion.MatchAmount);
    writer.writer.Write(playerTeamCohesion.TrainingAmount);
    writer.writer.Write(playerTeamCohesion.BoostAmount);
  }

  public override object Read(ES2Reader reader)
  {
    InternationalPlayerTeamCohesion c = new InternationalPlayerTeamCohesion();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    InternationalPlayerTeamCohesion playerTeamCohesion = (InternationalPlayerTeamCohesion) c;
    playerTeamCohesion.RGYBAmount = reader.reader.ReadSingle();
    playerTeamCohesion.MatchAmount = reader.reader.ReadSingle();
    playerTeamCohesion.TrainingAmount = reader.reader.ReadSingle();
    playerTeamCohesion.BoostAmount = reader.reader.ReadSingle();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_InternationalPlayerTeamCohesion()
    : base(typeof (InternationalPlayerTeamCohesion))
  {
  }
}
