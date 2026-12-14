namespace EMedicineBE.Services
{
    /// <summary>
    /// Typed HttpClient for the supplier API.
    /// The HttpClient is created and configured by IHttpClientFactory (see Program.cs):
    /// base address, timeout and resilience (retry, circuit breaker) are set there,
    /// and the factory pools connections, so there is no socket exhaustion.
    /// Never create "new HttpClient()" per call.
    /// </summary>
    public class SupplierClient(HttpClient http) : ISupplierClient
    {
        public async Task<int> GetStockAsync(int medicineId, CancellationToken ct)
        {
            var body = await http.GetStringAsync($"stock/{medicineId}", ct);

            return int.TryParse(body, out var stock)
                ? stock
                : throw new InvalidOperationException($"Unexpected stock response from supplier: '{body}'");
        }
    }
}
