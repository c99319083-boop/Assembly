// Decompiled with JetBrains decompiler
// Type: ES2UserType_YouthManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ES2UserType_YouthManager : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    YouthManager youthManager = (YouthManager) obj;
    writer.writer.Write(youthManager.NewPromotedYouthPlayers);
    writer.Write<YouthPlayer>(youthManager.CurrentIntakePlayers);
    writer.writer.Write(youthManager.NextTemporaryPlayerId);
    writer.Write<int>(youthManager.SignedYouthPlayers);
    writer.writer.Write(youthManager.YouthThisIntake);
    writer.WriteDate(youthManager.NextYouthIntakeDate);
    writer.Write<int, PredictedPotential>(youthManager.YouthPlayerPredictions);
  }

  public override object Read(ES2Reader reader)
  {
    YouthManager c = new YouthManager();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    YouthManager youthManager = (YouthManager) c;
    youthManager.NewPromotedYouthPlayers = reader.reader.ReadInt32();
    if (Save.SaveVersion < Save.SaveVersions.YouthAcademy)
    {
      List<PlayerData> playerDataList = reader.ReadList<PlayerData>();
      for (int index = 0; index < playerDataList.Count; ++index)
      {
        YouthPlayer youthPlayer = new YouthPlayer(playerDataList[index], DateTime.MinValue);
        youthManager.CurrentIntakePlayers.Add(youthPlayer);
      }
    }
    else
      youthManager.CurrentIntakePlayers = reader.ReadList<YouthPlayer>();
    youthManager.NextTemporaryPlayerId = reader.reader.ReadInt32();
    youthManager.SignedYouthPlayers = reader.ReadList<int>();
    youthManager.YouthThisIntake = reader.reader.ReadInt32();
    youthManager.NextYouthIntakeDate = reader.ReadDateTime();
    youthManager.YouthPlayerPredictions = reader.ReadDictionary<int, PredictedPotential>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_YouthManager()
    : base(typeof (YouthManager))
  {
  }
}
