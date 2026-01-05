namespace Loans.Tests.DomainTests;

using Loans.Domain.Entities;
using Loans.Domain.Enums;
using Loans.Domain.Exceptions;

public class LoanTests
{
    [Fact]
    public void Create_ConDatosValidos_CreaPrestamoCorrectamente()
    {
        var userId = Guid.NewGuid();
        var amount = 10000m;
        var termInMonths = 12;
        var purpose = "Préstamo personal";

        var loan = Loan.Create(userId, amount, termInMonths, purpose);

        Assert.NotEqual(Guid.Empty, loan.Id);
        Assert.Equal(userId, loan.UserId);
        Assert.Equal(amount, loan.Amount);
        Assert.Equal(termInMonths, loan.TermInMonths);
        Assert.Equal(purpose, loan.Purpose);
        Assert.Equal(LoanStatus.Pending, loan.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Create_ConMontoInvalido_LanzaDomainException(decimal invalidAmount)
    {
        var userId = Guid.NewGuid();

        var exception = Assert.Throws<DomainException>(() =>
            Loan.Create(userId, invalidAmount, 12, "Propósito"));

        Assert.Contains("mayor a cero", exception.Message);
    }

    [Fact]
    public void Approve_PrestamoPendiente_CambiaEstadoAAprobado()
    {
        var loan = Loan.Create(Guid.NewGuid(), 5000m, 6, "Compra de equipo");

        loan.Approve();

        Assert.Equal(LoanStatus.Approved, loan.Status);
        Assert.NotNull(loan.ApprovedAt);
    }

    [Fact]
    public void Approve_PrestamoYaAprobado_LanzaInvalidLoanStateException()
    {
        var loan = Loan.Create(Guid.NewGuid(), 5000m, 12, "Test");
        loan.Approve();

        Assert.Throws<InvalidLoanStateException>(() => loan.Approve());
    }

    [Fact]
    public void Reject_PrestamoPendienteConRazon_CambiaEstadoARechazado()
    {
        var loan = Loan.Create(Guid.NewGuid(), 50000m, 36, "Préstamo grande");
        var reason = "Monto excede el límite permitido";

        loan.Reject(reason);

        Assert.Equal(LoanStatus.Rejected, loan.Status);
        Assert.NotNull(loan.RejectedAt);
        Assert.Equal(reason, loan.RejectionReason);
    }
}

