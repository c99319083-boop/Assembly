// Decompiled with JetBrains decompiler
// Type: MatchMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class MatchMessage
{
  public FixtureMessage FixtureMessage { get; set; } = new FixtureMessage();

  public byte Formation { get; set; }

  public FirstFixtureDetails MessageImportantFixture { get; set; } = new FirstFixtureDetails();

  public MessageCup MessageCup { get; set; } = new MessageCup();

  public int PrizeMoney { get; set; } = -1;

  public CompetitionID CompetitionId { get; set; } = CompetitionID.None;
}
