# 溪桥古村 · 文化展示

在虚构的溪桥古镇里，从沙盘进入第一人称漫游。沿着溪流、石桥和弯巷，可以参观宗祠、古戏台、石拱桥、北街茶铺、石井院、水碓坊、晒谷场和竹编作坊。浏览器离线版和 Windows 版使用同一 Unity 场景。

## 开始试玩

- **浏览器离线版** ｜ 完整下载并解压试玩包或仓库 ZIP，用 Edge 或 Chrome 双击根目录中的 `古村文化展示-离线试玩.html`。HTML 与 `WebOffline` 必须放在同一层。首次打开需要读取并解压本地资源，点击画面或按键后即可启用音频。
- **Windows 版** ｜ 用 GitHub Desktop 克隆仓库并拉取 Git LFS 资源，然后双击 `Windows/RuralCultureDemo.exe`。
- **Unity 工程** ｜ 用 Unity Hub 打开 `UnityProject`，编辑器版本为 `6000.3.19f1`。打开 `Assets/Scenes/Demo.unity` 后按 **Play**。 [Unity 试玩说明](UnityProject/试玩说明.md)

## 操作

| 操作 | 按键或鼠标 |
| --- | --- |
| 旋转与缩放沙盘 | 右键拖动、滚轮 |
| 选择景点 | 点击景点或按 `1`–`8` |
| 进入古镇 | 点击进入按钮或按 `Enter` |
| 漫游与转向 | `WASD`、鼠标 |
| 阅读景点讲解 | 靠近景点按 `E` |
| 查看位置和朝向，或继续漫游 | `M` |
| 开关背景音乐 | `B` |

## 重新导出离线版

为 Unity 6000.3.19f1 安装 Web Build Support。从仓库根目录运行 Unity 编辑器，将 `<Unity.exe>` 替换为本机路径。

```powershell
& '<Unity.exe>' -batchmode -nographics -quit -projectPath "$PWD\UnityProject" -buildTarget WebGL -executeMethod RuralDemoBuild.BuildWebFromCommandLine -ruralBuildOutput "$PWD\BuildWeb" -logFile "$PWD\web-build.log"
```

编译成功后，用 Node.js 将输出打包为离线版，并将生成的 HTML 和 `WebOffline` 文件夹一起更新。

```powershell
node .\Tools\WebOffline\pack-web-offline.cjs .\BuildWeb .\OfflineExport
```

模型、照片、配乐、音效和字体的署名及许可见 [素材来源](UnityProject/素材来源.md)。
