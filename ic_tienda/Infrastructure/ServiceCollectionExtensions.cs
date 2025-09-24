using ic_tienda_business.Admin.Jwt;
using ic_tienda_business.Admin.Repositories;
using ic_tienda_business.Admin.Services;
using ic_tienda_business.Dtos.Otros;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IRepositories.Mobile;
using ic_tienda_business.IRepositories.Mobile.Jwt;
using ic_tienda_business.IRepositories.Reports;
using ic_tienda_business.IRepositories.VerificationCode;
using ic_tienda_business.IServices;
using ic_tienda_business.IServices.Auth;
using ic_tienda_business.IServices.Images;
using ic_tienda_business.IServices.Mobile;
using ic_tienda_business.IServices.ModelAi;
using ic_tienda_business.IServices.Reports;
using ic_tienda_business.IServices.Voucher;
using ic_tienda_data.Admin.Jwt;
using ic_tienda_data.Admin.Repositories;
using ic_tienda_data.Admin.Services;
using ic_tienda_data.Repositories;
using ic_tienda_data.Repositories.Mobile;
using ic_tienda_data.Repositories.Mobile.Jwt;
using ic_tienda_data.Repositories.Reports;
using ic_tienda_data.Repositories.VerificationCode;
using ic_tienda_data.Services;
using ic_tienda_data.Services.Auth;
using ic_tienda_data.Services.Image;
using ic_tienda_data.Services.Mobile;
using ic_tienda_data.Services.ModelAi;
using ic_tienda_data.Services.Reports;
using ic_tienda_data.Services.Voucher;
using static ic_tienda_data.Services.Voucher.NubefactService;

namespace ic_tienda.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMyServices(this IServiceCollection services, ConfigurationManager configuration)
        {
            // Inyeccion de dependencias
            services.AddScoped<IAddressRepository, AddressRepository>();
            services.AddScoped<IAddressService, AddressService>();

            services.AddScoped<ICardRepository, CardRepository>();
            services.AddScoped<ICardService, CardService>();

            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICategoryService, CategoryService>();

            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<ICompanyService, CompanyService>();

            services.AddScoped<ICustomerDetailRepository, CustomerDetailRepository>();
            services.AddScoped<ICustomerDetailService, CustomerDetailService>();

            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ICustomerService, CustomerService>();

            services.AddScoped<IDiscountRepository, DiscountRepository>();
            services.AddScoped<IDiscountService, DiscountService>();

            services.AddScoped<IFavoriteRepository, FavoriteRepository>();
            services.AddScoped<IFavoriteService, FavoriteService>();

            services.AddScoped<IOptionDetailRepository, OptionDetailRepository>();
            services.AddScoped<IOptionDetailService, OptionDetailService>();

            services.AddScoped<IOptionRepository, OptionRepository>();
            services.AddScoped<IOptionService, OptionService>();

            services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
            services.AddScoped<IOrderDetailService, OrderDetailService>();

            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderService, OrderService>();

            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IPaymentService, PaymentService>();

            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IPermissionService, PermissionService>();

            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductService, ProductService>();

            services.AddScoped<IReceiptRepository, ReceiptRepository>();
            services.AddScoped<IReceiptService, ReceiptService>();

            // Imagenes
            services.AddScoped<IFirebaseStorageService, FirebaseStorageService>();
            services.AddScoped<IImageServiceLocal, ImageServiceLocal>();
            services.AddScoped<IImageService, ImageService>();

            // Configuración de Email
            services.Configure<EmailSettings>(configuration.GetSection("Email"));
            services.AddScoped<EmailService>();
            services.AddScoped<EmailOrderService>();
            services.AddScoped<VerificationEmailService>();

            // Configuracion de inicio correo
            services.AddScoped<IVerificationCodeRepository, VerificationCodeRepository>();
            services.AddScoped<IVerificationCodeService, VerificationCodeService>();

            // Para token
            //services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            //services.AddSingleton<IJwtTokenGeneratorUser, JwtTokenGeneratorUser>();

            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddScoped<IJwtTokenGeneratorUser, JwtTokenGeneratorUser>();
            services.AddScoped<IJwtTokenGeneratorUserMobile, JwtTokenGeneratorUserMobile>();

            services.AddScoped<IAuthenticationUserService, AuthenticationUserService>();
            services.AddScoped<IAuthenticationUserRepository, AuthenticationUserRepository>();

            services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();
            services.AddScoped<IUserPermissionService, UserPermissionService>();

            //PARA PDF
            services.AddScoped<IPdfGeneratorService, PdfGeneratorService>();

            // Reportes
            services.AddScoped<ITopSoldProductsRepository, TopSoldProductsRepository>();
            services.AddScoped<ITopSoldProductsService, TopSoldProductsService>();

            services.AddScoped<ISalesReportRepository, SalesReportRepository>();
            services.AddScoped<ISalesReportService, SalesReportService>();

            services.AddScoped<ITopCustomersRepository, TopCustomersRepository>();
            services.AddScoped<ITopCustomersService, TopCustomersService>();

            services.AddScoped<ITopOptionsRepository, TopOptionsRepository>();
            services.AddScoped<ITopOptionsService, TopOptionsService>();

            //PARA MOBILE
            services.AddScoped<IOrderMobileRepository, OrderMobileRepository>();
            services.AddScoped<IOrderMobileService, OrderMobileService>();

            services.AddScoped<IAuthMobileRepository, AuthMobileRepository>();
            services.AddScoped<IAuthMobileService, AuthMobileService>();

            // services.AddScoped<IFCMService, FCMService>();
            services.AddHttpClient<IFCMService, FCMService>();

            // Para Auth con Google
            services.AddScoped<IAuthGoogleService, AuthGoogleService>();

            // Para Model AI
            services.AddScoped<IQuestionService, QuestionService>();
            services.AddScoped<IPredictQuestion, PredictQuestion>();

            // Configuración del HttpClient para Nubefact
            services.AddHttpClient<INubefactService, NubefactService>((provider, client) =>
            {
                var config = provider.GetRequiredService<IConfiguration>().GetSection("Nubefact").Get<NubefactConfig>();
                client.BaseAddress = new Uri(config.ApiUrl);
                client.DefaultRequestHeaders.Add("Authorization", $"Token token={config.ApiToken}");
            });

            return services;
        }
    }
}