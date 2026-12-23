using GHLearning.ApiKeySample.SharedKernel;

namespace GHLearning.ApiKeySample.Infrastructure;

internal class SequentialGuidGenerator : ISequentialGuidGenerator
{
	public Guid NewId() => SequentialGuid.GuidV7.NewGuid();
}
