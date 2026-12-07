using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The Amazon Web Services Region where the Glue table is located. This parameter is required to uniquely identify and access tables across different Regions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegionGlueTableReference>))]
public sealed class RegionGlueTableReference : OpenStringEnum<RegionGlueTableReference>
{
    private RegionGlueTableReference(string value) : base(value)
    {
    }

    public static readonly RegionGlueTableReference UsWest1 = new("us-west-1");

    public static readonly RegionGlueTableReference UsWest2 = new("us-west-2");

    public static readonly RegionGlueTableReference UsEast1 = new("us-east-1");

    public static readonly RegionGlueTableReference UsEast2 = new("us-east-2");

    public static readonly RegionGlueTableReference AfSouth1 = new("af-south-1");

    public static readonly RegionGlueTableReference ApEast1 = new("ap-east-1");

    public static readonly RegionGlueTableReference ApSouth2 = new("ap-south-2");

    public static readonly RegionGlueTableReference ApSoutheast1 = new("ap-southeast-1");

    public static readonly RegionGlueTableReference ApSoutheast2 = new("ap-southeast-2");

    public static readonly RegionGlueTableReference ApSoutheast3 = new("ap-southeast-3");

    public static readonly RegionGlueTableReference ApSoutheast5 = new("ap-southeast-5");

    public static readonly RegionGlueTableReference ApSoutheast4 = new("ap-southeast-4");

    public static readonly RegionGlueTableReference ApSoutheast7 = new("ap-southeast-7");

    public static readonly RegionGlueTableReference ApSouth1 = new("ap-south-1");

    public static readonly RegionGlueTableReference ApNortheast3 = new("ap-northeast-3");

    public static readonly RegionGlueTableReference ApNortheast1 = new("ap-northeast-1");

    public static readonly RegionGlueTableReference ApNortheast2 = new("ap-northeast-2");

    public static readonly RegionGlueTableReference CaCentral1 = new("ca-central-1");

    public static readonly RegionGlueTableReference CaWest1 = new("ca-west-1");

    public static readonly RegionGlueTableReference EuSouth1 = new("eu-south-1");

    public static readonly RegionGlueTableReference EuWest3 = new("eu-west-3");

    public static readonly RegionGlueTableReference EuSouth2 = new("eu-south-2");

    public static readonly RegionGlueTableReference EuCentral2 = new("eu-central-2");

    public static readonly RegionGlueTableReference EuCentral1 = new("eu-central-1");

    public static readonly RegionGlueTableReference EuNorth1 = new("eu-north-1");

    public static readonly RegionGlueTableReference EuWest1 = new("eu-west-1");

    public static readonly RegionGlueTableReference EuWest2 = new("eu-west-2");

    public static readonly RegionGlueTableReference MeSouth1 = new("me-south-1");

    public static readonly RegionGlueTableReference MeCentral1 = new("me-central-1");

    public static readonly RegionGlueTableReference IlCentral1 = new("il-central-1");

    public static readonly RegionGlueTableReference SaEast1 = new("sa-east-1");

    public static readonly RegionGlueTableReference MxCentral1 = new("mx-central-1");

    public static readonly RegionGlueTableReference ApEast2 = new("ap-east-2");

