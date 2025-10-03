// Decompiled with JetBrains decompiler
// Type: PlayerPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public enum PlayerPosition
{
  None = 0,
  GK = 1,
  DL = 2,
  DC = 4,
  DLC = 6,
  DR = 8,
  DRC = 12, // 0x0000000C
  Def = 14, // 0x0000000E
  DML = 16, // 0x00000010
  DMC = 32, // 0x00000020
  DMR = 64, // 0x00000040
  DM = 112, // 0x00000070
  AnyDef = 126, // 0x0000007E
  ML = 128, // 0x00000080
  MC = 256, // 0x00000100
  MR = 512, // 0x00000200
  Mid = 896, // 0x00000380
  AML = 1024, // 0x00000400
  AMC = 2048, // 0x00000800
  AMR = 4096, // 0x00001000
  AM = 7168, // 0x00001C00
  AnyMid = 8176, // 0x00001FF0
  FL = 8192, // 0x00002000
  Left = 9362, // 0x00002492
  FC = 16384, // 0x00004000
  Centre = 18724, // 0x00004924
  FR = 32768, // 0x00008000
  Right = 37448, // 0x00009248
  AnyFwd = 57344, // 0x0000E000
  AnyOutField = 65534, // 0x0000FFFE
  Any = 65535, // 0x0000FFFF
}
