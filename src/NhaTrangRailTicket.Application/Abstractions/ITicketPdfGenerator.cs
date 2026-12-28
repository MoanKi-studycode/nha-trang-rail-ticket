using NhaTrangRailTicket.Application.DTOs;

namespace NhaTrangRailTicket.Application.Abstractions;

public interface ITicketPdfGenerator
{
    byte[] Generate(IReadOnlyList<BoardingPass> boardingPasses);
}
