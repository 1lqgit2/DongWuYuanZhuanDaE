using System;
using System.Collections.Generic;
using UnityEngine;
using TandTBrothers.Utils;

/// <summary>
/// 原 Firebase Analytics 埋点封装。Firebase 已移除（只保留抖音平台），
/// 这里保留方法签名，仅在编辑器下打印日志，不再上报任何第三方平台。
/// </summary>
public class AnalyticHelper : SingletonMono<AnalyticHelper>
{
    public void Init()
    {
    }

    public static void LogEvent(string name, Dictionary<string, object> param = null)
    {
        try
        {
#if UNITY_EDITOR
            string log = "FirebaseEvent: " + name;
            if (param != null && param.Count > 0)
            {
                log += "{ ";
                foreach (var p in param)
                {
                    log += " " + p.Key + " : \"" + p.Value.ToString() + "\";";
                }
                log += " }";
            }
            Debug.Log(log);
#endif
        }
        catch (Exception ex)
        {
            Debug.Log(ex.Message);
        }
    }

    public void LogUserProperty(string param, string value)
    {
#if UNITY_EDITOR
        Debug.Log("EventUserProperty: { param: " + param + ", value: " + value + " }");
#endif
    }
}

public struct LOG_AD
{
    public const string iad_pause_retry = "iad_pause_retry";
    public const string iad_pause_home = "iad_pause_home";
    public const string iad_game_lose = "iad_game_lose";
    public const string iad_game_win = "iad_game_win";

    public const string iad_request = "iad_request";
    public const string iad_success = "iad_success";
    public const string iad_not_availiable = "iad_not_availiable";

    public const string rad_request = "rad_request";
    public const string rad_complete = "rad_complete";
    public const string rad_not_availiable = "rad_not_availiable";


    public const string iad_remove = "iad_fail";
    public const string rad_hack_request = "rad_hack_request";
    public const string rad_hack_complete = "rad_hack_complete";
    public const string rad_hack_fail = "rad_hack_fail";


    #region RAD
    // HOME
    public const string rad_h_currency = "rad_h_currency";
    public const string rad_h_currency_request = "rad_h_currency_request";
    public const string rad_h_currency_complete = "rad_h_currency_complete";
    public const string rad_h_currency_fail = "rad_h_currency_fail";

    // SHOP TRY CHARACTER
    public const string rad_shop_try = "rad_shop_try";
    public const string rad_shop_try_request = "rad_shop_try_request";
    public const string rad_shop_try_complete = "rad_shop_try_complete";
    public const string rad_shop_try_fail = "rad_shop_try_fail";
    // SHOP BUY CHARACTER
    public const string rad_shop_buy = "rad_shop_buy";
    public const string rad_shop_buy_request = "rad_shop_buy_request";
    public const string rad_shop_buy_complete = "rad_shop_buy_complete";
    public const string rad_shop_buy_fail = "rad_shop_buy_fail";

    // Game Win Popup COLLECT X3
    public const string rad_gw_collect = "rad_gw_collect";
    public const string rad_gw_collect_request = "rad_gw_collect_request";
    public const string rad_gw_collect_complete = "rad_gw_collect_complete";
    public const string rad_gw_collect_fail = "rad_gw_collect_fail";
    // RESULT UNLOCK CHARACTER
    public const string rad_gw_unlock = "rad_gw_unlock";
    public const string rad_gw_unlock_request = "rad_gw_unlock_request";
    public const string rad_gw_unlock_complete = "rad_gw_unlock_complete";
    public const string rad_gw_unlock_fail = "rad_gw_unlock_fail";
    // TRY CHARACTER
    public const string rad_try_character = "rad_try_character";
    public const string rad_try_character_request = "rad_try_character_request";
    public const string rad_try_character_complete = "rad_try_character_complete";
    public const string rad_try_character_fail = "rad_try_character_fail";
    // REVIVAL
    public const string rad_revived_request = "rad_revived_request";
    public const string rad_revived_complete = "rad_revived_complete";
    public const string rad_revived_fail = "rad_revived_fail";
    #endregion RAD
}
public struct LOG_APP
{
    public const string first_open = "first_visit";
    public const string open_game = "open_game";
    public const string version = "version";
}
