// Decompiled with JetBrains decompiler
// Type: UnityEngine.Purchasing.Security.GooglePlayTangle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityEngine.Purchasing.Security;

public class GooglePlayTangle
{
  private static byte[] data = Convert.FromBase64String("QHJKyi/XsoFXVSyjJXTjzh/BTGvydYasNu5L1aJI7iAeoKq7+AgvLGTn6ebWZOfs5GTn5+Y0UcJufZ4q1mTnxNbr4O/MYK5gEevn5+fj5uVIavHDy/n7WwAMRqwQ6OPExNO6sYEUeWj5lFtJvD2scz2/hBgxazkBQDikY0hGmyt4NyExS/FoBXvArO15y8m5TWW3Dlv+YEVWjwFSqwLsBX3R1r/a09UColrk0xF4PtbCXyufy9EtT7ET+DIkNGjsHZHeaT7+VSMbQ28FTuUoNKkmkxPbTCSfEiQbEGDL14Uesy0qVafSCMTO+MTshF2OAgnVlyXrECjeAwS3B5qcIXyvChkv4tIvEFzhu+pEJU7wqrx9QbnffXPX7qkXdLkZ8eTl5+bn");
  private static int[] order = new int[15]
  {
    6,
    5,
    5,
    6,
    9,
    10,
    10,
    9,
    12,
    9,
    11,
    11,
    13,
    13,
    14
  };
  private static int key = 230;
  public static readonly bool IsPopulated = true;

  public static byte[] Data()
  {
    return !GooglePlayTangle.IsPopulated ? (byte[]) null : Obfuscator.DeObfuscate(GooglePlayTangle.data, GooglePlayTangle.order, GooglePlayTangle.key);
  }
}
