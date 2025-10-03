// Decompiled with JetBrains decompiler
// Type: ES2UserType_InternationalPlayerStatusInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_InternationalPlayerStatusInfo : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    InternationalPlayerStatusInfo playerStatusInfo = (InternationalPlayerStatusInfo) obj;
    writer.writer.Write(playerStatusInfo.PlayerId);
    writer.writer.Write(playerStatusInfo.shirtNum);
    writer.writer.Write(playerStatusInfo.Fitness);
    writer.writer.Write(playerStatusInfo.moraleBoost);
    writer.Write<PlayerTeamCohesion>(playerStatusInfo.cohesion);
  }

  public override object Read(ES2Reader reader)
  {
    InternationalPlayerStatusInfo c = new InternationalPlayerStatusInfo();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    InternationalPlayerStatusInfo playerStatusInfo = (InternationalPlayerStatusInfo) c;
    playerStatusInfo.PlayerId = reader.reader.ReadInt32();
    playerStatusInfo.shirtNum = reader.reader.ReadByte();
    playerStatusInfo.Fitness = reader.reader.ReadByte();
    playerStatusInfo.moraleBoost = reader.reader.ReadByte();
    playerStatusInfo.cohesion = (PlayerTeamCohesion) reader.Read<InternationalPlayerTeamCohesion>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_InternationalPlayerStatusInfo()
    : base(typeof (InternationalPlayerStatusInfo))
  {
  }
}
