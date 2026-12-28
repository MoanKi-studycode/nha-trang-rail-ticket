namespace NhaTrangRailTicket.Application.Services;

public enum BusinessError
{
    DiscountPolicyNotActive,
    SeatHoldLost,
    SeatAlreadyTicketed,
    NoOpenShift,
    TicketNotPayable,
    NothingToCollect,
    TransferRequestInvalid,
    TransferAlreadyUsed,
    TicketNotPrintable,
    TicketNotExchangeable,
    TicketNotReplaceable,
    NewTicketNotUsable,
    ExchangeReturnNotPending,
    ExchangePaymentNotConfirmed,
    NotEnoughCash,
    TripAlreadyDeparted,
    ShiftAlreadyOpen,
    ShiftNotFound,
    PaymentNotInShift,
    PendingExchangeReturnsRemain,
    HeldTicketsRemain,
    UnreconciledPaymentsRemain
}
