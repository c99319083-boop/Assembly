// Decompiled with JetBrains decompiler
// Type: CommandSetup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Console))]
public class CommandSetup : MonoBehaviour
{
  private Console con;

  private void Start()
  {
    this.con = this.GetComponent<Console>();
    this.InitCommands();
  }

  public void InitCommands()
  {
    this.con.RegisterCommand((ConsoleCommand) new ConsoleCommandInvoke("help", "Shows thus help message.", true, new string[1]
    {
      "?"
    }, new CommandCallBack(this.con.DisplayCommands)));
    this.con.RegisterCommand((ConsoleCommand) new ConsoleCommandInvoke("cls", "Clears the console.", true, new string[1]
    {
      "clear"
    }, new CommandCallBack(this.con.ClearConsole)));
    this.con.RegisterCommand((ConsoleCommand) new ConsoleCommandArgsInvoke("echo", "Displays messages.", true, new string[0], new CommandArgsCallBack(this.Echo)));
    this.con.RegisterCommand((ConsoleCommand) new ConsoleCommandArgsInvoke("babble", "Displays messages a numbers of times, format: cmd number message.", true, new string[0], new CommandArgsCallBack(this.Babble)));
    this.con.RegisterCommand((ConsoleCommand) new ConsoleCommandColors("color", "Changes the color of the text and/or background.", true, new string[1]
    {
      "colour"
    }));
    this.con.RegisterCommand((ConsoleCommand) new ConsoleCommandGenius("genius", "Starts a game of genius.", true, new string[0]));
    this.con.RegisterCommand((ConsoleCommand) new ConsoleCommandPasswordTest("login", "Tests a login command.", true, new string[1]
    {
      "logon"
    }));
  }

  private void Echo(string[] args)
  {
    string output = "";
    for (int index = 1; index < args.Length; ++index)
      output = index != args.Length - 1 ? $"{output}{args[index]} " : output + args[index];
    this.con.WriteLine(output);
  }

  private void Babble(string[] args)
  {
    string output = "";
    int result = 0;
    if (args.Length >= 3 && int.TryParse(args[1], out result))
    {
      for (int index = 2; index < args.Length; ++index)
        output = index != args.Length - 1 ? $"{output}{args[index]} " : output + args[index];
      for (int index = 0; index < result; ++index)
        this.con.WriteLine(output);
    }
    else
      this.con.WriteLine("Displays messages a numbers of times, format: cmd number message.");
  }
}
