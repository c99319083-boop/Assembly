// Decompiled with JetBrains decompiler
// Type: APaymentHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class APaymentHelper
{
  public class PayResult
  {
    public const string PAY_SUCCESS = "0";
    public const string PAY_FAILURE = "1";
    public const string PAY_ORDER_NO = "2";
  }

  public class LoginResult
  {
    public const string LOGOUT = "0";
    public const string LOGIN_SUCCESS = "1";
    public const string LOGIN_FAILED = "2";
  }

  public class ExitResult
  {
    public const string SDKEXIT = "0";
    public const string SDKEXIT_NO_PROVIDE = "1";
  }
}
