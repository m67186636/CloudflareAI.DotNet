using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CloudflareAI.Models;

/// <summary>
/// 表示文本生成请求使用的载荷。
/// </summary>
public record struct CloudflareTextGenerationRequest(
    [property: JsonPropertyName("messages")] CloudflareMessage[] Messages,
    [property: JsonPropertyName("frequency_penalty"), Range(-2, 2)] double? FrequencyPenalty,
    [property: JsonPropertyName("functions")] CloudflareFunction[]? Functions,
    [property: JsonPropertyName("max_tokens")] int? MaxTokens,
    [property: JsonPropertyName("presence_penalty"), Range(-2, 2)] double? PresencePenalty,
    [property: JsonPropertyName("raw")] bool? Raw,
    [property: JsonPropertyName("repetition_penalty"), Range(0, 2)] double? RepetitionPenalty,
    [property: JsonPropertyName("response_format")] CloudflareResponseFormat? ResponseFormat,
    [property: JsonPropertyName("seed"), Range(1, 9999999999)] long? Seed,
    [property: JsonPropertyName("stream")] bool? Stream,
    [property: JsonPropertyName("temperature"), Range(0, 5)] double? Temperature,
    [property: JsonPropertyName("tools")] CloudflareTool[]? Tools,
    [property: JsonPropertyName("top_k"), Range(1, 50)] double? TopK,
    [property: JsonPropertyName("top_p"), Range(0.001, 1)] double? TopP);

/// <summary>
/// 表示支持函数调用的模型的函数定义。
/// </summary>
public record struct CloudflareFunction(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("name")] string Name);

/// <summary>
/// API 返回的工具定义的占位符。
/// </summary>
public record struct CloudflareTool();

/// <summary>
/// 配置生成请求的结构化输出期望。
/// </summary>
public record struct CloudflareResponseFormat(
    [property: JsonPropertyName("json_schema")] object? JsonSchema,
    [property: JsonPropertyName("type")] string? Type);

/// <summary>
/// 表示文本生成 API 返回的一个响应帧。
/// </summary>
public record struct CloudflareTextGenerationResult(
    [property: JsonPropertyName("id")] string? Id,
    [property: JsonPropertyName("object")] string? Object,
    [property: JsonPropertyName("created")] long? Created,
    [property: JsonPropertyName("model")] string? Model,
    [property: JsonPropertyName("choices")] CloudflareRunChoice[]? Choices,
    [property: JsonPropertyName("service_tier")] object? ServiceTier,
    [property: JsonPropertyName("system_fingerprint")] object? SystemFingerprint,
    [property: JsonPropertyName("usage")] CloudflareRunUsage? Usage,
    [property: JsonPropertyName("prompt_logprobs")] object? PromptLogprobs,
    [property: JsonPropertyName("prompt_token_ids")] object? PromptTokenIds,
    [property: JsonPropertyName("kv_transfer_params")] object? KvTransferParams,
    [property: JsonPropertyName("response")] string? Response);

/// <summary>
/// 捕获 API 返回的 token 使用信息。
/// </summary>
public record struct CloudflareRunUsage(
    [property: JsonPropertyName("prompt_tokens")] long PromptTokens,
    [property: JsonPropertyName("completion_tokens")] long CompletionTokens,
    [property: JsonPropertyName("total_tokens")] long TotalTokens,
    [property: JsonPropertyName("prompt_tokens_details")] Dictionary<string, long>? PromptTokensDetails);

/// <summary>
/// 表示响应帧中的一个完成选择。
/// </summary>
public record struct CloudflareRunChoice(
    [property: JsonPropertyName("index")] long Index,
    [property: JsonPropertyName("message")] CloudflareRunMessage? Message,
    [property: JsonPropertyName("logprobs")] object? Logprobs,
    [property: JsonPropertyName("finish_reason")] string? FinishReason,
    [property: JsonPropertyName("stop_reason")] string? StopReason,
    [property: JsonPropertyName("token_ids")] object? TokenIds,
    [property: JsonPropertyName("delta")] CloudflareRunChoiceDelta? Delta);

/// <summary>
/// 表示流式 API 发出的增量内容。
/// </summary>
public record struct CloudflareRunChoiceDelta(
    [property: JsonPropertyName("reasoning_content")] string? ReasoningContent,
    [property: JsonPropertyName("content")] string? Content);

/// <summary>
/// 表示发送给模型的一条聊天消息。
/// </summary>
public record struct CloudflareMessage(
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("content")] string Content);

/// <summary>
/// 表示非流式响应返回的最终助手消息。
/// </summary>
public record struct CloudflareRunMessage(
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("content")] string? Content,
    [property: JsonPropertyName("refusal")] object? Refusal,
    [property: JsonPropertyName("annotations")] object? Annotations,
    [property: JsonPropertyName("audio")] object? Audio,
    [property: JsonPropertyName("function_call")] object? FunctionCall,
    [property: JsonPropertyName("tool_calls")] object? ToolCalls,
    [property: JsonPropertyName("reasoning_content")] string? ReasoningContent);
