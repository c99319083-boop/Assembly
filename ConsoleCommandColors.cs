// Decompiled with JetBrains decompiler
// Type: ConsoleCommandColors
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class ConsoleCommandColors(
  string command,
  string help,
  bool displayinhelp,
  string[] AbstractedCommands) : ConsoleCommand(command, help, displayinhelp, AbstractedCommands)
{
  public override void ExecuteCommand(Console console, string[] args)
  {
    base.ExecuteCommand(console, args);
    if (args.Length == 3 && args[1].Length == 6 && args[2].Length == 6)
    {
      console.SetTextColor((Color) new Color32(Convert.ToByte(args[1].Substring(0, 2), 16 /*0x10*/), Convert.ToByte(args[1].Substring(2, 2), 16 /*0x10*/), Convert.ToByte(args[1].Substring(4, 2), 16 /*0x10*/), byte.MaxValue));
      console.SetBackgroundColor((Color) new Color32(Convert.ToByte(args[2].Substring(0, 2), 16 /*0x10*/), Convert.ToByte(args[2].Substring(2, 2), 16 /*0x10*/), Convert.ToByte(args[2].Substring(4, 2), 16 /*0x10*/), byte.MaxValue));
    }
    else if (args.Length == 2 && args[1].Length == 6)
      console.SetTextColor((Color) new Color32(Convert.ToByte(args[1].Substring(0, 2), 16 /*0x10*/), Convert.ToByte(args[1].Substring(2, 2), 16 /*0x10*/), Convert.ToByte(args[1].Substring(4, 2), 16 /*0x10*/), byte.MaxValue));
    else
      this.HelpCommand(console);
  }

  public override void HelpCommand(Console console)
  {
    console.WriteLine($"{this.command}: {this.help}\nThe colors are represented with 6 hex numbers (RGB). The format is color {{Foreground}} {{background}} where background is optional. typing 'color 00ff00 000000' provides green text on a black background.");
  }
}
