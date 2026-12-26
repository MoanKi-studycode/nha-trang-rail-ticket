using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Application.Abstractions;

public interface IPasswordVerifier
{
    bool Verify(NhanVien? employee, string password);
}
