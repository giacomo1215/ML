using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

public record Point2D(double X, double Y)
{
    public override string ToString() => $"({X:F2}, {Y:F2})";
}

public class KMeans
{
    public int K { get; }
    public List<Point2D> Centroids { get; private set; } = new();

    public KMeans(int k)
    {
        if (k <= 0)
            throw new ArgumentException("K must be > 0");

        K = k;
    }

    public void Fit(List<Point2D> points, int maxIterations = 10)
    {
        if (points == null || points.Count < K)
            throw new ArgumentException("Points must be >= K");

        // Use first K points as initial centroids
        Centroids = points
            .Take(K)
            .Select(p => new Point2D(p.X, p.Y))
            .ToList();

        Console.WriteLine("[INITIAL CENTROIDS]");
        PrintCentroids();
        Console.WriteLine();

        List<int> assignments = Enumerable.Repeat(-1, points.Count).ToList();

        for (int iteration = 1; iteration <= maxIterations; ++iteration)
        {
            Console.WriteLine($"> ITERATION NUMBER {iteration}");

            var newAssignments = new List<int>();

            // Step 1: Assign each point to nearest centroid
            for (int i = 0; i < points.Count; ++i)
            {
                var point = points[i];
                int closestCluster = FindClosestCentroid(point);
                newAssignments.Add(closestCluster);

                Console.WriteLine($"Point {i + 1,2} {point} -> Cluster {closestCluster}");
            }

            Console.WriteLine();
            Console.WriteLine("CLUSTERS AFTER ASSIGNMENT");
            PrintClusters(points, newAssignments);
            Console.WriteLine();

            bool assignmentsUnchanged = assignments.SequenceEqual(newAssignments);
            assignments = newAssignments;

            // Step 2: Recompute centroids
            var updatedCentroids = new List<Point2D>();

            for (int cluster = 0; cluster < K; ++cluster)
            {
                var clusterPoints = points
                    .Where((p, index) => assignments[index] == cluster)
                    .ToList();

                if (clusterPoints.Count == 0)
                {
                    updatedCentroids.Add(Centroids[cluster]);
                    Console.WriteLine($"Cluster {cluster} is empty -> centroid unchanged");
                    continue;
                }

                double avgX = clusterPoints.Average(p => p.X);
                double avgY = clusterPoints.Average(p => p.Y);

                var newCentroid = new Point2D(avgX, avgY);
                updatedCentroids.Add(newCentroid);

                Console.WriteLine($"New centroid for cluster {cluster}: mean of {clusterPoints.Count} points = {newCentroid}");
            }

            Console.WriteLine();
            Console.WriteLine("UPDATED CENTROIDS");

            for (int c = 0; c < updatedCentroids.Count; ++c)
                Console.WriteLine($"Cluster {c}: {updatedCentroids[c]}");

            Console.WriteLine();

            bool centroidsUnchanged = Centroids.SequenceEqual(updatedCentroids);
            Centroids = updatedCentroids;

            if (assignmentsUnchanged || centroidsUnchanged)
            {
                Console.WriteLine("Convergence reached.");
                Console.WriteLine();
                break;
            }
        }

        Console.WriteLine("FINAL RESULT");
        PrintCentroids();
    }

	#region KMeans helpers
    private void PrintCentroids()
    {
        for (int i = 0; i < Centroids.Count; ++i)
            Console.WriteLine($"Cluster {i}: {Centroids[i]}");
    }

    private void PrintClusters(List<Point2D> points, List<int> assignments)
    {
        for (int cluster = 0; cluster < K; ++cluster)
        {
            var clusterPoints = points
                .Where((p, index) => assignments[index] == cluster)
                .ToList();

            Console.WriteLine($"Cluster {cluster}");
            foreach (var p in clusterPoints)
                Console.WriteLine($"    {p}");
        }
    }

    private int FindClosestCentroid(Point2D point)
    {
        double bestDistance = double.MaxValue;
        int bestIndex = -1;

        for (int i = 0; i < Centroids.Count; ++i)
        {
            double distance = SquaredDistance(point, Centroids[i]);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestIndex = i;
            }
        }

        return bestIndex;
    }

    private static double SquaredDistance(Point2D a, Point2D b)
    {
        double dx = a.X - b.X;
        double dy = a.Y - b.Y;

        return dx * dx + dy * dy;
    }
	#endregion
	
}

public static class Program
{
	public static void Main(String[] args)
	{
		string filePath = "points.txt";

		if (!File.Exists(filePath))
		{
			Console.WriteLine($"The following file does not exist: {filePath}");
			Console.WriteLine("Please insert this file into the root of the program.");
			return;
		}

		var points = LoadPoints(filePath);

		Console.WriteLine("POINTS LOADED:");
		for (int i = 0; i < points.Count; ++i)
		{
			Console.WriteLine($"Point n. {i}: {points[i].X:F2}, {points[i].Y:F2}");
		}
		Console.WriteLine();

		var model = new KMeans(3);
		model.Fit(points);
	}

	private static List<Point2D> LoadPoints(string filePath)
	{
		var points = new List<Point2D>();

		foreach (var line in File.ReadLines(filePath))
		{
			if (string.IsNullOrEmpty(line)) continue;

			var parts = line.Split(',', StringSplitOptions.TrimEntries);
			if (parts.Length != 2) throw new FormatException($"Invalid line: {line}");

			double x = double.Parse(parts[0], CultureInfo.InvariantCulture);
			double y = double.Parse(parts[1], CultureInfo.InvariantCulture);

			points.Add(new Point2D(x, y));
		}

		return points;
	}
}