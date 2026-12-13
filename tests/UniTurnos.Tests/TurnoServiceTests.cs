using UniTurnos.Core;
using Xunit;

namespace UniTurnos.Tests;

public class TurnoServiceTests
{
    [Fact]
    public void RegistrarTurno_DatosValidos_RetornaConfirmacion()
    {
        var servicio = new TurnoService();
        var resultado = servicio.RegistrarTurno("2026-0145", "Inscripción");
        Assert.Contains("2026-0145", resultado);
    }

    [Fact]
    public void RegistrarTurno_MatriculaVacia_LanzaExcepcion()
    {
        var servicio = new TurnoService();
        Assert.Throws<ArgumentException>(() => servicio.RegistrarTurno("", "Inscripción"));
    }
}
