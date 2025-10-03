// Decompiled with JetBrains decompiler
// Type: MessageCup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class MessageCup
{
  public int CupDataID { get; set; }

  public CountryAssociationID AssocID { get; set; }

  public string Name { get; set; } = "";

  public int CurrentRound { get; set; }

  public MessageCup()
  {
  }

  public MessageCup(Cup cup)
  {
    this.CupDataID = cup.CupDataID;
    this.AssocID = cup.AssocID;
    this.Name = cup.Name;
    this.CurrentRound = (int) cup.CurrentRound;
  }
}
