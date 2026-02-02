namespace AtendeFlux.Infrastructure.Options;

/// <summary>Opções para expiração de trial (configuração por ambiente).</summary>
public class TrialExpiracaoOptions
{
    public const string SectionName = "TrialExpiracao";

    /// <summary>Dias antes do vencimento para enviar aviso (ex: 7, 3, 1).</summary>
    public int[] DiasAvisoAntecedencia { get; set; } = { 7, 3, 1 };

    /// <summary>Se true, bloqueia empresa ao expirar trial. Se false, apenas avisa.</summary>
    public bool BloquearAoExpirar { get; set; } = true;
}
