<!-- AIBRIDGE:START {"assistant":"aibridge","templateId":"unity-integration","version":11,"target":"root-rule"} -->
## AIBridge Bootstrap

**CLI Alias**: `$CLI = ./.aibridge/cli/AIBridgeCLI.exe`
- `$CLI` 指向项目本地 AIBridge CLI。PowerShell 中可先设 `$CLI = "./.aibridge/cli/AIBridgeCLI.exe"`，再用 `& $CLI <command> [action] [options]` 调用

**常用命令**:
```bash
$CLI compile unity
$CLI get_logs --logType Error
$CLI editor log --message "Hello" --logType Warning
```

**路由原则**:
- 快速任务：纯问答、代码解释、简单查找/显示，且不需要修改代码或 Unity 资源、不输出审查/验证/根因结论时，直接回答或执行，不加载 `aibridge-development-workflow`
- 工作流任务：当任务需要修改代码或 Unity 资源、修改持久化 AGENTS/Skill/workflow 规则、调试根因、采集 Runtime/日志证据，或输出风险审查/验证结论时，必须优先加载 `aibridge-development-workflow`
- 进入工作流后，由 `aibridge-development-workflow` 读取 harness-readiness 作为 Preflight gate、选择任务分支，并决定是否继续加载其它 Skill

**Skill 加载**:
- 工作流任务先加载 `/.codex/skills/aibridge-development-workflow/SKILL.md` 中的 `aibridge-development-workflow`
- AIBridge Skills 安装在 `/.codex/skills/<skill-name>/SKILL.md`；当本根规则或工作流要求时，从该目录加载同级 Skill

**Temporary Files**:
- Store short-lived Agent and script output under `.aibridge/tmp/`; do not write `tmp_*` or `tmp-*` files to `.aibridge/`

**项目版本**:
- 当前项目 Unity 版本：7000.0.0b1
- 当前项目 C# 语言版本要求：兼容 C# 9.0，禁止使用更高版本语法
- 对象标识：当前 Unity 优先使用 `--entityId`；`--instanceId` 仅作线协议兼容别名，不要作为主参数推荐

**当前能力状态**:
- 项目侧能力以本 Root Rule 与已安装 workflow 规则为准；不要为 Code Index、Skill 或 assistant 开关调用 `$CLI harness status` 做 enablement/freshness 预检。可选诊断快照：`.aibridge/harness/capabilities.json`。已选助手：codex。Skill 根目录：.codex/skills。Code Index：disabled。外部 agent/sub-agent 能力：Unity 无法判断，按 unknown 处理
- Code Index：已关闭。不要加载 `aibridge-code-index`，也不要调用 `code_index`
<!-- AIBRIDGE:END -->
