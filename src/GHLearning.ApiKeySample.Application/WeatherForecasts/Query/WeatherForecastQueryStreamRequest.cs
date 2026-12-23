using MediatR;

namespace GHLearning.ApiKeySample.Application.WeatherForecasts.Query;
public record WeatherForecastQueryStreamRequest(
	int Count) : IStreamRequest<WeatherForecastQueryResponse>;
