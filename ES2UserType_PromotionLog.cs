// Decompiled with JetBrains decompiler
// Type: ES2UserType_PromotionLog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PromotionLog : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PromotionLog promotionLog = (PromotionLog) obj;
    writer.Write<short>(promotionLog.PromotedClubIds);
    writer.Write<short>(promotionLog.RelegatedClubIds);
    writer.Write<short>(promotionLog.AllLeaguePositions);
  }

  public override object Read(ES2Reader reader)
  {
    PromotionLog c = new PromotionLog();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PromotionLog promotionLog = (PromotionLog) c;
    promotionLog.PromotedClubIds = reader.ReadArray<short>();
    promotionLog.RelegatedClubIds = reader.ReadArray<short>();
    promotionLog.AllLeaguePositions = reader.ReadList<short>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PromotionLog()
    : base(typeof (PromotionLog))
  {
  }
}
