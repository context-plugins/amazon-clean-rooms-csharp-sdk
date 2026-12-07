using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record GetCollaborationAnalysisTemplateOutput
{
    [JsonPropertyName("collaborationAnalysisTemplate")]
    public required CollaborationAnalysisTemplate CollaborationAnalysisTemplate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
