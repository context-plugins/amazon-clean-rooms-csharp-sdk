using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CustomMlMemberAbility>))]
public sealed class CustomMlMemberAbility : OpenStringEnum<CustomMlMemberAbility>
{
    private CustomMlMemberAbility(string value) : base(value)
    {
    }

    public static readonly CustomMlMemberAbility CanReceiveModelOutput = new("CAN_RECEIVE_MODEL_OUTPUT");

    public static readonly CustomMlMemberAbility CanReceiveInferenceOutput = new("CAN_RECEIVE_INFERENCE_OUTPUT");

    public TResult Match<TResult>(Func<TResult> onCanReceiveModelOutput,
        Func<TResult> onCanReceiveInferenceOutput,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CanReceiveModelOutput => onCanReceiveModelOutput(),
            _ when this == CanReceiveInferenceOutput => onCanReceiveInferenceOutput(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanReceiveModelOutput, Action onCanReceiveInferenceOutput, Action<string> otherwise)
    {
        if (this == CanReceiveModelOutput) onCanReceiveModelOutput();
        else if (this == CanReceiveInferenceOutput) onCanReceiveInferenceOutput();
        else otherwise(Value);
    }
}
