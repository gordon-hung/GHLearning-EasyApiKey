namespace GHLearning.ApiKeySample.Core.ApiKeys;

public interface IApiKeyRepository
{
	Task<bool> ValidationAsync(string secret, CancellationToken cancellationToken = default);
}
