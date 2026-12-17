# 桌面宠物

**雪兔和栗子住在 33 号。** 你写代码时，两位小住客会沿着桌面巡逻、在窗边探头，偶尔还会为一块饼干停下脚步。想找三三聊天，敲一下小木门就能打开 ChatGPT。

[下载 Windows 版 v1.2.0](https://github.com/zhiqi221/DesktopPet/releases/download/v1.2.0/DesktopPet-v1.2.0-Windows.zip) · [版本说明](https://github.com/zhiqi221/DesktopPet/releases) · [入住手册](栗子入住手册.md)

![雪兔和栗子在 33 号小门前分享饼干](雪兔和栗子.gif)

## 让两位住客搬进来

1. 在 Windows 上下载并解压上方的 ZIP，双击 `栗子.exe`。程序使用 .NET Framework 4.8 和 WPF，无需安装器。
2. 在桌面右下角找到两位住客和小木门。按住住客或小门拖动，就能分别给它们选位置。
3. 右键点任意一位住客或小门，选 **立即巡逻**。想让它们留在原地，选 **安静陪我**。

实际运行时背景透明。动图里的草地和小路只用于演示。

## 试试这几个动作

| 你的动作 | 桌面上会发生什么 |
| --- | --- |
| 把雪兔拖到栗子身边松手 | 两位住客一起跳舞。 |
| 右键选「分享饼干」或「一起打盹」 | 一起吃点心或睡个午觉。 |
| 快速摸同一位住客三下 | 雪兔和栗子的反应各不相同。 |
| 单击 33 号门 | 默认浏览器打开 ChatGPT 首页。右键选「聊天入口」可换成自己的 ChatGPT 对话网址。 |
| 单击通知区域里的小熊猫图标 | 把外出巡逻的住客叫回门边。 |
| 右键选「退出」 | 关闭整个程序。下次双击 `栗子.exe` 即可再次启动。 |

![栗子沿桌面边缘巡逻，举起望远镜搜寻可疑饼干](栗子巡逻.gif)

## 本地设置

程序根据鼠标位置、前台进程名、窗口边界和系统空闲时长安排动作。它不会读取代码或聊天内容，也不会代发消息。全屏时，住客会暂时躲起来。

位置、大小、安静模式、雪兔是否出门和聊天入口保存在程序旁的 `栗子.ini`。这个文件可能包含你的私人对话链接，请勿上传或分享。退出后移走它，即可恢复默认设置。

## 从源码编译

在装有 .NET Framework 4.8 的 64 位 Windows 上，先退出正在运行的桌宠，再从项目根目录打开 PowerShell，运行

```powershell
.\src\build.ps1
```

生成的 `栗子.exe` 位于根目录。构建脚本会嵌入已有的 `src/Snow/Snow.layers`。只在修改雪兔的画稿后，才需要用 Node.js 和 `sharp` 执行 `node src/Snow/draw.cjs` 重新生成图层。

| 文件 | 用途 |
| --- | --- |
| [Resident.cs](src/Resident.cs) 和 [Companion.cs](src/Companion.cs) | 住客的日常行为和双人互动 |
| [Patrol.cs](src/Patrol.cs) | 选择巡逻路线、绕开小门、返回落脚点 |
| [ChestnutArt.cs](src/ChestnutArt.cs)、[SnowArt.cs](src/SnowArt.cs) 和 [DoorArt.cs](src/DoorArt.cs) | 角色和小门的绘制与动画 |
| [checks](checks/) | 巡逻路线测试、交互测试和动图生成代码 |
