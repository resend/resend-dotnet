using System.Text.Json;

namespace Resend.Tests;

/// <summary />
public class TemplateTests
{
    /// <summary />
    [Fact]
    public void Template_deserializes_updated_at()
    {
        const string json = """
            {
              "object": "template",
              "id": "34a080c9-b17d-4187-ad80-5af20266e535",
              "current_version_id": "b2693018-7abb-4b4b-b4cb-aeb8c7b1c4b8",
              "alias": "reset-password",
              "name": "reset-password",
              "status": "published",
              "published_at": "2023-10-06 23:47:56.678+00",
              "created_at": "2023-10-06 23:47:56.678+00",
              "updated_at": "2023-10-06 23:47:56.678+00",
              "has_unpublished_versions": false
            }
            """;

        var template = JsonSerializer.Deserialize<Template>( json );

        Assert.NotNull( template );
        Assert.Equal( new DateTime( 2023, 10, 6, 23, 47, 56, 678, DateTimeKind.Utc ), template!.MomentUpdated );
    }


    /// <summary />
    [Fact]
    public void Template_deserializes_null_updated_at()
    {
        const string json = """
            {
              "object": "template",
              "id": "34a080c9-b17d-4187-ad80-5af20266e535",
              "current_version_id": "b2693018-7abb-4b4b-b4cb-aeb8c7b1c4b8",
              "alias": "reset-password",
              "name": "reset-password",
              "status": "draft",
              "published_at": null,
              "created_at": "2023-10-06 23:47:56.678+00",
              "updated_at": null,
              "has_unpublished_versions": true
            }
            """;

        var template = JsonSerializer.Deserialize<Template>( json );

        Assert.NotNull( template );
        Assert.Equal( TemplateStatus.Draft, template!.Status );
        Assert.Null( template.MomentUpdated );
    }


    /// <summary />
    [Fact]
    public void TemplateSummary_list_deserializes_mixed_updated_at()
    {
        const string json = """
            {
              "object": "list",
              "has_more": false,
              "data": [
                {
                  "id": "e169aa45-1ecf-4183-9955-b1499d5701d3",
                  "name": "reset-password",
                  "status": "draft",
                  "published_at": null,
                  "created_at": "2023-10-06 23:47:56.678+00",
                  "updated_at": "2023-10-07 12:00:00.000+00",
                  "alias": "reset-password"
                },
                {
                  "id": "b7f9c2e1-1234-4abc-9def-567890abcdef",
                  "name": "welcome-message",
                  "status": "published",
                  "published_at": "2023-10-06 23:47:56.678+00",
                  "created_at": "2023-10-06 23:47:56.678+00",
                  "updated_at": null,
                  "alias": "welcome-message"
                }
              ]
            }
            """;

        var result = JsonSerializer.Deserialize<PaginatedResult<TemplateSummary>>( json );

        Assert.NotNull( result );
        Assert.Equal( 2, result!.Data.Count );
        Assert.Equal( new DateTime( 2023, 10, 7, 12, 0, 0, DateTimeKind.Utc ), result.Data[ 0 ].MomentUpdated );
        Assert.Null( result.Data[ 1 ].MomentUpdated );
    }
}
