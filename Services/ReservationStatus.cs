namespace library.Services
{
    public static class ReservationStatus
    {
        public const string Pending = "PENDING";
        public const string Ready = "READY";
        public const string Fulfilled = "FULFILLED";
        public const string Rejected = "REJECTED";
        public const string Canceled = "CANCELED";
        public const string Expired = "EXPIRED";

        // reservations still waiting for something
        public static readonly string[] Open = { Pending, Ready };
    }
}
