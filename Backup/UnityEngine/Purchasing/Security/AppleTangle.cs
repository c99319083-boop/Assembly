// Decompiled with JetBrains decompiler
// Type: UnityEngine.Purchasing.Security.AppleTangle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityEngine.Purchasing.Security;

public class AppleTangle
{
  private static byte[] data = Convert.FromBase64String("3U/fiK8dOqNR/XRmVL5OaK4GX4UmOjN2BDk5InYVF2ZIQVtmYGZiZCxm1FcgZlhQVQNLWVdXqVJSVVRXODJ2NTk4Mj8iPzk4JXY5MHYjJTN80B7QoVtXV1NTVmY0Z11mX1BVAyY6M3YVMyQiPzA/NTciPzk4dhcjH44gyWVCM/chwp97VFVXVlf11FdZy2ulfR9+TJ6omOPvWI8ISoCdazHZXuJ2oZ36enY5JuBpV2ba4RWZn08kowtYgykJzaRzVewD2RsLW6c0OjN2JSI3ODI3JDJ2IjMkOyV2NxMoSRo9BsAX35IiNF1G1RfRZdzXL3Y3JSUjOzMldjc1NTMmIjc4NTPjbPuiWVhWxF3nd0B4IoNqW400QMPILFryEd0NgkBhZZ2SWRuYQj+HMmN1Qx1DD0vlwqGgysiZBuyXDgZJ09XTTc9rEWGk/80W2HqC58ZEjiI+OSQ/Ii9nQGZCUFUDUlVFWxcmUGZZUFUDS0VXV6lSU2ZVV1epZktrcDF23GU8oVvUmYi99XmvBTwNMnBmclBVA1JdRUsXJiY6M3YVMyQiU1ZV1FdZVmbUV1xU1FdXVrLH/19gzxp7LuG72s2KpSHNpCCEIWYZlzozdh84NXhncGZyUFUDUl1FSxcmD/FTXypBFgBHSCKF4d11bRH1gzljZGdiZmVgDEFbZWNmZGZvZGdiZv6KKHRjnHODj1mAPYL0cnVHoff6eBbwoREbKV4IZklQVQNLdVJOZkB2OTB2Ij4zdiI+Mzh2NyYmOj81N3K0vYfhJolZE7dxnKc7Lrux40FBj2Apl9EDj/HP72QUrY6DJ8go9wRm1FLtZtRV9fZVVFdUVFdUZltQX14IZtRXR1BVA0t2UtRXXmbUV1JmQGZCUFUDUlVFWxcmJjozdgQ5OSLnZg66DFJk2j7l2UuIMyWpMQgz6lJQRVQDBWdFZkdQVQNSXEVcFyYmSceNSBEGvVO7CC/Se71g9AEaA7rooiXNuIQyWZ0vGWKO9GivLqk9ntZCfYY/EcIgX6iiPdt4FvChERspenY1MyQiPzA/NTciM3YmOTo/NS/99SfEEQUDl/l5F+WurbUmm7D1GpY1ZSGhbFF6AL2MWXdYjOwlTxnjW1BffNAe0KFbV1dTU1ZV1FdXVgoiPzA/NTciM3Y0L3Y3OC92JjckIlG6K2/V3QV2hW6S5+nMGVw9qX2qdhUXZtRXdGZbUF980B7QoVtXV1fUV1ZQX3zQHtChNTJTV2bXpGZ8UFBVA0tYUkBSQn2GPxHCIF+ooj3beWbXlVBefVBXU1NRVFRm1+BM1+UEMzo/Nzg1M3Y5OHYiPj8ldjUzJCQ3NSI/NTN2JSI3IjM7MzgiJXhmdjc4MnY1MyQiPzA/NTciPzk4diYhIXg3JiY6M3g1OTt5NyYmOjM1NykX/s6vh5wwynI9R4b17bJNfJVJZWAMZjRnXWZfUFUDUlBFVAMFZ0XZJdc2kE0NX3nE5K4SHqY2bshDo159UFdTU1FUV0BIPiIiJiVseXkh4U3rxRRyRHyRWUvgG8oINZ4d1kFmR1BVA1JcRVwXJiY6M3YfODV4Zz8wPzU3Ij85OHYXIyI+OSQ/Ii9nBvzcg4yyqoZfUWHmIyN3");
  private static int[] order = new int[61]
  {
    16 /*0x10*/,
    6,
    28,
    43,
    6,
    6,
    27,
    22,
    21,
    19,
    42,
    25,
    40,
    23,
    18,
    20,
    49,
    27,
    29,
    56,
    42,
    29,
    48 /*0x30*/,
    43,
    52,
    48 /*0x30*/,
    54,
    31 /*0x1F*/,
    41,
    53,
    58,
    49,
    33,
    40,
    54,
    41,
    42,
    50,
    40,
    44,
    52,
    57,
    47,
    44,
    51,
    51,
    54,
    58,
    50,
    52,
    54,
    51,
    58,
    58,
    58,
    55,
    57,
    59,
    59,
    59,
    60
  };
  private static int key = 86;
  public static readonly bool IsPopulated = true;

  public static byte[] Data()
  {
    return !AppleTangle.IsPopulated ? (byte[]) null : Obfuscator.DeObfuscate(AppleTangle.data, AppleTangle.order, AppleTangle.key);
  }
}
