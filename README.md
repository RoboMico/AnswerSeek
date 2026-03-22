# AnswerSeek

适用于[OCS](https://github.com/ocsjs/ocsjs)的虚拟题库服务器，让AI大语言模型帮你答题。

- 可作为题库添加到OCS配置中
- 支持任何兼容OpenAI API格式的LLM服务商（ChatGPT, DeepSeek, 阿里云百炼, Ollama...）
- 跨平台，支持桌面御三家（Windows/macOS/Linux）
- 基于 ASP.NET on .NET 10

## 它是怎么工作的？

原理流程图：

![architecture.png](doc/pic/architecture.png)

## 简短的使用说明

1. 下载或编译后在终端中运行`AnswerSeek`（或`AnswerSeek.exe`）
2. 准备好模型供应商（云服务或Ollama本地部署），按照指引找到配置文件并手动配置
3. 再次启动应用，获取OCS题库配置
4. 启动OCS客户端或浏览器脚本->全局设置->题库配置->粘贴配置文本
5. OCS即可调用AnswerSeek作为题库，AnswerSeek会将题目交给指定的AI模型进行解答并返回结果

## ToDo

- [ ] 注释
- [ ] 配置教程
- [ ] API服务文档
- [ ] 配置支持多个模型

## 安全声明

AnswerSeek**不是**AI助理（Agent）软件。AnswerSeek没有权限操作您的电脑，无法读写除了日志和配置以外的任何文件，无法操作浏览器和终端。

AnswerSeek默认只绑定`localhost`主机，并自带令牌校验功能。对于个人用户，为防止AnswerSeek API从外部被调用，强烈建议设置系统防火墙（默认监听端口为`3579`）。即使AnswerSeek API被暴露且验证令牌泄漏，除了模型服务商的Token额度会被恶意浪费外，不会造成任何危害。

## 许可证

MIT License