// Decompiled with JetBrains decompiler
// Type: ES2UserType_TrainingPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_TrainingPlayer : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    TrainingPlayer trainingPlayer = (TrainingPlayer) obj;
    writer.writer.Write(trainingPlayer.DaysIncrease);
    writer.writer.Write(trainingPlayer.DeclineDecrease);
    writer.writer.Write(trainingPlayer.DeclineDelay);
  }

  public override object Read(ES2Reader reader)
  {
    TrainingPlayer c = new TrainingPlayer();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    TrainingPlayer trainingPlayer = (TrainingPlayer) c;
    if (Save.saveVersion < 7)
      reader.ReadArray<float>();
    trainingPlayer.DaysIncrease = reader.reader.ReadSingle();
    trainingPlayer.DeclineDecrease = reader.reader.ReadSingle();
    trainingPlayer.DeclineDelay = reader.reader.ReadSingle();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_TrainingPlayer()
    : base(typeof (TrainingPlayer))
  {
  }
}
