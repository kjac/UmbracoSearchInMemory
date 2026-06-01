using Examine.Lucene;
using Site.Examine;
using Umbraco.Cms.Search.Core;

namespace Site.DependencyInjection;

public static class MyUmbracoBuilderExtensions
{
    public static IUmbracoBuilder UseInMemoryExamine(this IUmbracoBuilder builder)
    {
        // Use in-memory directories for all the default search indexes
        foreach (var indexAlias in new[]
                 {
                     Constants.IndexAliases.DraftContent,
                     Constants.IndexAliases.DraftMedia,
                     Constants.IndexAliases.DraftMembers,
                     Constants.IndexAliases.PublishedContent
                 })
        {
            builder
                .Services
                .Configure<LuceneDirectoryIndexOptions>(
                    indexAlias,
                    options => options.DirectoryFactory = new InMemoryDirectoryFactory());
        }

        return builder;
    }
}