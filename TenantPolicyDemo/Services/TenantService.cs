namespace TenantPolicyDemo.Services
{
    public class TenantService : ITenantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int TenantId
        {
            get
            {
                var header = _httpContextAccessor.HttpContext?
                    .Request.Headers["X-Tenant-Id"]
                    .FirstOrDefault();

                if (!int.TryParse(header, out var tenantId))
                {
                    throw new UnauthorizedAccessException(
                        "Tenant ID is missing or invalid.");
                }

                return tenantId;
            }
        }
    }
}
