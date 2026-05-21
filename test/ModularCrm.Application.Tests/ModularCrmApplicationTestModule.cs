using ModularCrm.Ordering;
using ModularCrm.Catalog;
using Volo.Abp.Modularity;

namespace ModularCrm;

[DependsOn(
    typeof(OrderingModule),
    typeof(CatalogModule),
    typeof(ModularCrmApplicationModule),
    typeof(ModularCrmDomainTestModule)
)]
public class ModularCrmApplicationTestModule : AbpModule
{

}
