using ModularCrm.Ordering;
using ModularCrm.Catalog;
using ModularCrm.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace ModularCrm.DbMigrator;

[DependsOn(
    typeof(OrderingModule),
    typeof(CatalogModule),
    typeof(AbpAutofacModule),
    typeof(ModularCrmEntityFrameworkCoreModule),
    typeof(ModularCrmApplicationContractsModule)
)]
public class ModularCrmDbMigratorModule : AbpModule
{
}
