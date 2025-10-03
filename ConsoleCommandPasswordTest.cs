// Decompiled with JetBrains decompiler
// Type: ConsoleCommandPasswordTest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ConsoleCommandPasswordTest(
  string command,
  string help,
  bool displayinhelp,
  string[] AbstractedCommands) : ConsoleCommand(command, help, displayinhelp, AbstractedCommands)
{
  private string user;

  public override void ExecuteCommand(Console console, string[] args)
  {
    base.ExecuteCommand(console, args);
    if (args.Length == 2 && args[1] != "?")
    {
      console.isPasswordLine = true;
      console.ReadLine(new ReadlineCallback(this.ValidatePassword));
      this.user = args[1];
      console.WriteLine("Enter password: (Hint it is: 'asd123')");
    }
    else
      this.HelpCommand(console);
  }

  public override void HelpCommand(Console console)
  {
    base.HelpCommand(console);
    console.WriteLine("format: 'login user' afterwards you will be asked for a password.");
  }

  private void ValidatePassword(Console console, string pass)
  {
    if (pass == "asd123")
      console.WriteLine($"Logged in for user was correct! Welcome {this.user}!");
    else
      console.WriteLine("Logged in was wrong!");
    console.isPasswordLine = false;
  }
}
