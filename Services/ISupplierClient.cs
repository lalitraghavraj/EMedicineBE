namespace EMedicineBE.Services
{
    /// <summary>
    /// Calls the external supplier API. Depend on this interface (not the class),
    /// so tests can pass a fake supplier instead of calling the real one.
    /// </summary>
    public interface ISupplierClient
    {
        /// <summary>Returns the supplier's current stock for a medicine.</summary>
        Task<int> GetStockAsync(int medicineId, CancellationToken ct);
    }
}
