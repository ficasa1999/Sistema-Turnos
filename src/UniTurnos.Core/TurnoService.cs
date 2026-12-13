namespace UniTurnos.Core;

public class TurnoService
{
    public string RegistrarTurno(string matricula, string tramite)
    {
        if (string.IsNullOrWhiteSpace(matricula))
            throw new ArgumentException("La matrícula es obligatoria.", nameof(matricula));

        if (string.IsNullOrWhiteSpace(tramite))
            throw new ArgumentException("El trámite es obligatorio.", nameof(tramite));

        return $"Turno confirmado para {matricula.Trim().ToUpper()} - {tramite.Trim()}";
    }
}
