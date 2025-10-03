// Decompiled with JetBrains decompiler
// Type: ES2UserType_ScoutManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ScoutManager : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ScoutManager scoutManager = (ScoutManager) obj;
    writer.Write<int, Scout>(scoutManager.g_Scouts);
    writer.Write<ScoutSearch>(scoutManager.g_ScoutingSearch);
    writer.Write<ScoutSearch>(scoutManager.g_lastScoutSearch);
    writer.Write<int>(scoutManager.g_lastScoutCountries);
    writer.Write<int, ScoutedAttributesPlayer>(scoutManager.g_PlayersScouted);
  }

  public override object Read(ES2Reader reader)
  {
    ScoutManager c = new ScoutManager();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ScoutManager scoutManager = (ScoutManager) c;
    scoutManager.g_Scouts = reader.ReadDictionary<int, Scout>();
    scoutManager.g_ScoutingSearch = reader.ReadList<ScoutSearch>();
    scoutManager.g_lastScoutSearch = reader.Read<ScoutSearch>();
    scoutManager.g_lastScoutCountries = reader.ReadList<int>();
    scoutManager.g_PlayersScouted = reader.ReadDictionary<int, ScoutedAttributesPlayer>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ScoutManager()
    : base(typeof (ScoutManager))
  {
  }
}
