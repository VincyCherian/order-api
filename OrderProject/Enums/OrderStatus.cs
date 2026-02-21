namespace OrderProject.Enums
{
    public enum OrderStatus
    {
        Pending = 0,
        Completed = 1,
        Cancelled = 2
    }

    public enum ResultStatus
    { 
        Failed = 0,
        Success = 1,
        OrderAlreadyCompleted = 2,
        NotFound = 3,
        CancelledOrder =4
    }
}
