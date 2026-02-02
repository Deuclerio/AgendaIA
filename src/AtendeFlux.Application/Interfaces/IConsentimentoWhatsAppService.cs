using AtendeFlux.Application.DTOs.Juridico;

namespace AtendeFlux.Application.Interfaces;

/// <summary>Serviço de opt-in documentado para WhatsApp.</summary>
public interface IConsentimentoWhatsAppService
{
    Task<ConsentimentoWhatsAppRegistradoDto?> RegistrarOptInAsync(RegistrarConsentimentoWhatsAppDto dto, CancellationToken ct = default);
    Task<bool> ClienteTemConsentimentoAsync(Guid empresaId, string telefoneNormalizado, CancellationToken ct = default);
    Task<bool> RevogarConsentimentoAsync(Guid empresaId, string telefoneNormalizado, CancellationToken ct = default);
}
