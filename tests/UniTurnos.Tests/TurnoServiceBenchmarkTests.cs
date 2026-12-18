using System.Diagnostics;
using UniTurnos.Core;
using Xunit;

namespace UniTurnos.Tests;

public class TurnoServiceBenchmarkTests
{
    [Fact]
    public void RegistrarTurno_MonitoreoRendimientoYMemoria()
    {
        var service = new TurnoService();
        const int iteraciones = 200_000;

        // Calentamiento (JIT) para una medición estable
        for (int i = 0; i < 1_000; i++)
            _ = service.RegistrarTurno("  2026-0001  ", "  Inscripción  ");

        long memoriaAntes = GC.GetAllocatedBytesForCurrentThread();
        var sw = Stopwatch.StartNew();

        for (int i = 0; i < iteraciones; i++)
        {
            _ = service.RegistrarTurno("  2026-0001  ", "  Inscripción  ");
        }

        sw.Stop();
        long memoriaDespues = GC.GetAllocatedBytesForCurrentThread();
        double mbAsignados = (memoriaDespues - memoriaAntes) / (1024.0 * 1024.0);

        Console.WriteLine("=== RESULTADO MONITOREO ===");
        Console.WriteLine($"Iteraciones: {iteraciones:N0}");
        Console.WriteLine($"Tiempo total: {sw.Elapsed.TotalMilliseconds:F2} ms");
        Console.WriteLine($"Memoria asignada: {mbAsignados:F2} MB");
        Console.WriteLine("===========================");
    }
}
