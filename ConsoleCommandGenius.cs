// Decompiled with JetBrains decompiler
// Type: ConsoleCommandGenius
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class ConsoleCommandGenius(
  string command,
  string help,
  bool displayinhelp,
  string[] AbstractedCommands) : ConsoleCommand(command, help, displayinhelp, AbstractedCommands)
{
  private int guesses;
  private int number;

  public override void ExecuteCommand(Console console, string[] args)
  {
    base.ExecuteCommand(console, args);
    this.guesses = 0;
    this.number = Random.Range(1, 100);
    console.ReadLine(new ReadlineCallback(this.guessentered));
    console.WriteLine("Are you a genius? try to guess the number I'm thinking of between 1 and 100! :)");
  }

  private void guessentered(Console console, string input)
  {
    int result = 0;
    if (int.TryParse(input, out result))
    {
      if (result == this.number)
      {
        console.WriteLine($"You got it! In \"only\" {this.guesses.ToString()} tries! :)");
        return;
      }
      if (result > this.number)
        console.WriteLine("The number is smaller!");
      else if (result < this.number)
        console.WriteLine("The number is larger!");
      ++this.guesses;
    }
    else
      console.WriteLine("Only numbers can be entered!");
    console.ReadLine(new ReadlineCallback(this.guessentered));
  }
}
