// Decompiled with JetBrains decompiler
// Type: RolesTranslationStore
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public static class RolesTranslationStore
{
  public const string KeeperDescKey = "p-role-gk";
  public const string ModernKeeperDescKey = "p-role-mk";
  public const string GeneralDefDescKey = "p-role-gdef";
  public const string StopperDescKey = "p-role-stop";
  public const string BallPlayingDefDescKey = "p-role-bpd";
  public const string FullBackDescKey = "p-role-fb";
  public const string WingBackDescKey = "p-role-wb";
  public const string GeneralMidDescKey = "p-role-gmid";
  public const string BoxToBoxDescKey = "p-role-b2b";
  public const string PlaymakerDescKey = "p-role-playmaker";
  public const string BallWinMidDescKey = "p-role-bwmid";
  public const string DeepLyingPlayDescKey = "p-role-dlp";
  public const string WideMidDescKey = "p-role-wmid";
  public const string WingerDescKey = "p-role-wing";
  public const string AdvPlayDescKey = "p-role-advplay";
  public const string SupportStrikeDescKey = "p-role-supportst";
  public const string GenForwardDescKey = "p-role-gfor";
  public const string TargetManDescKey = "p-role-target";
  public const string FinisherDescKey = "p-role-finish";
  public const string WideForwardDescKey = "p-role-wfor";
  public const string DeepLyingForwardDescKey = "p-role-dlf";

  public static string GetPlayerRoleDescription(Tactics.PlayerRoles role)
  {
    string playerRoleDescription;
    switch (role)
    {
      case Tactics.PlayerRoles.EMPTY:
        playerRoleDescription = "";
        break;
      case Tactics.PlayerRoles.KEEPER:
        playerRoleDescription = Translation.GetText("p-role-gk");
        break;
      case Tactics.PlayerRoles.MODERN_KEEPER:
        playerRoleDescription = Translation.GetText("p-role-mk");
        break;
      case Tactics.PlayerRoles.STOPPER:
        playerRoleDescription = Translation.GetText("p-role-stop");
        break;
      case Tactics.PlayerRoles.GENERAL_DEF:
        playerRoleDescription = Translation.GetText("p-role-gdef");
        break;
      case Tactics.PlayerRoles.BALL_PLAYING_DEF:
        playerRoleDescription = Translation.GetText("p-role-bpd");
        break;
      case Tactics.PlayerRoles.FULL_BACK:
        playerRoleDescription = Translation.GetText("p-role-fb");
        break;
      case Tactics.PlayerRoles.WING_BACK:
        playerRoleDescription = Translation.GetText("p-role-wb");
        break;
      case Tactics.PlayerRoles.BALL_WINNING_MID:
        playerRoleDescription = Translation.GetText("p-role-bwmid");
        break;
      case Tactics.PlayerRoles.DEEP_LYING_PLAYMAKER:
        playerRoleDescription = Translation.GetText("p-role-dlp");
        break;
      case Tactics.PlayerRoles.BOX_TO_BOX:
        playerRoleDescription = Translation.GetText("p-role-b2b");
        break;
      case Tactics.PlayerRoles.GENERAL_MID:
        playerRoleDescription = Translation.GetText("p-role-gmid");
        break;
      case Tactics.PlayerRoles.PLAYMAKER:
        playerRoleDescription = Translation.GetText("p-role-playmaker");
        break;
      case Tactics.PlayerRoles.WIDE_MID:
        playerRoleDescription = Translation.GetText("p-role-wmid");
        break;
      case Tactics.PlayerRoles.WINGER:
        playerRoleDescription = Translation.GetText("p-role-wing");
        break;
      case Tactics.PlayerRoles.ADV_PLAYMAKER:
        playerRoleDescription = Translation.GetText("p-role-advplay");
        break;
      case Tactics.PlayerRoles.SUPPORT_STRIKER:
        playerRoleDescription = Translation.GetText("p-role-supportst");
        break;
      case Tactics.PlayerRoles.TARGET_MAN:
        playerRoleDescription = Translation.GetText("p-role-target");
        break;
      case Tactics.PlayerRoles.FINISHER:
        playerRoleDescription = Translation.GetText("p-role-finish");
        break;
      case Tactics.PlayerRoles.WIDE_FORWARD:
        playerRoleDescription = Translation.GetText("p-role-wfor");
        break;
      case Tactics.PlayerRoles.DEEP_LYING_FORWARD:
        playerRoleDescription = Translation.GetText("p-role-dlf");
        break;
      case Tactics.PlayerRoles.GENERAL_FORWARD:
        playerRoleDescription = Translation.GetText("p-role-gfor");
        break;
      default:
        playerRoleDescription = StringBuilderHelper.MultiArgumentBuilder("NO TRANSLATION FOR ", role.ToString());
        break;
    }
    return playerRoleDescription;
  }
}
