// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.ProductBackgrounds
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

[CreateAssetMenu(fileName = "Product Backgrounds", menuName = "UI/Shop/Product Backgrounds")]
public class ProductBackgrounds : ScriptableObject
{
  [SerializeField]
  private List<ProductBackground> productBackgrounds = new List<ProductBackground>();

  public ProductBackground GetProductBackground(string backgroundID)
  {
    return this.productBackgrounds.Where<ProductBackground>((Func<ProductBackground, bool>) (x => x.backgroundID == backgroundID)).FirstOrDefault<ProductBackground>();
  }
}
