// Decompiled with JetBrains decompiler
// Type: ConsoleCommand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public abstract class ConsoleCommand
{
  public string command { get; protected set; }

  public string[] AbstractedCommands { get; private set; }

  public string help { get; protected set; }

  public bool displayInHelp { get; protected set; }

  public ConsoleCommand(
    string command,
    string help,
    bool displayinhelp,
    string[] AbstractedCommands)
  {
    this.command = command;
    this.help = help;
    this.displayInHelp = displayinhelp;
    this.AbstractedCommands = AbstractedCommands;
  }

  public virtual void ExecuteCommand(Console console, string[] args)
  {
    if (args.Length != 2 || !(args[1] == "?"))
      return;
    this.HelpCommand(console);
  }

  public virtual void HelpCommand(Console console)
  {
    console.WriteLine($"{this.command}: {this.help}");
  }
}
