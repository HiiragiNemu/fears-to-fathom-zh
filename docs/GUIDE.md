# 《溯源之惧》简体中文补丁使用指南

**[下载最新版 ZIP · 第十版 RC1（公开试用）](https://github.com/HiiragiNemu/fears-to-fathom-zh/releases/download/v0.1.0-preview.10-rc.1/Fears-to-Fathom-zh-CN-0.1.0-preview.10-rc.1.zip)** · [发布说明](https://github.com/HiiragiNemu/fears-to-fathom-zh/releases/tag/v0.1.0-preview.10-rc.1)

适用于 Windows Steam 版。第一、二集共用一个 ZIP，可以只装其中一集。请选择上面的 ZIP，不要下载 `Source code`。

## 安装前

先退出游戏。首次安装请直接看「开始使用」。

- **已装旧版**：运行旧版 `Restore.cmd`，选择要更新的游戏目录。等到 `RESTORE OK` 后再安装新版。新旧补丁请分开解压。
- **从第九版升级到 RC1**：只需还原并更新第二集。第一集组件相同，不用重装。

## 开始使用

1. **找到游戏目录。** 在 Steam 库中右键游戏，选择「管理 → 浏览本地文件」。打开的文件夹就是游戏根目录，里面能看到游戏的 `.exe` 文件。
2. **安装补丁。** 把 ZIP 完整解压到游戏目录之外，保留 `ep1` 和 `ep2` 子目录。双击 `Install.cmd`，选择上一步找到的游戏根目录，不要选 `_Data` 文件夹。看到 `VERIFY OK` 即安装成功。要安装另一集，再运行一次。
3. **从 Steam 启动。** 第一集直接显示中文。第二集如未显示中文，在主菜单语言栏选择第一项「简体中文」。

| 分集 | 默认游戏文件夹 | Steam 构建号 |
| --- | --- | --- |
| 第一集 · 独自在家 | `Fears to Fathom - Episode 1` | 12639265 |
| 第二集 · 诺伍德搭车惊魂 | `Fears to Fathom - Episode 2` | 11738415 |

## 还原与更新

- **检查安装**：退出游戏，用同一补丁包的 `Verify.cmd` 选择游戏根目录。成功时显示 `VERIFY OK`。
- **卸载或回退**：退出游戏，用当前已装版本的 `Restore.cmd` 选择同一目录。看到 `RESTORE OK` 就已还原。想换回旧版，再用旧版的 `Install.cmd` 安装。
- **保留备份**：不要删除游戏目录里的 `MagiusFTF-Backup`。它保存原版文件和安装记录，不是游戏存档。

## 常见问题

**安装或还原时提示版本不匹配、文件被修改？** 请停止操作，保留备份，不要手动覆盖 DLL。核对所选目录、游戏构建号和其他模组。仍有问题时，请[提交反馈](https://github.com/HiiragiNemu/fears-to-fathom-zh/issues/new?template=zh-feedback.md)，注明分集、补丁版本和报错文字。不要上传存档或游戏文件。

**第二集要另装中文语言包吗？** 不用。RC1 会选用本机匹配的旧简中译文，资源不匹配时自动使用补丁自带的译文。

**为什么街景里还有英文？** 路牌、店招和广告保留原貌。第二集遇到与剧情有关的告示或物品时，靠近并对准它查看译注。

<details>
<summary>文件校验与源码版本说明</summary>

本指南对应公开试用版 `v0.1.0-preview.10-rc.1`，不代表已完成有声全流程和全部支线测试。RC1 包内的 `Feedback.html` 可离线填写，不会自动上传内容。

- 文件名：`Fears-to-Fathom-zh-CN-0.1.0-preview.10-rc.1.zip`
- 大小：447,609 字节
- SHA-256：`4285754f4f0e6dfe8e2ff3bb9b51ef93b3c2a757fa20a39860198ca29694b0a6`

`main` 中的 `dev.road` 为未发布的源码修订，另含限时文字精简、转场字幕避让、双件行李提示及公路提示分行。自行构建时请按实际版本分别还原，两集的组件都与 RC1 不同。详见[本地构建](https://github.com/HiiragiNemu/fears-to-fathom-zh/blob/main/docs/BUILD.md)和[测试范围](https://github.com/HiiragiNemu/fears-to-fathom-zh/blob/main/docs/QA.md)。

</details>
