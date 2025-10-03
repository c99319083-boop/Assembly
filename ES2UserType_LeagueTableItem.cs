// Decompiled with JetBrains decompiler
// Type: ES2UserType_LeagueTableItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_LeagueTableItem : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    LeagueTableItem leagueTableItem = (LeagueTableItem) obj;
    writer.writer.Write(leagueTableItem.ClubId);
    writer.writer.Write(leagueTableItem.GamesPld);
    writer.writer.Write(leagueTableItem.GamesWon);
    writer.writer.Write(leagueTableItem.GamesDrawn);
    writer.writer.Write(leagueTableItem.GoalsFor);
    writer.writer.Write(leagueTableItem.GoalsAgainst);
    writer.Write<FormString>(leagueTableItem.FormString);
    writer.writer.Write(leagueTableItem.AttendanceTotal);
  }

  public override object Read(ES2Reader reader)
  {
    LeagueTableItem c = new LeagueTableItem();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    LeagueTableItem leagueTableItem = (LeagueTableItem) c;
    leagueTableItem.ClubId = reader.reader.ReadInt16();
    leagueTableItem.GamesPld = reader.reader.ReadByte();
    leagueTableItem.GamesWon = reader.reader.ReadByte();
    leagueTableItem.GamesDrawn = reader.reader.ReadByte();
    leagueTableItem.GoalsFor = reader.reader.ReadInt16();
    leagueTableItem.GoalsAgainst = reader.reader.ReadInt16();
    if (Save.saveVersion >= 9)
      leagueTableItem.FormString = reader.Read<FormString>();
    else
      leagueTableItem.FormString.StringToCharArray(reader.reader.ReadString());
    leagueTableItem.AttendanceTotal = reader.reader.ReadDouble();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_LeagueTableItem()
    : base(typeof (LeagueTableItem))
  {
  }
}
