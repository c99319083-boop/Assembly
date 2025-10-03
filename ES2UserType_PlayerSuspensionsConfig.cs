// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerSuspensionsConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerSuspensionsConfig : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerSuspensionsConfig suspensionsConfig = (PlayerSuspensionsConfig) obj;
    writer.writer.Write(suspensionsConfig.RedCardBanLength);
    writer.writer.Write(suspensionsConfig.TwoYellowCardInMatchBanLength);
    writer.writer.Write(suspensionsConfig.NumYellowCardsForBan);
    writer.writer.Write(suspensionsConfig.YellowCardsBanLength);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerSuspensionsConfig c = new PlayerSuspensionsConfig();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerSuspensionsConfig suspensionsConfig = (PlayerSuspensionsConfig) c;
    suspensionsConfig.RedCardBanLength = reader.reader.ReadInt32();
    suspensionsConfig.TwoYellowCardInMatchBanLength = reader.reader.ReadInt32();
    suspensionsConfig.NumYellowCardsForBan = reader.reader.ReadInt32();
    suspensionsConfig.YellowCardsBanLength = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerSuspensionsConfig()
    : base(typeof (PlayerSuspensionsConfig))
  {
  }
}
