// Decompiled with JetBrains decompiler
// Type: SponsorDetail
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class SponsorDetail
{
  internal bool ShouldGenerateSponsor => Sponsor.ShouldGenerateSponsors();

  internal int CurrentSponsorID
  {
    get => Game.instance.managedClub[Game.instance.g_currUser].CurrentSponsor.ID;
  }

  internal Sponsor CurrentSponsor
  {
    get => Game.instance.managedClub[Game.instance.g_currUser].CurrentSponsor;
  }

  internal SponsorData CurrentSponsorData { get; set; } = new SponsorData();
}
