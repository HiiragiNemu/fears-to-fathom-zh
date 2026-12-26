# 溯源之惧 · Fears to Fathom 简体中文补丁

面向 Windows Steam 版的非官方汉化。需要自备对应的正版游戏。本项目只发布本地化工具和译文，不提供游戏本体、原版脚本、贴图或 Steam 组件。

| 故事 | 适配基线 | 状态 |
|---|---|---|
| 01 · 独自在家 / Home Alone | 1671340 · 12639265 | 预览版 · 全流程待验 |
| 02 · 诺伍德搭车惊魂 / Norwood Hitchhike | 1763050 · 11738415 | 预览版 · 全流程待验 |
| 03 · 卡森宅邸 / Carson House | 2120900 | 暂未立项，先看前两集的玩家反馈 |
| 05 · 伍德伯里度假屋 / Woodbury Getaway | 2961530 | 待取得本地版本 |

**[安装、校验和还原](docs/GUIDE.md) · [本地构建](docs/BUILD.md) · [测试范围](docs/QA.md)**

**请从 [Releases](https://github.com/HiiragiNemu/fears-to-fathom-zh/releases) 查找经过说明的版本。** 仓库源码压缩包不是安装包。没有列出对应版本时，请勿强行安装。

**[下载第九版预览补丁](https://github.com/HiiragiNemu/fears-to-fathom-zh/releases/tag/v0.1.0-preview.9)**：第二集旅馆里的电视有了中文字幕，躺在床上也能看。转头、看手机或进入对话时，字幕会收起。两集共用一个 ZIP；已安装第八版的玩家只需更新第二集。

**[第十版 RC1 · 自愿试用](https://github.com/HiiragiNemu/fears-to-fathom-zh/releases/tag/v0.1.0-preview.10-rc.1)**：第二集优先采用本机留存的合适旧译，补上旅馆走廊的采访字幕，修正返回主菜单后的语言显示。已装第九版只需更新第二集。第一集组件相同。完整有声流程和分支仍待玩家验证。请按 [RC1 安装与还原说明](https://github.com/HiiragiNemu/fears-to-fathom-zh/blob/v0.1.0-preview.10-rc.1/docs/GUIDE.md) 操作。

可用 RC1 包内的 `Feedback.html` 离线整理意见，也可以直接[填写汉化反馈](https://github.com/HiiragiNemu/fears-to-fathom-zh/issues/new?template=zh-feedback.md)。请写明分集、实际安装的版本和出现问题的场景。反馈表不会自动上传。

**升级**：退出游戏，用旧版的 Restore.cmd 还原需要升级的分集，再用本版的 Install.cmd 安装对应分集。不要覆盖旧版或删除备份。

## 翻译原则

- 保留美国场景里的英文路牌、店招、广告、价目板和装饰性报刊，不额外弹出中文。只有影响剧情判断或操作的物件才加近看译注，例如旅馆的入住禁令、药瓶标签，以及手机委托中需要辨认的狗粮。译注不覆盖原贴图，不提示剧情结果。

- 先看场景，再译台词。短信里的人有不同的口气；旁白像当事人在回忆，不替玩家提前揭底。
- 保留署名、网址、品牌、键位、表情，以及放在原处比硬译自然的 OK、TV 等短词。翻译线索、按钮和操作动词，不用汉字占比代替验收。
- 不以「语言表里有中文」为完成标准。逐项检查画面、断行、消息气泡、逐字显示、对话分支、环境文字与回滚。
- [向项目反馈](https://github.com/HiiragiNemu/fears-to-fathom-zh/issues/new)：请注明分集和补丁版本。遇到漏字或遮挡，可附上画面比例和操作顺序；如果是语气不自然，写下是谁、在什么情景下说的。剧透请放在正文，不要上传游戏文件或个人信息。
