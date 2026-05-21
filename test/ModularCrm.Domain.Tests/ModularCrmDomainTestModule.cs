using ModularCrm.Ordering;
using ModularCrm.Catalog;
using Volo.Abp.Modularity;

namespace ModularCrm;

[DependsOn(
    typeof(OrderingModule),
    typeof(CatalogModule),
    typeof(ModularCrmDomainModule),
    typeof(ModularCrmTestBaseModule)
)]
public class ModularCrmDomainTestModule : AbpModule
{

}
