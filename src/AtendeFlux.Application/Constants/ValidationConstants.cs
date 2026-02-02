namespace AtendeFlux.Application.Constants;

/// <summary>
/// Constantes de validação. Elimina números mágicos (Clean Code).
/// </summary>
public static class ValidationConstants
{
    /// <summary>Data/hora de início de agendamento deve ser maior que "agora" menos esta tolerância (horas).</summary>
    public const int AgendamentoDataMinimaHorasAtras = 1;

    /// <summary>Duração máxima de serviço em minutos (8 horas).</summary>
    public const int ServicoDuracaoMaximaMinutos = 480;

    /// <summary>Comprimento máximo para nome (cliente, serviço, empresa).</summary>
    public const int NomeMaxLength = 200;

    /// <summary>Comprimento máximo para email.</summary>
    public const int EmailMaxLength = 256;

    /// <summary>Comprimento mínimo para senha.</summary>
    public const int SenhaMinLength = 6;

    /// <summary>Comprimento máximo para senha.</summary>
    public const int SenhaMaxLength = 100;

    /// <summary>Comprimento máximo para telefone.</summary>
    public const int TelefoneMaxLength = 20;

    /// <summary>Comprimento do CNPJ (sem formatação).</summary>
    public const int CnpjLength = 14;

    /// <summary>Comprimento máximo do CNPJ (com formatação).</summary>
    public const int CnpjMaxLength = 18;

    /// <summary>Comprimento máximo para endpoint Web Push (URL).</summary>
    public const int PushEndpointMaxLength = 2000;

    /// <summary>Comprimento máximo para chave p256dh (base64url).</summary>
    public const int PushP256dhMaxLength = 500;

    /// <summary>Comprimento máximo para auth (base64url).</summary>
    public const int PushAuthMaxLength = 200;

    /// <summary>Comprimento máximo para rótulo do dispositivo.</summary>
    public const int PushDeviceLabelMaxLength = 100;
}
