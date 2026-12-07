using System.Net.Http;
using AmazonCleanRooms.Api;
using AmazonCleanRooms.Core;
using AmazonCleanRooms.Core.Configuration;
using AmazonCleanRooms.Core.Logging;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Clean Rooms Service. 3 operation(s).
/// </summary>
public sealed class AmazonCleanRoomsClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCleanRoomsClient(HttpClient httpClient, AmazonCleanRoomsClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCleanRoomsClient/2022-02-17 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2022-02-17"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CLEAN_ROOMS_LOG"),
            "AmazonCleanRoomsClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Analysislogexports Analysislogexports => field ??= new Analysislogexports(_rawClient, _server, _auth);

    public AnalysisruleApi AnalysisruleApi => field ??= new AnalysisruleApi(_rawClient, _server, _auth);

    public Analysistemplates Analysistemplates => field ??= new Analysistemplates(_rawClient, _server, _auth);

    public Changerequests Changerequests => field ??= new Changerequests(_rawClient, _server, _auth);

    public Collaborations Collaborations => field ??= new Collaborations(_rawClient, _server, _auth);

    public ConfiguredTables ConfiguredTables => field ??= new ConfiguredTables(_rawClient, _server, _auth);

    public Configuredaudiencemodelassociations Configuredaudiencemodelassociations =>
        field ??= new Configuredaudiencemodelassociations(_rawClient, _server, _auth);

    public Configuredtableassociations Configuredtableassociations =>
        field ??= new Configuredtableassociations(_rawClient, _server, _auth);

    public Idmappingtables Idmappingtables => field ??= new Idmappingtables(_rawClient, _server, _auth);

    public Idnamespaceassociations Idnamespaceassociations =>
        field ??= new Idnamespaceassociations(_rawClient, _server, _auth);

    public Intermediatetables Intermediatetables => field ??= new Intermediatetables(_rawClient, _server, _auth);

    public Memberships Memberships => field ??= new Memberships(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Privacybudgettemplates Privacybudgettemplates =>
        field ??= new Privacybudgettemplates(_rawClient, _server, _auth);

    public ProtectedQueries ProtectedQueries => field ??= new ProtectedQueries(_rawClient, _server, _auth);

    public Protectedjobs Protectedjobs => field ??= new Protectedjobs(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
