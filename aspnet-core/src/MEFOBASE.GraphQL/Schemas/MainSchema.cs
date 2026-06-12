using Abp.Dependency;
using GraphQL.Types;
using GraphQL.Utilities;
using MEFOBASE.Queries.Container;
using System;

namespace MEFOBASE.Schemas
{
    public class MainSchema : Schema, ITransientDependency
    {
        public MainSchema(IServiceProvider provider) :
            base(provider)
        {
            Query = provider.GetRequiredService<QueryContainer>();
        }
    }
}