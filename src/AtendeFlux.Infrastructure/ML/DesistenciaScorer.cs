namespace AtendeFlux.Infrastructure.Scoring;

/// <summary>Scoring de probabilidade de falta: fórmula heurística baseada em histórico, horário, dia e antecedência. Pode ser trocado por modelo ML.NET treinado.</summary>
public class DesistenciaScorer
{
    /// <summary>Calcula probabilidade de falta (0 a 1).</summary>
    public float Predict(DesistenciaModelInput input)
    {
        float score = 0.2f;
        if (input.TaxaFaltasCliente > 0) score += Math.Min(0.4f, input.TaxaFaltasCliente);
        if (input.TotalAgendamentosCliente < 3) score += 0.1f;
        if (input.AntecedenciaDias > 7) score += 0.15f;
        if (input.HoraDoDia < 8 || input.HoraDoDia > 18) score += 0.1f;
        if (input.DiaSemana == 0 || input.DiaSemana == 6) score += 0.05f;
        return Math.Clamp(score, 0f, 1f);
    }
}
