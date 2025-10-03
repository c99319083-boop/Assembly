// Decompiled with JetBrains decompiler
// Type: TacticChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
[Flags]
public enum TacticChange
{
  None = 0,
  Defensive = 1,
  Attacking = 2,
  SwapPlayer = 4,
  Sub = 8,
  HumanInitiated = 16, // 0x00000010
}
