using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record MembershipPaymentConfiguration
{
    [JsonPropertyName("queryCompute")]
    public required MembershipQueryComputePaymentConfig QueryCompute
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("machineLearning")]
    public MembershipMlPaymentConfig? MachineLearning { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobCompute")]
    public MembershipJobComputePaymentConfig? JobCompute { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
