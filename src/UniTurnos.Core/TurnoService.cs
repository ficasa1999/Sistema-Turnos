namespace UniTurnos.Core;

public class TurnoService
{
    private const string Prefijo = "Turno confirmado para ";
    private const string Separador = " - ";

    public string RegistrarTurno(string matricula, string tramite)
    {
        if (string.IsNullOrWhiteSpace(matricula))
            throw new ArgumentException("La matrícula es obligatoria.", nameof(matricula));

        if (string.IsNullOrWhiteSpace(tramite))
            throw new ArgumentException("El trámite es obligatorio.", nameof(tramite));

        ReadOnlySpan<char> mat = matricula.AsSpan().Trim();
        ReadOnlySpan<char> tra = tramite.AsSpan().Trim();

        int longitudTotal = Prefijo.Length + mat.Length + Separador.Length + tra.Length;

        return string.Create(longitudTotal, (matricula, tramite), static (buffer, state) =>
        {
            ReadOnlySpan<char> m = state.matricula.AsSpan().Trim();
            ReadOnlySpan<char> t = state.tramite.AsSpan().Trim();

            int pos = 0;
            Prefijo.AsSpan().CopyTo(buffer.Slice(pos));
            pos += Prefijo.Length;

            for (int i = 0; i < m.Length; i++)
            {
                buffer[pos + i] = char.ToUpperInvariant(m[i]);
            }
            pos += m.Length;

            Separador.AsSpan().CopyTo(buffer.Slice(pos));
            pos += Separador.Length;

            t.CopyTo(buffer.Slice(pos));
        });
    }
}
