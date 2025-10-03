// Decompiled with JetBrains decompiler
// Type: TransferTierList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
public class TransferTierList
{
  public const int MinimumTransferTierOverseasBid = 7;

  public List<TransferTier> list { get; } = new List<TransferTier>();

  public int MaxTransferTier => this.list.Count - 1;

  public void Initialise()
  {
    List<TransferTierRec> items1 = Game.instance.sqLiteDataService.transferTierTbl.GetItems();
    List<SquadCompositionRec> items2 = Game.instance.sqLiteDataService.SquadCompositionTbl.GetItems();
    List<SquadU21CompositionRec> items3 = Game.instance.sqLiteDataService.SquadU21CompositionTbl.GetItems();
    for (int index = 0; index < items1.Count<TransferTierRec>(); ++index)
      this.list.Add(new TransferTier(items1[index], items2[index], items3[index]));
  }

  internal TransferTier Tier(int id)
  {
    if (id > 0 && id <= this.list.Count)
      return this.list[id - 1];
    List<TransferTier> list = this.list;
    return list[list.Count - 1];
  }

  internal byte CalculateTier(int squadValue)
  {
    byte tier = (byte) (this.list.Count - 1);
    foreach (TransferTier transferTier in this.list)
    {
      if (squadValue > transferTier.MinSquadValue)
      {
        tier = (byte) transferTier.Id;
        break;
      }
    }
    return tier;
  }

  internal bool RatingHighEnoughForOverseasBid(byte rating)
  {
    return (int) rating > this.Tier(7).MinimumPotential;
  }
}
