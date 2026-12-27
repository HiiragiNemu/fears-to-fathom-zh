# 《溯源之惧》简体中文补丁 · 第十一版

| 第十一版 · Windows Steam | 支持的构建号 | 下载简体中文补丁 |
| --- | --- | --- |
| 第一集《独自在家》 · Home Alone | 12639265 | **[下载第一集 ZIP](https://github.com/HiiragiNemu/fears-to-fathom-zh/releases/download/v0.1.0-preview.11/Fears-to-Fathom-EP1-Home-Alone-zh-CN-0.1.0-preview.11.zip)** |
| 第二集《诺伍德搭车惊魂》 · Norwood Hitchhike | 11738415 | **[下载第二集 ZIP](https://github.com/HiiragiNemu/fears-to-fathom-zh/releases/download/v0.1.0-preview.11/Fears-to-Fathom-EP2-Norwood-Hitchhike-zh-CN-0.1.0-preview.11.zip)** |

两个 ZIP 分别安装，各自只适用于一集。两集都玩就分别解压、分别安装。不要混合文件，也不要下载 GitHub 自动生成的 `Source code`。

## 一键安装

1. 退出游戏，把对应 ZIP **完整解压**到单独的文件夹，不要在压缩包里运行程序。
2. 打开解压出来的文件夹，双击 **`一键安装.exe`**。如果 Windows 隐藏扩展名，文件名会显示为「一键安装」。程序自动检测 Steam 库、备份、安装并校验。
3. 安装成功后从 Steam 启动。第一集直接进入中文菜单；第二集如未显示中文，选择主菜单语言栏第一项「简体中文」。

**升级**：第九版、RC1 文件和原版备份完整时可直接升级，不用先卸载。第十一版两集都有调整。其他旧版本请用原包的 `Restore.cmd` 还原后再装。

## 找不到游戏目录

在 Steam 库里右键对应游戏，选择「管理 → 浏览本地文件」。在安装器的弹窗中选这个文件夹，或双击 `手动安装.exe`，选择该目录后点「是」。也可以把游戏目录拖到安装程序上。

| 分集 | 应能看到的游戏文件 |
| --- | --- |
| 第一集 | `Fears To Fathom.exe` |
| 第二集 | `Fears To Fathom - Norwood Hitchhike.exe` |

不要选 `_Data`、`Managed` 或补丁文件夹。也可以将**整个解压出的补丁文件夹**放到游戏根目录，再运行里面的 `一键安装.exe`。

## 手动复制覆盖

适用于想自己复制文件的玩家。请从未安装补丁的原版开始，已安装时先还原。

1. 退出游戏，运行 `手动安装.exe`，选中游戏根目录，在确认框中点「否」。
2. 程序会先备份并生成本机专用的覆盖目录。此时**尚未完成安装**。打开提示中的文件夹，将里面的 `Fears To Fathom_Data`（第一集）或 `Fears To Fathom - Norwood Hitchhike_Data`（第二集）复制到游戏根目录，合并文件夹并替换同名文件。
3. 双击 `校验安装.exe`。若中途取消或只复制了一部分，运行 `卸载汉化.exe` 恢复原版。

不要直接复制压缩包里的 `ep1` 或 `ep2` 目录。生成的覆盖文件含本机游戏数据，请勿上传或转发。

## 校验、卸载与排错

- 退出游戏后，用 `校验安装.exe` 检查安装，或用 `卸载汉化.exe` 还原本集。找不到目录时手动选择，或将对应游戏文件夹拖到该程序上。
- 保留游戏目录中的 `MagiusFTF-Backup`，这里保存原件和安装记录，不是游戏存档。还原时不删除原版备份。
- 文件被占用时，关闭游戏及占用文件的程序再试。若提示版本不匹配、备份异常或第三方改动，请停下，不要强行覆盖。
- [反馈问题](https://github.com/HiiragiNemu/fears-to-fathom-zh/issues/new?template=zh-feedback.md)时请注明分集、构建号、版本和原始报错。包内的 `Feedback.html` 可以离线填写。请勿上传游戏文件、存档或含个人信息的截图。

## 版本与校验值

公开预览版 `0.1.0-preview.11`。保留美国街景的路牌、店招等环境英文。第二集会优先使用匹配的旧简中译文，缺少相应资源时使用补丁内置译文，无需另装语言包。

| 分集 | 文件大小 | SHA-256 |
| --- | ---: | --- |
| EP1 | 437,327 字节 | `fc7759d39dcf05910c669107efbc3c7372bdaea265850e670d56f95e9a2631ec` |
| EP2 | 308,352 字节 | `7b7b65a8c405d97b65e6bc78fe3f3bc20c0be55457ffe1565d34ae9520084952` |

[发布说明](https://github.com/HiiragiNemu/fears-to-fathom-zh/releases/tag/v0.1.0-preview.11) · [测试范围](QA.md)
