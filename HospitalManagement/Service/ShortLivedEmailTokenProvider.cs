using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HospitalManagement.Service {
    public class ShortLivedEmailTokenProviderOptions : DataProtectionTokenProviderOptions {
        public ShortLivedEmailTokenProviderOptions() {
            Name = "ShortLivedEmail";
            TokenLifespan = TimeSpan.FromMinutes(10);
            }
        }

    public class ShortLivedEmailTokenProvider<TUser>
        : DataProtectorTokenProvider<TUser> where TUser : class {
        public ShortLivedEmailTokenProvider(
            IDataProtectionProvider dataProtectionProvider,
            IOptions<ShortLivedEmailTokenProviderOptions> options,
            ILogger<DataProtectorTokenProvider<TUser>> logger)
            : base(dataProtectionProvider, options, logger) { }
        }
    }