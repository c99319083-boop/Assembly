// Decompiled with JetBrains decompiler
// Type: UnityEngine.Purchasing.Security.AppleStoreKitTestTangle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityEngine.Purchasing.Security;

public class AppleStoreKitTestTangle
{
  private static byte[] data = Convert.FromBase64String("Q5uzAvCpKTbAadEswFYXfTbSm9MFszCYYw7M9AXtnVjFmcCyLfxQwSo4BQ4BIo5Ajv8FCQkJDQgLigkH72foE+4FYMUtZst+AP1CA6ZyfDTbfhj6+GHkxWqRefFogoxAMMy1g4Ok/Ze4ATCrZnPDLlgCEumB2Xp+FRsJCfcMDTgLCQn3OAYOC10VBwkMCwQAW3xnem1DYXw5GTgHDgtdDDiKC3w4igpUqAsKCQoKCQk4BQ4BAgQAW3xnem1DYXw5GTgHDgtdDANvLbGjZDttpdDKknBAB+HEyS8FzsdwpFWyNldYI1QhhNXK3yIf1yq8QI7/BQkBCR4AW3xnem1DYXw4iglJrXYBhbI1NcV4X9Dl593Sf8CbDLXI3hVIll+xMJh/flraoEN4ZrBv/wUJCQMNCAuKCQkIugjoNPng4Wo4VzkZOAcOC10MCwQAW3xnem1DYT06Oz1SHwU8ODg7Oj85Pz06Oz1S3+xwoKegZa/J0mAlbsTHIQNYJOtofj9a5PekEVUEHSeCB/2BwN8jFZHzu4Jdl+cVILBXItl7lz1PP7NOhOl500JN+yURngteia5M5n1/U1sEAFt8Z3ptQ2F8OQM4AQ4LXQwOG8hPIEPjUskjAV4kraIBC3M6OdTgCfcMDAsKCow4Hg4LXRUtCQn3DATK8+5XGskKCwkICaszODE4Bw4LXcyhA7vHagfzvLT/04xWIONPBfnlW3xnem1DYXw4Fh8FOjg4PDg5OT8U5wGAcG3GifqFeu8PEmYuGv86uTgCDgAjDgkNDQ8LCzgFDgEijkCO479IiTWPNXhZ2cxVha3Ud2JQEtZ8ORk4Bw4LXQwCBABbfGd6bUNhfCR97kS5Gtv16xdWBXWwUN+odOx3CDiKCQIKigkJCNN3mDQkewfTny7HbDRliFE7hMI+DiIZE4VBxgD3bgpdWzkfOB0OASKOQI7/BQkBCR4AAzFEw0dmyLtXv52ysaBVQnyj52c5EpmIsbftBMM0swZMai7yDCG+QTkZOAcOC10MAwQAW3xnem1DYXw5Io5Ajv8FCQkDDQg4VzkZOAcOC11ro5+SI8si0Ni66d1SBTETZ28goY1wQMbIzRoZYgcEpicNwmdybHcoAzgBDgtdDA4bCl1bOR84HQ4BIo4ai96PcGWRtVa7AuiQxv7iy4ZlYRbkI5kNrzVH");
  private static int[] order = new int[45]
  {
    15,
    23,
    13,
    17,
    34,
    19,
    28,
    13,
    15,
    17,
    35,
    25,
    12,
    21,
    32 /*0x20*/,
    31 /*0x1F*/,
    31 /*0x1F*/,
    21,
    26,
    43,
    33,
    24,
    34,
    37,
    29,
    27,
    26,
    28,
    34,
    30,
    42,
    42,
    39,
    39,
    36,
    43,
    39,
    42,
    43,
    42,
    40,
    43,
    42,
    43,
    44
  };
  private static int key = 8;
  public static readonly bool IsPopulated = true;

  public static byte[] Data()
  {
    return !AppleStoreKitTestTangle.IsPopulated ? (byte[]) null : Obfuscator.DeObfuscate(AppleStoreKitTestTangle.data, AppleStoreKitTestTangle.order, AppleStoreKitTestTangle.key);
  }
}
