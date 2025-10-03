// Decompiled with JetBrains decompiler
// Type: PlayerHiddenAttributes
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PlayerHiddenAttributes
{
  private static readonly Dictionary<byte, byte> HandlingPressureAgeIncrease = new Dictionary<byte, byte>()
  {
    {
      (byte) 22,
      (byte) 1
    },
    {
      (byte) 23,
      (byte) 1
    },
    {
      (byte) 24,
      (byte) 1
    },
    {
      (byte) 25,
      (byte) 1
    },
    {
      (byte) 26,
      (byte) 1
    }
  };
  public const int MinValue = 1;
  public const int MaxValue = 10;
  internal byte rawLoyalty;

  public byte AmbitionValue { get; set; }

  public AttributeDiscreteValue GetAmbition()
  {
    return this.GetAttributeDiscreteValue((int) this.AmbitionValue, 3, 8);
  }

  public byte HandlingPressureValue { get; set; }

  public AttributeDiscreteValue GetHandlingPressure()
  {
    return this.GetAttributeDiscreteValue((int) this.HandlingPressureValue, 3, 8);
  }

  public byte _loyaltyValue { get; set; }

  public byte GetLoyaltyValue(PlayerData playerData)
  {
    UnlockedManagerTraitData trait;
    return (int) playerData.ClubId == (int) Game.GetCurrentUserClubID() && ManagerTraitsController.Instance.TryGetTrait(TraitId.ManOfThePeople, out trait) ? (byte) Math.Clamp((float) this._loyaltyValue + trait.CurrentLevelData.AffectAmount, 1f, 10f) : this._loyaltyValue;
  }

  public AttributeDiscreteValue GetLoyalty(PlayerData playerData)
  {
    return this.GetAttributeDiscreteValue((int) this.GetLoyaltyValue(playerData), 3, 8);
  }

  private AttributeDiscreteValue GetAttributeDiscreteValue(
    int rawValue,
    int lowThreshold,
    int highThreshold)
  {
    if (rawValue <= lowThreshold)
      return AttributeDiscreteValue.Low;
    return rawValue >= highThreshold ? AttributeDiscreteValue.High : AttributeDiscreteValue.Medium;
  }

  public static void ProcessAnnual()
  {
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (!playerData.IsRetired)
      {
        byte pressureIncrement = PlayerHiddenAttributes.GetHandlingPressureIncrement((byte) playerData.Age);
        if (pressureIncrement > (byte) 0)
          playerData.HiddenAttributes.HandlingPressureValue += pressureIncrement;
      }
    }
  }

  public void Init(PlayerData playerData)
  {
    byte age = (byte) playerData.Age;
    this.AmbitionValue = this.GenerateAmbition((int) playerData.SupposedPotential);
    this._loyaltyValue = this.GenerateLoyalty((int) age);
    this.HandlingPressureValue = this.GenerateHandlingPressure(age);
  }

  public void InitRegen(PlayerData playerData)
  {
    RNG random = Game.instance.Random;
    this.AmbitionValue = (byte) random.GetRand(1, 10);
    this._loyaltyValue = (byte) random.GetRand(1, 10);
    this.HandlingPressureValue = this.GenerateHandlingPressure((byte) playerData.Age);
  }

  protected byte GenerateAmbition(int playerPotential)
  {
    return (byte) MathSM.Clamp<float>((float) ((double) (playerPotential - 50) / 5.0 + (double) Game.instance.Random.GetRand(0, 4) - 2.0), 1f, 10f);
  }

  protected byte GenerateHandlingPressure(byte playerAge)
  {
    int rand = Game.instance.Random.GetRand(1, 5);
    foreach (KeyValuePair<byte, byte> keyValuePair in PlayerHiddenAttributes.HandlingPressureAgeIncrease)
    {
      int key = (int) keyValuePair.Key;
      int num = (int) keyValuePair.Value;
      if ((int) playerAge >= key)
        rand += num;
    }
    return (byte) rand;
  }

  protected byte GenerateLoyalty(int playerAge)
  {
    RNG random = Game.instance.Random;
    return (byte) MathSM.Clamp<int>(playerAge >= 20 ? (playerAge >= 30 ? (int) this.rawLoyalty : (int) (byte) ((uint) this.rawLoyalty + (uint) random.GetRand(0, Math.Max(30 - playerAge, 10)))) : (int) (byte) random.GetRand(1, 10), 1, 10);
  }

  private static byte GetHandlingPressureIncrement(byte playerAge)
  {
    return PlayerHiddenAttributes.HandlingPressureAgeIncrease.ContainsKey(playerAge) ? PlayerHiddenAttributes.HandlingPressureAgeIncrease[playerAge] : (byte) 0;
  }
}
