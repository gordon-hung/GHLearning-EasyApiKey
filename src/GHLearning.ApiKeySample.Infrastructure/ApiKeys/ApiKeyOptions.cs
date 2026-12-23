using GHLearning.ApiKeySample.Core.ApiKeys;

namespace GHLearning.ApiKeySample.Infrastructure.ApiKeys;
public record ApiKeyOptions
{
	public IReadOnlyCollection<ApiKeyEntity> ApiKeys { get; set; } = [];
}
