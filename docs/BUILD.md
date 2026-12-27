# 构建与验证

补丁用 .NET Framework 4.x 的编译器和 Mono.Cecil 0.11.6 在用户电脑上处理与支持版本匹配的本机文件。游戏资产、引擎库和完整英文文本都不在仓库中。每张 TSV 保存 UTF-8 原文的 SHA-256、Tab 和对应的简体中文，回车和换行以字面量 \r 和 \n 表示。不要按表格行号匹配。修订时使用相同键和原有富文本标记。

## Windows x64

需要安装两集对应版本的 Steam 游戏、Windows PowerShell 或 PowerShell 7、Python 3 和 fontTools。准备 [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6) 的 net40 DLL 和原始许可证，以及 [Google Fonts 的 Noto Sans SC 可变字体](https://github.com/google/fonts/tree/main/ofl/notosanssc)。字体文件的 SHA-256 固定在 prepare.py，导出静态字重 500 的字体子集 MagiusSC，遵循 SIL OFL 1.1（见 OFL.txt）。第二集直接使用玩家安装包中已有的 Noto Sans SC。

在仓库根目录执行以下命令，把本机文件放到相应路径或调整参数：

```powershell
python src/prepare.py --font .\NotoSC.ttf
.\src\compile.ps1 -Library 'C:\Program Files (x86)\Steam\steamapps\common' -Cecil 'C:\deps\lib\net40\Mono.Cecil.dll' -License 'C:\deps\LICENSE.txt'
.\src\package.ps1 -Version '0.1.0-local'
```

现在每一集单独生成一个 ZIP。请用 PowerShell 7。从根目录运行编译脚本时，它也会调用 `src/launchers.ps1`，为每集编译独立的自动、手动、校验与还原入口并绑定运行库摘要。任一资源重新编译后都要重新生成启动器。

测试只在独立副本中进行。第一个参数为动作，第二个参数为游戏目录：依次用 `一键安装.exe check <目录>`、`一键安装.exe --root <目录>`、`校验安装.exe --root <目录>`、`卸载汉化.exe --root <目录>`、`一键安装.exe check <目录>` 测试。`手动安装.exe export <目录>` 可从原版生成覆盖文件，自动化按输出的 OVERLAY 路径复制。用 `--library <模拟 Steam 根目录>` 限定发现范围，避免测试接触个人安装。双击或直接拖入目录才会弹窗。

`tests/LocatorTests.cs` 是独立的库定位测试，不需要运行游戏；按 `tests/LocatorTests.ps1` 运行。程序遇到错集、备份不匹配、文件被占用等异常时应中止。

## 实现

- 两集：在本地 Unity UI 的 Text 和 TextMeshPro 文本写入及启用时查表。保留场景对象名、资源键、存档键和剧情分支。中英文等宽不是默认假设，聊天气泡保留发送方向、按字宽重排。
- 第一集：在校验过的 resources.assets 的后备字体数据区填入字体子集，不改资源对象偏移。剧情逐字显示使用独立的中文主字形图集，避免新增 TMP 子网格被游戏当成下一句剧情。
- 第二集：在 Unity Localization 的显示值读取处匹配，避免用过期的场景占位文字猜测剧情。末段只在原游戏实际播放喊声后触发对应字幕；加油站货架狗粮、旅馆告示和药瓶用视线判定，不替换整张原图。
- 旅馆电视：第二集编译额外引用游戏自带的 UnityEngine.VideoModule。Broadcast.cs 只读当前节目的播放状态和时间。Clues.cs 对准电视屏幕约 0.55 秒才显示字幕；射线先碰到其他物体则不显示。只有电视字幕的检测距离放宽至 5 米，不改变物品阅读或玩家交互。节目音视频不在仓库内。
- 安装前检查基线、有变更的原文件先备份，写入时生成本机安装记录。恢复前核对备份和当前文件，避免覆盖未知的变化。发行包只允许列出 package.ps1 指定的文件。

## 候选版补充

- 不需要安装游戏即可运行界面逻辑自检：在仓库根目录执行 `.\tests\run.ps1`。界面替身与测试入口仅供独立测试，不能编入发行 DLL。
- 第一集字体只从第一集译表与 `locale/ep1-reserve.txt` 的历史保留字生成。固定既有字库的字体头时间，使用相同的原始字体和 fontTools 4.63.0 重建，结果应为 `df4ad1c6599115d706579ea86728ae50b8699bc7bcb3dcf2e07f283ffd9c64f2`。第二集用游戏自带字体；仅改第二集时无须重建第一集。此哈希仅指字体，并非整个安装包可逐字节复现。
- 第二集监听既有本地化通知，读取已生效的语言标识，不从下拉框临时显示的字样推测语言。不会写入语言设置。切换后先重置附加字幕和停留时钟，再按新的语言决定是否处理后续文本。未重新写入的旧控件需要在游戏内继续复核。
- 第二集主菜单刷新在 src/Menu.cs。仅跟踪没有原生语言回调的指定文字，以最近一次实际写入的源串为准；已被其他来源改写的内容不回填。收到语言提交后在主线程的后续帧刷新文字及下拉标题，不调用画质调整函数。普通切换不写索引；同一进程重新建主菜单时，只在下拉框未展开、选项和路径完全匹配、初始索引为 0 且有已生效的已知外语时，按语言代码调用一次 SetValueWithoutNotify。不会重新触发选择事件或保存偏好。tests/MenuTests.cs 为独立控件和时序回归，不能替代在游戏里确认下拉列表、文字和偏好。
- 排版回归用例在上述独立测试中执行：以 47 个逻辑单位作为 Discord 的输入字宽，检查中文槽与其他语言、左右两侧气泡、重复布局和缩放；将同一张告示在多个窗口宽度间切换，核对可用行宽。测试不模拟 Unity 的真实描边和断行，仍须在旅馆白天及夜间打开手机、复查艾丹对话和墙上告示。

## 读取本机第二集简中资源

- 仅 Windows Steam 11738415。第二集组件先加载完整的 zh.tsv，再尝试读当前游戏 Data 目录内的原版简体中文资源。文件大小和 SHA-256 必须同时匹配；不枚举其他目录，不联网，不修改源文件。
- src/LocalChinese.cs 只读取该版本固定大小的单个压缩块，解压到 27,208 字节的内存缓冲区。locale/ep2-local.tsv 每行记录英文键摘要、块内长度字段位置、排版方式和校对结果摘要；不含旧资源文本。所有选中条目都核对成功才一起替换。更新过的游戏需重新核查，切勿直接放宽哈希限制。
- 保留 locale/ep2.tsv 的完整备用译稿。补丁不恢复整个停用语言，也不假定留存文本等于当年的最终校对稿。
- 本机核验：构建后，在仓库根目录用 PowerShell 7 执行以下命令，将路径换成实际安装的第二集 Data 文件夹。测试只把语言文件和补丁组件复制到独立临时目录，不运行游戏。每种文件状态分别开进程核对 638 项，完成后移除测试副本。

~~~powershell
pwsh -NoProfile -File .\tests\LocalText.ps1 -Data 'C:\Program Files (x86)\Steam\steamapps\common\Fears to Fathom - Episode 2\Fears To Fathom - Norwood Hitchhike_Data'
~~~
