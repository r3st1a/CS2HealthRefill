using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Admin;

namespace CS2HealthRefill;

[MinimumApiVersion(80)]
public class HealthRefill : BasePlugin
{
    public override string ModuleName => "可控击杀回血插件";
    public override string ModuleVersion => "1.1.0";
    public override string ModuleAuthor => "coder";

    // --- 全局控制变量 ---
    private bool IsEnabled = true;          // 插件总开关
    private int NormalHealAmount = 15;      // 普通击杀回血量
    private int HeadshotHealAmount = 25;    // 爆头击杀回血量

    public override void Load(bool hotReload)
    {
        Console.WriteLine("[HealthRefill] 动态可控回血插件已加载！");
    }

    // ==================== 1. 核心回血逻辑 ====================
    [GameEventHandler]
    public HookResult OnPlayerDeath(EventPlayerDeath @event, GameEventInfo info)
    {
        // 如果插件被关闭，直接跳过不执行
        if (!IsEnabled) return HookResult.Continue;

        var killer = @event.Attacker;
        if (killer == null || !killer.IsValid || killer.PlayerPawn.Value == null)
            return HookResult.Continue;

        var victim = @event.Userid;
        if (victim == null || killer == victim)
            return HookResult.Continue;

        // 根据当前的变量动态决定回血量
        int healAmount = @event.Headshot ? HeadshotHealAmount : NormalHealAmount; 

        // 如果回血量被管理员设为了 0，就不执行后续逻辑
        if (healAmount <= 0) return HookResult.Continue;

        var pawn = killer.PlayerPawn.Value;
        pawn.Health = Math.Min(pawn.MaxHealth, pawn.Health + healAmount);
        
        Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iHealth");
        
        killer.PrintToChat($" \x04[回血]\x01 你击杀了敌人，恢复了 \x02{healAmount}\x01 点生命值！");

        return HookResult.Continue;
    }

    // ==================== 2. 聊天命令控制 ====================

    // 命令 1：!hp_toggle -> 切换功能开关（仅限拥有 Root 权限的管理员）
    // 在游戏内输入 !hp_toggle 或在控制台输入 css_hp_toggle 触发
    [ConsoleCommand("css_hp_toggle", "切换击杀回血功能的开启与关闭")]
    [RequiresPermissions("@css/root")] 
    public void OnToggleCommand(CCSPlayerController? player, CommandInfo command)
    {
        IsEnabled = !IsEnabled;
        string status = IsEnabled ? "\x04已开启\x01" : "\x02已关闭\x01";
        
        // 全服广播通知
        Server.PrintToChatAll($" \x04[系统]\x01 管理员更改了设置，击杀回血功能 {status}！");
    }

    // 命令 2：!hp_set <普通回血> <爆头回血> -> 设置回复血量
    // 示例：!hp_set 20 40
    [ConsoleCommand("css_hp_set", "设置普通击杀和爆头击杀的回复血量")]
    [RequiresPermissions("@css/root")]
    public void OnSetAmountCommand(CCSPlayerController? player, CommandInfo command)
    {
        // 检查参数数量（command.ArgCount 包含命令本身，所以判断是否小于 3）
        if (command.ArgCount < 3)
        {
            player?.PrintToChat(" \x02[错误]\x01 用法错误！正确格式: \x04!hp_set <普通回血> <爆头回血>\x01");
            return;
        }

        // 解析输入的字符串为整数
        if (int.TryParse(command.GetArg(1), out int normal) && int.TryParse(command.GetArg(2), out int hs))
        {
            NormalHealAmount = normal;
            HeadshotHealAmount = hs;

            Server.PrintToChatAll($" \x04[系统]\x01 回血数值已更新！当前：普通击杀 +\x05{NormalHealAmount}\x01 HP，爆头 +\x05{HeadshotHealAmount}\x01 HP。");
        }
        else
        {
            player?.PrintToChat(" \x02[错误]\x01 请输入合法的数字！");
        }
    }
}