// Decompiled with JetBrains decompiler
// Type: AttributeSearch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class AttributeSearch
{
  private const int DefaultMinValue = 50;
  private const int DefaultMaxValue = 100;
  public int attributeID;
  public int minimumValue;
  public int maximumValue;

  public AttributeSearch()
  {
  }

  public AttributeSearch(int attributeID)
  {
    this.attributeID = attributeID;
    this.minimumValue = 50;
    this.maximumValue = 100;
  }
}
