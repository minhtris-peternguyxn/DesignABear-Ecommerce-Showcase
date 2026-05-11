namespace DesignABear.Services.Configurations
{
    /// <summary>
    /// Centralized commission rate constants used across OrderService, PaymentService, and ProductionJobService.
    /// Craftsman gets 70% of assembly cost, QC gets 30%.
    /// </summary>
    public static class CommissionConstants
    {
        /// <summary>
        /// Craftsman's share of the total assembly cost (70%).
        /// </summary>
        public const decimal CraftsmanShareRate = 0.70m;

        /// <summary>
        /// QC inspector's share of the total assembly cost (30%).
        /// </summary>
        public const decimal QcShareRate = 0.30m;
    }
}
