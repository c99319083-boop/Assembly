// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerTeamCohesion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerTeamCohesion : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerTeamCohesion playerTeamCohesion = (PlayerTeamCohesion) obj;
    writer.writer.Write(playerTeamCohesion.RGYBAmount);
    writer.writer.Write(playerTeamCohesion.MatchAmount);
    writer.writer.Write(playerTeamCohesion.TrainingAmount);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerTeamCohesion c = new PlayerTeamCohesion();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerTeamCohesion playerTeamCohesion = (PlayerTeamCohesion) c;
    playerTeamCohesion.RGYBAmount = reader.reader.ReadSingle();
    playerTeamCohesion.MatchAmount = reader.reader.ReadSingle();
    playerTeamCohesion.TrainingAmount = reader.reader.ReadSingle();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerTeamCohesion()
    : base(typeof (PlayerTeamCohesion))
  {
  }
}
