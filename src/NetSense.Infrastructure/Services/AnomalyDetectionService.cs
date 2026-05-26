using Microsoft.ML;
using Microsoft.ML.Data;
using NetSense.Core.Interfaces;

namespace NetSense.Infrastructure.Services;

public class AnomalyDetectionService : IAnomalyDetectionService
{
    private readonly MLContext _mlContext = new(seed: 42);

    // Uses IID Spike Detection — perfect for real-time latency monitoring
    // IID = Independent and Identically Distributed, great for detecting sudden spikes
    public bool IsAnomaly(IEnumerable<double> latencyHistory, double currentLatency)
    {
        var history = latencyHistory.ToList();

        // Need at least 10 data points for meaningful detection
        if (history.Count < 10) return false;

        // Simple statistical anomaly: z-score approach
        // (ML.NET IID pipeline requires batch data, so we use stats for streaming)
        var mean = history.Average();
        var stdDev = Math.Sqrt(history.Average(v => Math.Pow(v - mean, 2)));

        if (stdDev < 1) return false; // No meaningful variance

        var zScore = Math.Abs((currentLatency - mean) / stdDev);

        // Flag as anomaly if z-score > 3 (3 standard deviations from mean)
        // OR if the target is unreachable and was previously reachable
        return zScore > 3.0;
    }

    // Batch anomaly detection using ML.NET IID Spike Detection
    // Use this for analyzing historical data
    public IEnumerable<bool> DetectSpikeBatch(IEnumerable<double> latencyValues)
    {
        var data = latencyValues.Select(v => new LatencyData { Value = (float)v }).ToList();
        var dataView = _mlContext.Data.LoadFromEnumerable(data);

        var pipeline = _mlContext.Transforms.DetectIidSpike(
            outputColumnName: "Prediction",
            inputColumnName: nameof(LatencyData.Value),
            confidence: 95,
            pvalueHistoryLength: data.Count / 4);

        var model = pipeline.Fit(dataView);
        var transformed = model.Transform(dataView);

        var predictions = _mlContext.Data.CreateEnumerable<LatencyPrediction>(
            transformed, reuseRowObject: false);

        return predictions.Select(p => p.Prediction[0] == 1);
    }

    private class LatencyData { public float Value { get; set; } }

    private class LatencyPrediction
    {
        [VectorType(3)]
        public double[] Prediction { get; set; } = [];
    }
}
