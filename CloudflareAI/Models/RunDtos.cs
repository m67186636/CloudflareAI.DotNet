using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CloudflareAI.Models;

public record struct CloudflareTextGenerationRequest(
    [property: JsonPropertyName("messages")] CloudflareMessage[] Messages,
    [property: JsonPropertyName("frequency_penalty"), Range(-2, 2)] double? FrequencyPenalty,
    [property: JsonPropertyName("functions")] CloudflareFunction[]? Functions,
    [property: JsonPropertyName("max_tokens")] int? MaxTokens,
    [property: JsonPropertyName("presence_penalty"), Range(-2, 2)] double? PresencePenalty,
    [property: JsonPropertyName("raw")] bool? Raw,
    [property: JsonPropertyName("repetition_penalty"),Range(0, 2)] double? RepetitionPenalty,
    [property: JsonPropertyName("response_format")] CloudflareResponseFormat? ResponseFormat,
    [property: JsonPropertyName("seed"), Range(1, 9999999999)] long? Seed,
    [property: JsonPropertyName("stream")] bool? Stream,
    [property: JsonPropertyName("temperature"), Range(0, 5)] double? Temperature,
    [property: JsonPropertyName("tools")] CloudflareTool[]? Tools,
    [property: JsonPropertyName("top_k"), Range(1, 50)] double? TopK,
    [property: JsonPropertyName("top_p"),Range(0.001,1)] double? TopP
    );

public record struct CloudflareFunction(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("name")] string Name);
public record struct CloudflareTool();
public record struct CloudflareResponseFormat(
    [property: JsonPropertyName("json_schema")] object? JsonSchema,
    [property: JsonPropertyName("type")] string? Type);















public record struct CloudflareTextGenerationResult(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("object")] string Object,
    [property: JsonPropertyName("created")] long Created,
    [property: JsonPropertyName("model")] string Model,
    [property: JsonPropertyName("choices")] CloudflareRunChoice[] Choices,
    [property: JsonPropertyName("service_tier")] object? ServiceTier,
    [property: JsonPropertyName("system_fingerprint")] object? SystemFingerprint,
    [property: JsonPropertyName("usage")] CloudflareRunUsage Usage,
    [property: JsonPropertyName("prompt_logprobs")] object? PromptLogprobs,
    [property: JsonPropertyName("prompt_token_ids")] object? PromptTokenIds,
    [property: JsonPropertyName("kv_transfer_params")] object? KvTransferParams,
    [property: JsonPropertyName("response")] string? Response
    );

public record struct CloudflareRunUsage(
    [property: JsonPropertyName("prompt_tokens")] long PromptTokens,
    [property: JsonPropertyName("completion_tokens")] long CompletionTokens,
    [property: JsonPropertyName("total_tokens")] long TotalTokens,
    [property: JsonPropertyName("prompt_tokens_details")] Dictionary<string,long>? PromptTokensDetails
    );
public record struct CloudflareRunChoice(
    [property: JsonPropertyName("index")] long Index,
    [property: JsonPropertyName("message")] CloudflareRunMessage Message,
    [property: JsonPropertyName("logprobs")] object? Logprobs,
    [property: JsonPropertyName("finish_reason")] string? FinishReason,
    [property: JsonPropertyName("stop_reason")] string? StopReason,
    [property: JsonPropertyName("token_ids")] object? TokenIds,
    [property: JsonPropertyName("delta")] CloudflareRunChoiceDelta? Delta
    );
public record struct CloudflareRunChoiceDelta(
    [property: JsonPropertyName("reasoning_content")] string? ReasoningContent,
    [property: JsonPropertyName("content")] string? Content
    );

public record struct CloudflareMessage(
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("content")] string Content
    );
public record struct CloudflareRunMessage(
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("content")] string Content,
    [property: JsonPropertyName("refusal")] object? Refusal,
    [property: JsonPropertyName("annotations")] object? Annotations,
    [property: JsonPropertyName("audio")] object? Audio,
    [property: JsonPropertyName("function_call")] object? FunctionCall,
    [property: JsonPropertyName("tool_calls")] object? ToolCalls,
    [property: JsonPropertyName("reasoning_content")] string? ReasoningContent
    );
