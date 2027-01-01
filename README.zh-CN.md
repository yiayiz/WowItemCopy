# WowItemCopy

[![release](https://img.shields.io/github/v/release/yiayiz/WowItemCopy?label=release)](https://github.com/yiayiz/WowItemCopy/releases) [![license](https://img.shields.io/github/license/yiayiz/WowItemCopy?label=license)](LICENSE) [![downloads](https://img.shields.io/github/downloads/yiayiz/WowItemCopy/total?label=downloads)](https://github.com/yiayiz/WowItemCopy/releases) ![platform](https://img.shields.io/badge/platform-Windows-blue) ![language](https://img.shields.io/badge/language-C%23%2098.6%25%20%7C%20PowerShell%201.4%25-blue) [![code size](https://img.shields.io/github/languages/code-size/yiayiz/WowItemCopy?label=code%20size)](https://github.com/yiayiz/WowItemCopy) [![last commit](https://img.shields.io/github/last-commit/yiayiz/WowItemCopy?label=last%20commit)](https://github.com/yiayiz/WowItemCopy/commits/main)

**中文** | [English](README.md)

> 本工具最早可追溯到 2016 年的代码，最初用于为欣颖科技 WoW 3.3.5 服务端的机器人角色更换装备，现整理开源。

魔兽世界（3.3.5 / 巫妖王之怒）角色装备复制工具：把 `RCDB.xls` 里配置好的源角色套装（装备、背包物品、附魔、宝石、随机属性等）复制到目标角色的 `character_inventory` 和 `item_instance` 两张表。

![界面](docs/images/wow.png)

## 工具说明

- 本工具用于将 80 级所有角色（含机器人）的装备替换为 PVE 或 PVP 毕业装（含宝石、附魔）。
- 原则上适用于开源 WoW 3.3.5 **TrinityCore** 服务端。
- 请先启动服务端，再进行加载或复制操作。
- **单个复制**：填写角色名后点击“加载”，选择对应天赋，点击“单个复制”即可。注意：会清空目标角色的包裹。
- **全部复制**：遍历所有 80 级角色，根据角色天赋自动替换为对应天赋的毕业装（不建议操作）。
- 复制完成后，需要退出对应角色再重新进入才会生效；如果是机器人角色，让机器人下线再上线即可。

### 关于 TrinityCore

TrinityCore 是魔兽世界领域最著名的开源服务端框架，使用 C++ 编写，采用 GPL-2.0 许可，由 TrinityCore 组织在 GitHub 上维护（仓库已有 1.1 万余 star），是同类魔兽模拟器项目中星标最多的项目。

## 功能

- 按 **职业 + 天赋 + PVE/PVP** 匹配源角色套装，复制到指定角色
- 支持 **单个复制**（输入角色名）和 **全部复制**（覆盖所有 80 级角色）
- 自动处理背包物品的 `bag` GUID 重映射（背包内物品会指向新生成的背包 GUID）
- 删除 + 插入在同一个数据库事务中执行，失败自动回滚，不会留下半截数据
- 单连接 + 批量插入，全部复制时只查询一次最大 ID，速度快
- 启动时校验数据文件（列是否齐全、数值是否合法），出错会弹窗提示而不是崩溃

## 环境要求

- Windows 10 / 11，.NET Framework 4.8
- MySQL 数据库（`characters` 库，包含 `characters`、`character_inventory`、`item_instance` 表）
- 数据文件 `RCDB.xls`（放在 `WowItemCopy.exe` 同目录；也可以用环境变量 `WOWITEMCOPY_DATA` 指定路径）

## 配置数据库连接

编辑 `WowItemCopy.exe.config`（源码里是 `WowItemCopy\app.config`）：

```xml
<appSettings>
  <add key="ConnStr" value="server=127.0.0.1;port=3306;database=characters;uid=root;pwd=你的密码;charset=gbk"/>
</appSettings>
```

也可以不改配置文件，直接设置环境变量 `WOWITEMCOPY_CONNSTR`（优先级更高）。

## 使用步骤

1. 启动 `WowItemCopy.exe`，日志区会显示源库统计（职业数、套装数、记录数）。
2. 输入目标角色名，点 **加载**：显示角色等级、职业，并加载该职业的三个天赋名称。
3. 选择 **PVE / PVP** 和 **天赋**（第一 / 第二 / 第三天赋）。
4. 点 **单个复制**：只复制当前角色；点 **全部复制**：覆盖所有 80 级角色（会二次确认）。
5. 日志区显示每个角色的复制结果。

> 天赋说明：点“天赋说明”可以查看各职业 1/2/3 天赋对应的名称。

## 数据文件 `RCDB.xls`

第一行是表头，至少需要以下列（列名不区分大小写）：

`guid, itemEntry, owner_guid, creatorGuid, giftCreatorGuid, count, duration, charges, flags, enchantments, randomPropertyId, durability, playedTime, text, bag, slot, name, class, level, talent, ispvp`

- 每一行是一条物品记录（物品实例 + 所属角色信息）。
- `class` 是职业 ID（1 战士、2 圣骑士、3 猎人、4 盗贼、5 牧师、6 死亡骑士、7 萨满、8 法师、9 术士、11 德鲁伊）。
- `talent` 是天赋序号（1 / 2 / 3），`ispvp` 是 0（PVE）或 1（PVP）。
- 每个 `(class, talent, ispvp)` 组合对应一个源角色（`owner_guid`）；如果同一组合有多个源角色，程序会选用物品最多的那个并在结果里提示。
- `bag` 为 0 表示直接放在背包格子里；非 0 表示放在某个背包物品里，值是该背包物品的 `guid`（复制时会自动映射成新的 GUID）。

## 从源码构建

### 方式一：Visual Studio

用 Visual Studio 2022 打开 `WowItemCopy.sln`（需要安装 **.NET Framework 4.8 开发包**），还原 NuGet 包后直接生成。

### 方式二：命令行（只需要 .NET SDK）

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

脚本会自动下载 .NET Framework 4.8 引用程序集（`Microsoft.NETFramework.ReferenceAssemblies.net48`）并编译，输出在 `WowItemCopy\bin\Release\WowItemCopy.exe`。`RCDB.xls` 会自动复制到输出目录。

## 目录结构

```
WowItemCopy.sln
WowItemCopy/            主程序（WinForms 界面）
  Main.cs / Main.Designer.cs
  Program.cs
  app.config            数据库连接字符串
  RCDB.xls              源角色套装数据
W.BLL/                  业务逻辑（套装筛选、GUID 映射、事务复制）
W.DAL/                  数据访问（Dapper + MySql.Data）
W.Common/               Excel 读取（NPOI）、字段解析
W.Model/                实体模型
packages/               NuGet 包（Dapper / MySql.Data / NPOI / SharpZipLib）
docs/images/            界面截图
build.ps1               命令行构建脚本
```

## 更新记录

### v1.10（修复版）

- 修复 PVE/PVP 过滤条件写反的问题（之前无论选 PVE 还是 PVP 都会复制 PVP 数据）
- “全部复制”改为使用界面上选择的 PVE/PVP 和天赋，不再固定复制 PVP + 第一天赋
- 修复背包物品 `bag` 字段没有随新 GUID 重映射的问题，并校验背包引用是否存在
- 删除 + 插入改为同一连接、同一事务，失败回滚；插入改为批量执行并检查结果
- 全部复制只查询一次最大 ID、只查询 80 级角色，去掉 O(n²) 写法和无意义的等待
- 数据文件改为从程序所在目录读取（不再依赖当前工作目录），启动加载失败会弹窗提示
- Excel 读取支持 `.xls` / `.xlsx`（扩展名不区分大小写），校验必需列和数值合法性
- 后台线程改为 `async/await`，不再跨线程直接操作控件，移除 `Thread.Abort()`
- 复制前校验天赋是否已选择、角色名是否与已加载的一致
- 同一组合存在多个源角色时明确选用物品最多的那个并提示；校验重复槽位
- 清理未使用的代码文件、注释掉的 SQL 和旧配置

## 版本历史

| 版本 | 说明 | 下载 |
| --- | --- | --- |
| [v1.10（修复版）](https://github.com/yiayiz/WowItemCopy/releases/tag/v1.10)（最新） | 首个公开版本：修复 PVE/PVP 过滤反了、背包 `bag` GUID 重映射、删除 + 插入事务、批量插入、数据文件路径、`.xls` / `.xlsx` 支持、`async/await`、参数校验等 | [WowItemCopy-v1.10-win-x64.zip](https://github.com/yiayiz/WowItemCopy/releases/download/v1.10/WowItemCopy-v1.10-win-x64.zip) |

## 免责声明

本项目仅用于学习交流和自己搭建的私人服务器，与暴雪娱乐 / 网易无关。复制操作会覆盖目标角色的装备数据，**使用前请先备份数据库**。

## 许可证

[MIT](LICENSE)
