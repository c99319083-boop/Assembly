// Decompiled with JetBrains decompiler
// Type: OptionsNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public abstract class OptionsNode : Node
{
  public List<NodeOption> Options { get; set; } = new List<NodeOption>();

  public int ChosenOption { get; set; } = -1;

  public virtual void Ignored()
  {
    throw new NotImplementedException("Ignored should only be called if an Event has overriden this method to execute some unique Ignored behaviour");
  }

  public bool HasTimedOut(DateTime timeOutDate)
  {
    return Game.instance.CurrentDate > timeOutDate && App.instance.ui.g_currentscreen != 26;
  }

  public string GetOptionTextFromChosenOption()
  {
    for (int index = 0; index < this.Options.Count; ++index)
    {
      if (this.Options[index].OptionID == this.ChosenOption)
        return this.Options[index].OptionText;
    }
    return string.Empty;
  }
}
