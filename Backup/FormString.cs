// Decompiled with JetBrains decompiler
// Type: FormString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class FormString
{
  public const int NumMatches = 6;

  public MatchResult[] Form { get; set; } = new MatchResult[6];

  public FormString() => this.Reset();

  public void AddResult(int club1Score, int club2Score)
  {
    for (int index = 5; index > 0; --index)
      this.Form[index] = this.Form[index - 1];
    MatchResult[] form = this.Form;
    int num = club1Score - club2Score;
    MatchResult matchResult = num < 0 ? MatchResult.Lose : (num != 0 ? MatchResult.Won : MatchResult.Draw);
    form[0] = matchResult;
  }

  public short PointsFromLast6Games
  {
    get
    {
      short pointsFromLast6Games = 0;
      for (int formElement = 0; formElement < 6; ++formElement)
        pointsFromLast6Games += this.ElementPoints(formElement);
      return pointsFromLast6Games;
    }
  }

  private short ElementPoints(int formElement)
  {
    short num;
    switch (this.Form[formElement])
    {
      case MatchResult.Won:
        num = (short) 3;
        break;
      case MatchResult.Draw:
        num = (short) 1;
        break;
      default:
        num = (short) 0;
        break;
    }
    return num;
  }

  public float RecentPointsPerGame
  {
    get
    {
      int num1 = 0;
      int num2 = 0;
      for (int formElement = 0; formElement < 6; ++formElement)
      {
        if (this.Form[formElement] != MatchResult.NotPlayed)
        {
          num2 += (int) this.ElementPoints(formElement);
          ++num1;
        }
      }
      return num1 > 0 ? (float) num2 / (float) num1 : 0.0f;
    }
  }

  public void Reset()
  {
    for (int index = 0; index < 6; ++index)
      this.Form[index] = MatchResult.NotPlayed;
  }

  public void StringToCharArray(string formString)
  {
    char[] charArray = formString.ToCharArray();
    int num = 0;
    for (int index1 = charArray.Length - 1; index1 >= 0 && num < this.Form.Length; --index1)
    {
      MatchResult[] form = this.Form;
      int index2 = num;
      MatchResult matchResult;
      switch (charArray[index1])
      {
        case 'D':
          matchResult = MatchResult.Draw;
          break;
        case 'L':
          matchResult = MatchResult.Lose;
          break;
        case 'W':
          matchResult = MatchResult.Won;
          break;
        default:
          matchResult = MatchResult.NotPlayed;
          break;
      }
      form[index2] = matchResult;
      ++num;
    }
  }
}
