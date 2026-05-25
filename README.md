# CS2HealthRefill

A simple, dynamic CS2 server plugin built with CounterStrikeSharp (.NET 8). 
一款基于 CounterStrikeSharp (.NET 8) 的轻量级、可动态控制的 CS2 社区服务器击杀回血与练枪辅助插件。

---

## 🚀 Features | 核心功能

* **Kill Reward (吸血机制):** Grants customizable health points back to the killer. Distributes different values for regular kills and headshots. (击杀敌人回复血量，支持单独配置普通击杀与爆头击杀的恢复数值，且支持同步 HUD 血量更新)。
* **Bot Spawn Enforcement:** Forces bots to spawn randomly across the map (`mp_bot_randomspawn 1`) even under **Custom Game Mode**, perfect for prefire and aim training. (强制修复自定义模式下 Bot 随机出生指令失效的问题，完美适合架设搜点或练枪服务器)。
* **In-game Controls:** Administrators with root flags can toggle the plugin or adjust health values on the fly using chat commands. (管理员可在局内通过聊天框命令实时切换插件开关或修改回血数值)。

## 🛠️ Prerequisites | 前置条件

* CounterStrike 2 Dedicated Server (Linux / Windows)
* [Metamod:Source](https://www.metamodsource.net/) (Latest version)
* [CounterStrikeSharp](https://github.com/rosemarywhipped/CounterStrikeSharp) (API 80+)

## 💬 Chat Commands | 局内命令 (Requires @css/root flag)

* `!hp_toggle` - Toggle the health refill function on or off. (切换击杀回血功能的开启与关闭)。
* `!hp_set <normal_hp> <headshot_hp>` - Change the health reward values on the fly. (例：`!hp_set 20 40`，将普通击杀调整为回 20血，爆头回 40血)。

## 📦 Installation | 安装方法

1. Compile the project using `dotnet build -c Release`.
2. Create a folder named `CS2HealthRefill` under your server's `addons/counterstrikesharp/plugins/` directory.
3. Move `CS2HealthRefill.dll`, `CS2HealthRefill.deps.json`, and `CS2HealthRefill.pdb` into that folder.
4. Restart the server or type `css_plugins load CS2HealthRefill` in the console.