    public TResult Match<TResult>(Func<TResult> onUsWest1,
        Func<TResult> onUsWest2,
        Func<TResult> onUsEast1,
        Func<TResult> onUsEast2,
        Func<TResult> onAfSouth1,
        Func<TResult> onApEast1,
        Func<TResult> onApSouth2,
        Func<TResult> onApSoutheast1,
        Func<TResult> onApSoutheast2,
        Func<TResult> onApSoutheast3,
        Func<TResult> onApSoutheast5,
        Func<TResult> onApSoutheast4,
        Func<TResult> onApSoutheast7,
        Func<TResult> onApSouth1,
        Func<TResult> onApNortheast3,
        Func<TResult> onApNortheast1,
        Func<TResult> onApNortheast2,
        Func<TResult> onCaCentral1,
        Func<TResult> onCaWest1,
        Func<TResult> onEuSouth1,
        Func<TResult> onEuWest3,
        Func<TResult> onEuSouth2,
        Func<TResult> onEuCentral2,
        Func<TResult> onEuCentral1,
        Func<TResult> onEuNorth1,
        Func<TResult> onEuWest1,
        Func<TResult> onEuWest2,
        Func<TResult> onMeSouth1,
        Func<TResult> onMeCentral1,
        Func<TResult> onIlCentral1,
        Func<TResult> onSaEast1,
        Func<TResult> onMxCentral1,
        Func<TResult> onApEast2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UsWest1 => onUsWest1(),
            _ when this == UsWest2 => onUsWest2(),
            _ when this == UsEast1 => onUsEast1(),
            _ when this == UsEast2 => onUsEast2(),
            _ when this == AfSouth1 => onAfSouth1(),
            _ when this == ApEast1 => onApEast1(),
            _ when this == ApSouth2 => onApSouth2(),
            _ when this == ApSoutheast1 => onApSoutheast1(),
            _ when this == ApSoutheast2 => onApSoutheast2(),
            _ when this == ApSoutheast3 => onApSoutheast3(),
            _ when this == ApSoutheast5 => onApSoutheast5(),
            _ when this == ApSoutheast4 => onApSoutheast4(),
            _ when this == ApSoutheast7 => onApSoutheast7(),
            _ when this == ApSouth1 => onApSouth1(),
            _ when this == ApNortheast3 => onApNortheast3(),
            _ when this == ApNortheast1 => onApNortheast1(),
            _ when this == ApNortheast2 => onApNortheast2(),
            _ when this == CaCentral1 => onCaCentral1(),
            _ when this == CaWest1 => onCaWest1(),
            _ when this == EuSouth1 => onEuSouth1(),
            _ when this == EuWest3 => onEuWest3(),
            _ when this == EuSouth2 => onEuSouth2(),
            _ when this == EuCentral2 => onEuCentral2(),
            _ when this == EuCentral1 => onEuCentral1(),
            _ when this == EuNorth1 => onEuNorth1(),
            _ when this == EuWest1 => onEuWest1(),
            _ when this == EuWest2 => onEuWest2(),
            _ when this == MeSouth1 => onMeSouth1(),
            _ when this == MeCentral1 => onMeCentral1(),
            _ when this == IlCentral1 => onIlCentral1(),
            _ when this == SaEast1 => onSaEast1(),
            _ when this == MxCentral1 => onMxCentral1(),
            _ when this == ApEast2 => onApEast2(),
            _ => otherwise(Value)
        };

    public void Match(Action onUsWest1,
        Action onUsWest2,
        Action onUsEast1,
        Action onUsEast2,
        Action onAfSouth1,
        Action onApEast1,
        Action onApSouth2,
        Action onApSoutheast1,
        Action onApSoutheast2,
        Action onApSoutheast3,
        Action onApSoutheast5,
        Action onApSoutheast4,
        Action onApSoutheast7,
        Action onApSouth1,
        Action onApNortheast3,
        Action onApNortheast1,
        Action onApNortheast2,
        Action onCaCentral1,
        Action onCaWest1,
        Action onEuSouth1,
        Action onEuWest3,
        Action onEuSouth2,
        Action onEuCentral2,
        Action onEuCentral1,
        Action onEuNorth1,
        Action onEuWest1,
        Action onEuWest2,
        Action onMeSouth1,
        Action onMeCentral1,
        Action onIlCentral1,
        Action onSaEast1,
        Action onMxCentral1,
        Action onApEast2,
        Action<string> otherwise)
    {
        if (this == UsWest1) onUsWest1();
        else if (this == UsWest2) onUsWest2();
        else if (this == UsEast1) onUsEast1();
        else if (this == UsEast2) onUsEast2();
        else if (this == AfSouth1) onAfSouth1();
        else if (this == ApEast1) onApEast1();
        else if (this == ApSouth2) onApSouth2();
        else if (this == ApSoutheast1) onApSoutheast1();
        else if (this == ApSoutheast2) onApSoutheast2();
        else if (this == ApSoutheast3) onApSoutheast3();
        else if (this == ApSoutheast5) onApSoutheast5();
        else if (this == ApSoutheast4) onApSoutheast4();
        else if (this == ApSoutheast7) onApSoutheast7();
        else if (this == ApSouth1) onApSouth1();
        else if (this == ApNortheast3) onApNortheast3();
        else if (this == ApNortheast1) onApNortheast1();
        else if (this == ApNortheast2) onApNortheast2();
        else if (this == CaCentral1) onCaCentral1();
        else if (this == CaWest1) onCaWest1();
        else if (this == EuSouth1) onEuSouth1();
        else if (this == EuWest3) onEuWest3();
        else if (this == EuSouth2) onEuSouth2();
        else if (this == EuCentral2) onEuCentral2();
        else if (this == EuCentral1) onEuCentral1();
        else if (this == EuNorth1) onEuNorth1();
        else if (this == EuWest1) onEuWest1();
        else if (this == EuWest2) onEuWest2();
        else if (this == MeSouth1) onMeSouth1();
        else if (this == MeCentral1) onMeCentral1();
        else if (this == IlCentral1) onIlCentral1();
        else if (this == SaEast1) onSaEast1();
        else if (this == MxCentral1) onMxCentral1();
        else if (this == ApEast2) onApEast2();
        else otherwise(Value);
    }
}
