using ic_tienda_data.sources.BaseDeDatos.Models;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.sources.BaseDeDatos.Seeds
{
    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            #region Company
            // Semilla para la tabla Company
            modelBuilder.Entity<Company>().HasData(
                new Company
                {
                    Id = 1,
                    Name = "Polleria Rivera",
                    Email = "polleriarivera@gmail.com",
                    Ruc = "10444813682",
                    Location = "Av. San Martin, San Agustín de Cajas 12100",
                    PhoneN = "949589660 , 946858888",
                    LogoUrl = "compania_1.png",
                    BusinessOpeningTimeLab = new TimeSpan(11, 0, 0),
                    BusinessClosingTimeLab = new TimeSpan(23, 55, 0),
                    BusinessOpeningTimeFin = new TimeSpan(10, 0, 0),
                    BusinessClosingTimeFin = new TimeSpan(23, 55, 0),
                    BusinessDays = new List<DayOfWeek> { (DayOfWeek)1, (DayOfWeek)2, (DayOfWeek)3, (DayOfWeek)4, (DayOfWeek)5, (DayOfWeek)6, (DayOfWeek)7 }
                }
            );
            #endregion Company

            #region Permisos
            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 1, Name = "productoVer", Description = "Permiso para ver productos" },
                new Permission { Id = 2, Name = "productoCrear", Description = "Permiso para crear productos" },
                new Permission { Id = 3, Name = "productoEditar", Description = "Permiso para editar productos" },

                new Permission { Id = 4, Name = "categoriaVer", Description = "Permiso para ver categorías" },
                new Permission { Id = 5, Name = "categoriaCrear", Description = "Permiso para crear categorías" },
                new Permission { Id = 6, Name = "categoriaEditar", Description = "Permiso para editar categorías" },

                new Permission { Id = 7, Name = "descuentoVer", Description = "Permiso para ver descuentos" },
                new Permission { Id = 8, Name = "descuentoCrear", Description = "Permiso para crear descuentos" },
                new Permission { Id = 9, Name = "descuentoEditar", Description = "Permiso para editar descuentos" },
                new Permission { Id = 10, Name = "descuentoEliminar", Description = "Permiso para eliminar descuentos" },

                new Permission { Id = 11, Name = "opcionVer", Description = "Permiso para ver opciones" },
                new Permission { Id = 12, Name = "opcionCrear", Description = "Permiso para crear opciones" },
                new Permission { Id = 13, Name = "opcionEditar", Description = "Permiso para editar opciones" },
                new Permission { Id = 14, Name = "opcionEliminar", Description = "Permiso para eliminar opciones" },

                new Permission { Id = 15, Name = "pedidoVer", Description = "Permiso para ver pedidos" },
                new Permission { Id = 16, Name = "pedidoEditar", Description = "Permiso para editar pedidos" },

                new Permission { Id = 17, Name = "usuarioVer", Description = "Permiso para ver usuarios" },
                new Permission { Id = 18, Name = "usuarioCrear", Description = "Permiso para crear usuarios" },
                new Permission { Id = 19, Name = "usuarioEditar", Description = "Permiso para editar usuarios" },
                new Permission { Id = 20, Name = "usuarioEliminar", Description = "Permiso para eliminar usuarios" },

                new Permission { Id = 21, Name = "cartaVer", Description = "Permiso para ver cartas" },
                new Permission { Id = 22, Name = "cartaCrear", Description = "Permiso para crear cartas" },
                new Permission { Id = 23, Name = "cartaEditar", Description = "Permiso para editar cartas" },
                new Permission { Id = 24, Name = "cartaEliminar", Description = "Permiso para eliminar cartas" },

                new Permission { Id = 25, Name = "clienteVer", Description = "Permiso para ver clientes" },

                new Permission { Id = 26, Name = "panelAdministrador", Description = "Permiso para acceder al panel del administrador" },

                new Permission { Id = 27, Name = "admin", Description = "Tiene todos los permisos" },
                new Permission { Id = 28, Name = "generarComprobante", Description = "Tiene Permiso para generar los comprabantes" }


            );
            #endregion Permisos

            #region User
            // Semilla para la tabla User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "Charles Revolo Hinostroza",
                    Email = "admin@admin.com",
                    Role = "Administrador",
                    Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    CompanyId = 1
                },
                new User
                {
                    Id = 2,
                    Name = "Pedro de la Vega Enrique",
                    Email = "vendedor@gmail.com",
                    Role = "Vendedor",
                    Password = BCrypt.Net.BCrypt.HashPassword("123456"),
                    CompanyId = 1
                },
                new User
                {
                    Id = 3,
                    Name = "Richar Revolo",
                    Email = "revolohinostrozacharles@gmail.com",
                    Role = "Repartidor",
                    Password = BCrypt.Net.BCrypt.HashPassword("123456"),
                    CompanyId = 1
                }
            );

            #endregion User

            #region PersmissionsUser
            // Semilla para la tabla PermissionsUser
            modelBuilder.Entity<PermissionUser>().HasData(
              new PermissionUser
              {
                  UserId = 1,
                  PermissionId = 27
              },
              new PermissionUser
              {
                  UserId = 2,
                  PermissionId = 15
              },
              new PermissionUser
              {
                  UserId = 2,
                  PermissionId = 16
              },
              new PermissionUser
              {
                  UserId = 2,
                  PermissionId = 26
              },
              new PermissionUser
              {
                  UserId = 2,
                  PermissionId = 28
              },
              new PermissionUser
              {
                  UserId = 3,
                  PermissionId = 15
              },
              new PermissionUser
              {
                  UserId = 3,
                  PermissionId = 16
              }
            );
            #endregion PersmissionsUser

            #region Customer
            // Semillas para la tabla Customer
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = 1,
                    Email = "andrea.morales@gmail.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("Andrea#2024"),
                    IsEmailVerified = true,
                    VerificationToken = ""
                },
                new Customer
                {
                    Id = 2,
                    Email = "roberto.torres@outlook.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("RobT_456"),
                    IsEmailVerified = true,
                    VerificationToken = ""
                },
                new Customer
                {
                    Id = 3,
                    Email = "valentina.silva@yahoo.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("Valen@2024"),
                    IsEmailVerified = true,
                    VerificationToken = ""
                },
                new Customer
                {
                    Id = 4,
                    Email = "javier.lopez@hotmail.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("Javi_Lpz!"),
                    IsEmailVerified = true,
                    VerificationToken = ""
                },
                new Customer
                {
                    Id = 5,
                    Email = "camila.ramos@gmail.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("CamiR_2024"),
                    IsEmailVerified = true,
                    VerificationToken = ""
                },
                new Customer
                {
                    Id = 6,
                    Email = "martin.gonzales@protonmail.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("Mart1n$123"),
                    IsEmailVerified = true,
                    VerificationToken = ""
                },
                new Customer
                {
                    Id = 7,
                    Email = "sofia.martinez@gmail.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("Sofi_Mtz456"),
                    IsEmailVerified = true,
                    VerificationToken = ""
                },
                new Customer
                {
                    Id = 8,
                    Email = "daniel.castro@outlook.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("DaniC@789"),
                    IsEmailVerified = true,
                    VerificationToken = ""
                }
            );
            #endregion Customer

            #region CustomerDetail
            modelBuilder.Entity<CustomerDetail>().HasData(
                new CustomerDetail
                {
                    Id = 1,
                    CustomerType = "persona natural",
                    DocumentType = "DNI",
                    DocumentNumber = "45876231",
                    Names = "Andrea Paola Morales Huamán",
                    PhoneN = "987654310",
                    CustomerId = 1
                },
                new CustomerDetail
                {
                    Id = 2,
                    CustomerType = "persona natural",
                    DocumentType = "Carnet de extranjeria",
                    DocumentNumber = "CE99887766",
                    Names = "Roberto Alejandro Torres",
                    PhoneN = "976543219",
                    CustomerId = 2
                },
                new CustomerDetail
                {
                    Id = 3,
                    CustomerType = "persona natural",
                    DocumentType = "Pasaporte",
                    DocumentNumber = "PE7654321",
                    Names = "Valentina Sofía Silva Fernández",
                    PhoneN = "965432178",
                    CustomerId = 3
                },
                new CustomerDetail
                {
                    Id = 4,
                    CustomerType = "persona natural",
                    DocumentType = "DNI",
                    DocumentNumber = "42345678",
                    Names = "Javier Alonso López Rojas",
                    PhoneN = "954321987",
                    CustomerId = 4
                },
                new CustomerDetail
                {
                    Id = 5,
                    CustomerType = "persona natural",
                    DocumentType = "DNI",
                    DocumentNumber = "47654321",
                    Names = "Camila Teresa Ramos Gutiérrez",
                    PhoneN = "944332211",
                    CustomerId = 5
                },
                new CustomerDetail
                {
                    Id = 6,
                    CustomerType = "persona natural",
                    DocumentType = "Carnet de extranjeria",
                    DocumentNumber = "CE44556677",
                    Names = "Martín Eduardo Gonzales",
                    PhoneN = "933221144",
                    CustomerId = 6
                },
                new CustomerDetail
                {
                    Id = 7,
                    CustomerType = "persona natural",
                    DocumentType = "Pasaporte",
                    DocumentNumber = "PE1239876",
                    Names = "Sofía Alejandra Martínez Díaz",
                    PhoneN = "922110033",
                    CustomerId = 7
                },
                new CustomerDetail
                {
                    Id = 8,
                    CustomerType = "persona natural",
                    DocumentType = "DNI",
                    DocumentNumber = "41239876",
                    Names = "Daniel Fernando Castro Paredes",
                    PhoneN = "911223344",
                    CustomerId = 8
                }
            );
            #endregion CustomerDetail

            #region Address
            modelBuilder.Entity<Address>().HasData(
                new Address
                {
                    Id = 1,
                    CustomerId = 1,
                    Location = "Alfonso Ugarte y Av. Ferrocaril - Hualhuas",
                    Lat = "-11.976847478019858",
                    Lng = "-75.26183127083858",
                    Reference = "2 casas del ferrocaril puerta de mandera",
                    Distance = 3365.00m
                },
                new Address
                {
                    Id = 2,
                    CustomerId = 1,
                    Location = "Av. Juan Veliz y C. Victor Campos - San Agustin de Cajas",
                    Lat = "-11.98176862829658",
                    Lng = "-75.25403044847396",
                    Reference = "Misma esquina",
                    Distance = 2742.00m
                },
                new Address
                {
                    Id = 3,
                    CustomerId = 2,
                    Location = "Ancash y Jr. Huancayo - Hualhuas",
                    Lat = "-11.97123145399595",
                    Lng = "-75.25528321685943",
                    Reference = "Frente a una bodega Tito",
                    Distance = 4496.00m
                },
                new Address
                {
                    Id = 4,
                    CustomerId = 2,
                    Location = "Razuri y Salaverry - La Ciudad Univesitaria",
                    Lat = "-12.030030562077831",
                    Lng = "-75.2385253072185",
                    Reference = "segunda casa de puerta color verde",
                    Distance = 3909.00m
                },
                new Address
                {
                    Id = 5,
                    CustomerId = 3,
                    Location = "Av. Ferrocaril y Ca. Daniel Alcides - San Agustin de Cajas",
                    Lat = "-12.005052959156611",
                    Lng = "-75.24661435846471",
                    Reference = "Cruzando el ferrocaril",
                    Distance = 823.00m
                },
                new Address
                {
                    Id = 6,
                    CustomerId = 3,
                    Location = "Av. Bolivar y Jr. 28 Julio - San Agustin de Cajas",
                    Lat = "-11.988026186326968",
                    Lng = "-75.24479720035635",
                    Reference = "Misma esquina",
                    Distance = 2264.00m
                },
                new Address
                {
                    Id = 7,
                    CustomerId = 4,
                    Location = "Ca. Camino de los Incas - San Agustin de Cajas",
                    Lat = "-11.993641984305428",
                    Lng = "-75.25945388719863",
                    Reference = "misma esquina segunda casa",
                    Distance = 5902.00m
                },
                new Address
                {
                    Id = 8,
                    CustomerId = 4,
                    Location = "Av. 3 Agosto - San Agustin de Cajas",
                    Lat = "-12.01058696435744",
                    Lng = "-75.25226233146267",
                    Reference = "casa con puerta de madera",
                    Distance = 5892.00m
                },
                new Address
                {
                    Id = 9,
                    CustomerId = 5,
                    Location = "Jr Maria Parado de Bellido - San Agustin de Cajas",
                    Lat = "-11.993480969722473",
                    Lng = "-75.24387702402039",
                    Reference = "3 casas de la esquina",
                    Distance = 1600.00m
                },
                new Address
                {
                    Id = 10,
                    CustomerId = 5,
                    Location = "Santiago y Sta. Rosa - La Ciudad Univesitaria",
                    Lat = "-12.020577907951514",
                    Lng = "-75.23715486397383",
                    Reference = "Misma esquina puerta azul",
                    Distance = 4042.00m
                },
                new Address
                {
                    Id = 11,
                    CustomerId = 6,
                    Location = "Av. Mariscal Sucre y Ca. Lima - San Agustin de Cajas",
                    Lat = "-11.993351037049159",
                    Lng = "-75.24784289428064",
                    Reference = "misma esquina puerta verde",
                    Distance = 1250.00m
                },
                new Address
                {
                    Id = 12,
                    CustomerId = 6,
                    Location = "Av. Ferrocaril y Jr. Sta. Rosa - San Agustin de Cajas",
                    Lat = "-12.003345737478458",
                    Lng = "-75.24748296384315",
                    Reference = "Misma esquina",
                    Distance = 611.00m
                },
                new Address
                {
                    Id = 13,
                    CustomerId = 7,
                    Location = "Av. Ferrocaril y Catalina Huanca - San Agustin de Cajas",
                    Lat = "-12.028730208165172",
                    Lng = "-75.23292943216346",
                    Reference = "Misma esquina",
                    Distance = 3999.00m
                },
                new Address
                {
                    Id = 14,
                    CustomerId = 7,
                    Location = "Ca. Jose Maria Paredes - San Agustin de Cajas",
                    Lat = "-11.998317224853631",
                    Lng = "-75.2452146231072",
                    Reference = "puerta azul",
                    Distance = 744.00m
                },
                new Address
                {
                    Id = 15,
                    CustomerId = 8,
                    Location = "Av. Ferrocaril - San Agustin de Cajas",
                    Lat = "-11.997772765587017",
                    Lng = "-75.25037833268784",
                    Reference = "Porton azul",
                    Distance = 994.00m
                }
            );

            #endregion Address

            #region Category
            modelBuilder.Entity<Category>().HasData(
              new Category { Id = 1, Name = "Pollo a la Brasa", Description = "Platos de pollo a la brasa con diferentes acompañamientos.", ImgUrl = "categoria_1.jpg" },
              new Category { Id = 2, Name = "Parrilla", Description = "Platos de carne y pollo cocidos a la parrilla.", ImgUrl = "categoria_2.png" },
              new Category { Id = 3, Name = "Broaster", Description = "Platos de pollo broaster crujiente.", ImgUrl = "categoria_3.jpg" },
              new Category { Id = 4, Name = "Chaufa", Description = "Deliciosos platos de arroz chaufa con diferentes acompañamientos.", ImgUrl = "categoria_4.png" },
              new Category { Id = 5, Name = "Caldos", Description = "Sopas y caldos tradicionales.", ImgUrl = "categoria_5.png" }
           );
            #endregion Category

            #region Discount
            // Datos para Discount
            modelBuilder.Entity<Discount>().HasData(
                new Discount
                {
                    Id = 1,
                    Name = "Descuento de Primavera",
                    Percentage = 10,
                    StartDate = new DateTime(2025, 2, 1),
                    EndDate = new DateTime(2025, 3, 28)
                },
                new Discount
                {
                    Id = 2,
                    Name = "Descuento de Verano",
                    Percentage = 15,
                    StartDate = new DateTime(2025, 2, 1),
                    EndDate = new DateTime(2025, 3, 28)
                },
                new Discount
                {
                    Id = 3,
                    Name = "Descuento de Otoño",
                    Percentage = 20,
                    StartDate = new DateTime(2025, 2, 1),
                    EndDate = new DateTime(2025, 3, 28)
                },
                new Discount
                {
                    Id = 4,
                    Name = "Descuento de Invierno",
                    Percentage = 25,
                    StartDate = new DateTime(2025, 2, 1),
                    EndDate = new DateTime(2025, 3, 28)
                },
                new Discount
                {
                    Id = 5,
                    Name = "Descuento Aniversario",
                    Percentage = 5,
                    StartDate = new DateTime(2025, 2, 1),
                    EndDate = new DateTime(2025, 3, 28)
                }
            );
            #endregion Discount

            #region Option
            modelBuilder.Entity<Option>().HasData(
                new Option { Id = 1, Name = "Bebidas", IsMultiple = true },
                new Option { Id = 2, Name = "Acompañamiento Extra", IsMultiple = true },
                new Option { Id = 3, Name = "Cremas y Salsas Extras", IsMultiple = true },
                new Option { Id = 4, Name = "Extras a Caldos", IsMultiple = true }
            );
            #endregion Option

            #region OptionDetail
            modelBuilder.Entity<OptionDetail>().HasData(
                // Bebidas (Option 1)
                new OptionDetail { Id = 1, Name = "Inca Kola 500ml", Price = 3.00m, OptionId = 1 },
                new OptionDetail { Id = 2, Name = "Coca Cola 500ml", Price = 3.00m, OptionId = 1 },
                new OptionDetail { Id = 3, Name = "Agua San Luis 500 ml", Price = 2.00m, OptionId = 1 },

                // Guarniciones (Option 2)
                new OptionDetail { Id = 4, Name = "Porción de Papas Fritas", Price = 5.00m, OptionId = 2 },
                new OptionDetail { Id = 5, Name = "Ensalada Fresca", Price = 4.00m, OptionId = 2 },

                // Salsas (Option 3)
                new OptionDetail { Id = 6, Name = "Porción de Kétchup 2oz", Price = 1.00m, OptionId = 3 },
                new OptionDetail { Id = 7, Name = "Porción de Mayonesa 2oz", Price = 1.00m, OptionId = 3 },
                new OptionDetail { Id = 8, Name = "Porción de Mostaza 2oz", Price = 1.00m, OptionId = 3 },
                new OptionDetail { Id = 9, Name = "Porción de Ají 2oz", Price = 1.00m, OptionId = 3 },

                // Extras caldos (Option 4)
                new OptionDetail { Id = 10, Name = "Con Presa", Price = 4.00m, OptionId = 4 },
                new OptionDetail { Id = 11, Name = "Huevo sancochado entero", Price = 2.00m, OptionId = 4 }
            );
            #endregion OptionDetail

            #region Product
            modelBuilder.Entity<Product>().HasData(
               // Categoría 1: Pollo a la Brasa
               new Product { Id = 1, CategoryId = 1, DiscountId = 1, Name = "Pollo a la Brasa 1/2", Description = "Vine con 1/2 de pollo, mas sus papas, sus cremas y ensalada.", Price = 25.00m, Stock = 30, State = true, ImgUrl = "producto_1.png" },
               new Product { Id = 2, CategoryId = 1, DiscountId = 1, Name = "Brasa a lo Pobre", Description = "¼ de pollo a la brasa con papas fritas, plátano, huevo frito y ensalada.", Price = 18.00m, Stock = 30, State = true, ImgUrl = "producto_2.png" },
               new Product { Id = 3, CategoryId = 1, Name = "Salchibrasa", Description = "Salchichas con ¼ de pollo a la brasa, papas fritas y ensalada.", Price = 18.00m, Stock = 30, State = true, ImgUrl = "producto_3.png" },
               new Product { Id = 4, CategoryId = 1, Name = "Super Combo", Description = "¼ de pollo a la brasa con arroz chaufa, gaseosas, ensalada y cremas.", Price = 25.00m, Stock = 30, State = true, ImgUrl = "producto_4.png" },
               new Product { Id = 5, CategoryId = 1, Name = "Mostrito", Description = "⅛ de pollo a la brasa, papas fritas, arroz chaufa y ensalada.", Price = 14.00m, Stock = 30, State = true, ImgUrl = "producto_5.png" },

               // Categoría 2: Parrilla
               new Product { Id = 6, CategoryId = 2, DiscountId = 2, Name = "Pollo a la Parrilla", Description = "Filete de pollo a la parrilla con papas fritas y ensalada.", Price = 26.00m, Stock = 30, State = true, ImgUrl = "producto_6.png" },
               new Product { Id = 7, CategoryId = 2, Name = "Churrasco a la Parrilla", Description = "Churrasco a la parrilla con papas fritas y ensalada.", Price = 30.00m, Stock = 30, State = true, ImgUrl = "producto_7.png" },
               new Product { Id = 8, CategoryId = 2, Name = "Mollejas a la Parrilla", Description = "250 gramos de mollejas a la parrilla con papas fritas y ensalada.", Price = 22.00m, Stock = 4, State = true, ImgUrl = "producto_8.png" },
               new Product { Id = 9, CategoryId = 2, Name = "Piqueo a la Brasa", Description = "2 alitas de pollo con corazón frito y papas crujientes.", Price = 28.00m, Stock = 30, State = true, ImgUrl = "producto_9.png" },

               // Categoría 3: Broaster
               new Product { Id = 10, CategoryId = 3, DiscountId = 3, Name = "Pollo Broaster", Description = "¼ de pollo broaster con papas fritas y ensalada.", Price = 21.00m, Stock = 30, State = true, ImgUrl = "producto_10.png" },
               new Product { Id = 11, CategoryId = 3, DiscountId = 2, Name = "Alitas Broaster", Description = "6 alitas broaster con papas fritas y ensalada.", Price = 28.00m, Stock = 30, State = true, ImgUrl = "producto_11.png" },
               new Product { Id = 12, CategoryId = 3, Name = "Chicharrón de Pollo", Description = "6 bolas de pollo crujientes con papas fritas y ensalada.", Price = 23.50m, Stock = 30, State = true, ImgUrl = "producto_12.png" },

               // Categoría 4: Chaufa
               new Product { Id = 13, CategoryId = 4, Name = "Chaufa de Pollo", Description = "Arroz chaufa de pollo con cebolla china, pimientos y huevo revuelto.", Price = 19.00m, Stock = 30, State = true, ImgUrl = "producto_13.png" },
               new Product { Id = 14, CategoryId = 4, Name = "Aeropuerto", Description = "Un mix de arroz chaufa con tallarines, pollo y verduras.", Price = 22.50m, Stock = 30, State = true, ImgUrl = "producto_14.png" },

               // Categoría 5: Caldos
               new Product { Id = 15, CategoryId = 5, Name = "Caldo de Gallina", Description = "Caldo de gallina con presa, huevo sancochado, ají y sin presa.", Price = 8.00m, Stock = 30, State = true, ImgUrl = "producto_15.png" },
               new Product { Id = 16, CategoryId = 5, Name = "Caldo de Pollo", Description = "Sopa caliente de pollo con fideos, verduras y sin presa.", Price = 7.00m, Stock = 30, State = true, ImgUrl = "producto_16.png" },

               // Productos adicionales para otras categorías
               new Product { Id = 17, CategoryId = 3, DiscountId = 4, Name = "Salchipapa Especial", Description = "Salchichas con papas fritas crujientes y huevo frito.", Price = 16.00m, Stock = 30, State = true, ImgUrl = "producto_17.png" },
               new Product { Id = 18, CategoryId = 3, Name = "Salchipapa Normal", Description = "Salchichas con papas fritas y ensalada fresca.", Price = 14.50m, Stock = 30, State = true, ImgUrl = "producto_18.png" },
               new Product { Id = 19, CategoryId = 1, Name = "Pollo a la Brasa Entero", Description = "Pollo a la brasa entero con papas fritas, ensalada y cremas.", Price = 50.00m, Stock = 30, State = true, ImgUrl = "producto_19.png" },
               new Product { Id = 20, CategoryId = 1, Name = "Mostro", Description = "Vine con ¼ de pollo, papas fritas, chaufa, sus cremas y ensalada.", Price = 17.00m, Stock = 30, State = true, ImgUrl = "producto_20.webp" },
               new Product { Id = 21, CategoryId = 1, Name = "Pollo a la brasa ¼", Description = "Vine con ¼ de pollo, mas sus papas, sus cremas y ensalada.", Price = 13.00m, Stock = 30, State = true, ImgUrl = "producto_21.jpg" }
           );
            #endregion Product

            #region OptionProduct 
            modelBuilder.Entity<OptionProduct>().HasData(
                // Pollo a la Brasa (Categoría 1)
                new OptionProduct { OptionId = 1, ProductId = 1 },  // Pollo 1/2 - Bebidas (obligatorio)
                new OptionProduct { OptionId = 3, ProductId = 1 },  // Pollo 1/2 - Cremas/Salsas (muy popular)

                new OptionProduct { OptionId = 1, ProductId = 2 },  // Brasa a lo Pobre - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 2 },  // Brasa a lo Pobre - Salsas

                new OptionProduct { OptionId = 1, ProductId = 3 },  // Salchibrasa - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 3 },  // Salchibrasa - Salsas

                new OptionProduct { OptionId = 1, ProductId = 4 },  // Super Combo - Bebidas (ya incluye en descripción)
                new OptionProduct { OptionId = 3, ProductId = 4 },  // Super Combo - Cremas extras

                new OptionProduct { OptionId = 1, ProductId = 5 },  // Mostrito - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 5 },  // Mostrito - Salsas

                new OptionProduct { OptionId = 1, ProductId = 19 }, // Pollo Entero - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 19 }, // Pollo Entero - Cremas/Salsas
                new OptionProduct { OptionId = 2, ProductId = 19 }, // Pollo Entero - Papas/Ensalada extra

                new OptionProduct { OptionId = 1, ProductId = 20 }, // Mostro - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 20 }, // Mostro - Cremas/Salsas

                new OptionProduct { OptionId = 1, ProductId = 21 }, // Pollo 1/4 - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 21 }, // Pollo 1/4 - Cremas/Salsas

                // Parrilla (Categoría 2)
                new OptionProduct { OptionId = 1, ProductId = 6 },  // Pollo Parrilla - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 6 },  // Pollo Parrilla - Salsas
                new OptionProduct { OptionId = 2, ProductId = 6 },  // Pollo Parrilla - Acompañamiento extra

                new OptionProduct { OptionId = 1, ProductId = 7 },  // Churrasco - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 7 },  // Churrasco - Salsas

                new OptionProduct { OptionId = 1, ProductId = 8 },  // Mollejas - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 8 },  // Mollejas - Salsas

                new OptionProduct { OptionId = 1, ProductId = 9 },  // Piqueo - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 9 },  // Piqueo - Salsas

                // Broaster (Categoría 3)
                new OptionProduct { OptionId = 1, ProductId = 10 }, // Pollo Broaster - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 10 }, // Pollo Broaster - Salsas

                new OptionProduct { OptionId = 1, ProductId = 11 }, // Alitas Broaster - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 11 }, // Alitas Broaster - Salsas

                new OptionProduct { OptionId = 1, ProductId = 12 }, // Chicharrón - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 12 }, // Chicharrón - Salsas

                new OptionProduct { OptionId = 1, ProductId = 17 }, // Salchipapa Especial - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 17 }, // Salchipapa Especial - Salsas

                new OptionProduct { OptionId = 1, ProductId = 18 }, // Salchipapa Normal - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 18 }, // Salchipapa Normal - Salsas

                // Chaufa (Categoría 4)
                new OptionProduct { OptionId = 1, ProductId = 13 }, // Chaufa Pollo - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 13 }, // Chaufa Pollo - Salsas (ají)

                new OptionProduct { OptionId = 1, ProductId = 14 }, // Aeropuerto - Bebidas
                new OptionProduct { OptionId = 3, ProductId = 14 }, // Aeropuerto - Salsas

                // Caldos (Categoría 5)
                new OptionProduct { OptionId = 4, ProductId = 15 }, // Caldo Gallina - Extras (presa/huevo)

                new OptionProduct { OptionId = 4, ProductId = 16 } // Caldo Pollo - Extras
            );
            #endregion OptionProduct

            #region Card
            modelBuilder.Entity<Card>().HasData(
                new Card
                {
                    Id = 1,
                    Name = "Menú Familiar",
                    StartTime = new TimeSpan(12, 0, 0), // 12:00 PM
                    EndTime = new TimeSpan(23, 55, 0), // 10:00 PM
                    State = true,
                    DayAvailable = new List<DayOfWeek> { (DayOfWeek)1, (DayOfWeek)2, (DayOfWeek)3, (DayOfWeek)4, (DayOfWeek)5 } // Lunes a Viernes
                },
                new Card
                {
                    Id = 2,
                    Name = "Menú Principal",
                    StartTime = new TimeSpan(11, 0, 0), // 11:00 AM
                    EndTime = new TimeSpan(23, 55, 0), // 9:00 PM
                    State = true,
                    DayAvailable = new List<DayOfWeek> { (DayOfWeek)6, (DayOfWeek)7 } // Sábado y Domingo
                }
            );
            #endregion Card

            #region CardProduct
            // Datos para MenuCardProduct
            modelBuilder.Entity<CardProduct>().HasData(
                new CardProduct { CardId = 1, ProductId = 1 },
                new CardProduct { CardId = 1, ProductId = 2 },
                new CardProduct { CardId = 1, ProductId = 3 },
                new CardProduct { CardId = 1, ProductId = 4 },
                new CardProduct { CardId = 1, ProductId = 5 },
                new CardProduct { CardId = 1, ProductId = 6 },
                new CardProduct { CardId = 1, ProductId = 7 },
                new CardProduct { CardId = 1, ProductId = 8 },
                new CardProduct { CardId = 1, ProductId = 9 },
                new CardProduct { CardId = 1, ProductId = 10 },
                new CardProduct { CardId = 1, ProductId = 19 },
                new CardProduct { CardId = 1, ProductId = 20 },
                new CardProduct { CardId = 1, ProductId = 21 },

                // Productos para Carta 2 (11 a 20)
                new CardProduct { CardId = 2, ProductId = 11 },
                new CardProduct { CardId = 2, ProductId = 12 },
                new CardProduct { CardId = 2, ProductId = 13 },
                new CardProduct { CardId = 2, ProductId = 14 },
                new CardProduct { CardId = 2, ProductId = 15 },
                new CardProduct { CardId = 2, ProductId = 16 },
                new CardProduct { CardId = 2, ProductId = 17 },
                new CardProduct { CardId = 2, ProductId = 18 },
                new CardProduct { CardId = 2, ProductId = 19 },
                new CardProduct { CardId = 2, ProductId = 20 },
                new CardProduct { CardId = 2, ProductId = 21 }
            );
            #endregion CardProduct

            #region Favorite
            modelBuilder.Entity<Favorite>().HasData(
                new Favorite { CustomerId = 6, ProductId = 2 },
                new Favorite { CustomerId = 6, ProductId = 4 },
                new Favorite { CustomerId = 6, ProductId = 14 }
            );
            #endregion Favorite

            #region Order
            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    Id = 1,
                    Date = new DateTime(2025, 9, 1, 13, 30, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 4.00m,
                    TotalAmount = 20.00m,
                    CustomerId = 1,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Alfonso Ugarte y Av. Ferrocaril - Hualhuas",
                    Reference = "2 casas del ferrocaril puerta de mandera",
                    Lat = "-11.976847478019858",
                    Lng = "-75.26183127083858",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 2,
                    Date = new DateTime(2025, 9, 1, 18, 30, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 3.00m,
                    TotalAmount = 29.00m,
                    CustomerId = 1,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Juan Veliz y C. Victor Campos - San Agustin de Cajas",
                    Reference = "Misma esquina",
                    Lat = "-11.98176862829658",
                    Lng = "-75.25403044847396",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 3,
                    Date = new DateTime(2025, 9, 2, 12, 01, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 4.00m,
                    TotalAmount = 36.00m,
                    CustomerId = 2,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Ancash y Jr. Huancayo - Hualhuas",
                    Reference = "Frente a una bodega Tito",
                    Lat = "-11.97123145399595",
                    Lng = "-75.25528321685943",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 4,
                    Date = new DateTime(2025, 9, 2, 14, 00, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 0.00m,
                    TotalAmount = 53.20m,
                    CustomerId = 2,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Razuri y Salaverry - La Ciudad Univesitaria",
                    Reference = "segunda casa de puerta color verde",
                    Lat = "-12.030030562077831",
                    Lng = "-75.2385253072185",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 5,
                    Date = new DateTime(2025, 9, 2, 15, 10, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 1.00m,
                    TotalAmount = 22.00m,
                    CustomerId = 3,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Ferrocaril y Ca. Daniel Alcides - San Agustin de Cajas",
                    Reference = "Cruzando el ferrocaril",
                    Lat = "-12.005052959156611",
                    Lng = "-75.24661435846471",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 6,
                    Date = new DateTime(2025, 9, 3, 13, 25, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 3.00m,
                    TotalAmount = 25.50m,
                    CustomerId = 3,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Bolivar y Jr. 28 Julio - San Agustin de Cajas",
                    Reference = "Misma esquina",
                    Lat = "-11.988026186326968",
                    Lng = "-75.24479720035635",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 7,
                    Date = new DateTime(2025, 9, 3, 14, 10, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 4.00m,
                    TotalAmount = 26.80m,
                    CustomerId = 4,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Ca. Camino de los Incas - San Agustin de Cajas",
                    Reference = "misma esquina segunda casa",
                    Lat = "-11.993641984305428",
                    Lng = "-75.25945388719863",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 8,
                    Date = new DateTime(2025, 9, 3, 17, 10, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 4.00m,
                    TotalAmount = 23.80m,
                    CustomerId = 4,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. 3 Agosto - San Agustin de Cajas",
                    Reference = "casa con puerta de madera",
                    Lat = "-12.01058696435744",
                    Lng = "-75.25226233146267",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 9,
                    Date = new DateTime(2025, 9, 4, 11, 45, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 2.00m,
                    TotalAmount = 23.00m,
                    CustomerId = 5,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Jr Maria Parado de Bellido - San Agustin de Cajas",
                    Reference = "3 casas de la esquina",
                    Lat = "-11.993480969722473",
                    Lng = "-75.24387702402039",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 10,
                    Date = new DateTime(2025, 9, 4, 13, 05, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 0.00m,
                    TotalAmount = 44.20m,
                    CustomerId = 5,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Santiago y Sta. Rosa - La Ciudad Univesitaria",
                    Reference = "Misma esquina puerta azul",
                    Lat = "-12.020577907951514",
                    Lng = "-75.23715486397383",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 11,
                    Date = new DateTime(2025, 9, 4, 15, 01, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 0.00m,
                    TotalAmount = 58.00m,
                    CustomerId = 6,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Mariscal Sucre y Ca. Lima - San Agustin de Cajas",
                    Reference = "misma esquina puerta verde",
                    Lat = "-11.993351037049159",
                    Lng = "-75.24784289428064",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 12,
                    Date = new DateTime(2025, 9, 5, 12, 15, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 1.00m,
                    TotalAmount = 20.80m,
                    CustomerId = 6,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Ferrocaril y Jr. Sta. Rosa - San Agustin de Cajas",
                    Reference = "Misma esquina",
                    Lat = "-12.003345737478458",
                    Lng = "-75.24748296384315",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 13,
                    Date = new DateTime(2025, 9, 5, 15, 10, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 0.00m,
                    TotalAmount = 60.00m,
                    CustomerId = 7,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Ferrocaril y Catalina Huanca - San Agustin de Cajas",
                    Reference = "Misma esquina",
                    Lat = "-12.028730208165172",
                    Lng = "-75.23292943216346",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 14,
                    Date = new DateTime(2025, 9, 5, 17, 28, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 1.00m,
                    TotalAmount = 23.20m,
                    CustomerId = 7,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Ca. Jose Maria Paredes - San Agustin de Cajas",
                    Reference = "puerta azul",
                    Lat = "-11.998317224853631",
                    Lng = "-75.2452146231072",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 15,
                    Date = new DateTime(2025, 9, 6, 12, 10, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Boleta",
                    PriceShipping = 0.00m,
                    TotalAmount = 44.00m,
                    CustomerId = 8,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Ferrocaril - San Agustin de Cajas",
                    Reference = "Porton azul",
                    Lat = "-11.997772765587017",
                    Lng = "-75.25037833268784",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 16,
                    Date = new DateTime(2025, 9, 6, 14, 10, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Factura",
                    PriceShipping = 0.00m,
                    TotalAmount = 57.50m,
                    CustomerId = 4,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Ca. 20 Marzo - San Agustin de Cajas",
                    Reference = "A lado de una bodega Pepito",
                    Lat = "-11.990263380929107",
                    Lng = "-75.24534362226588",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 17,
                    Date = new DateTime(2025, 9, 6, 15, 10, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Factura",
                    PriceShipping = 0.00m,
                    TotalAmount = 64.00m,
                    CustomerId = 6,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Ferrocaril - San Agustin de Cajas",
                    Reference = "Porton azul",
                    Lat = "-11.997772765587017",
                    Lng = "-75.25037833268784",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 18,
                    Date = new DateTime(2025, 9, 7, 11, 45, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Factura",
                    PriceShipping = 2.00m,
                    TotalAmount = 22.80m,
                    CustomerId = 1,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Ferrocaril - San Agustin de Cajas",
                    Reference = "Porton azul",
                    Lat = "-11.997772765587017",
                    Lng = "-75.25037833268784",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 19,
                    Date = new DateTime(2025, 9, 7, 13, 53, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Factura",
                    PriceShipping = 2.00m,
                    TotalAmount = 21.80m,
                    CustomerId = 5,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Ferrocaril - San Agustin de Cajas",
                    Reference = "Porton azul",
                    Lat = "-11.997772765587017",
                    Lng = "-75.25037833268784",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 20,
                    Date = new DateTime(2025, 9, 7, 13, 53, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Factura",
                    PriceShipping = 2.00m,
                    TotalAmount = 34.40m,
                    CustomerId = 3,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Ferrocaril - San Agustin de Cajas",
                    Reference = "Porton azul",
                    Lat = "-11.997772765587017",
                    Lng = "-75.25037833268784",
                    ImgUrl = ""
                },
                new Order
                {
                    Id = 21,
                    Date = new DateTime(2025, 9, 8, 12, 12, 00),
                    PaymentType = "efectivo",
                    ShippingType = "delivery",
                    ReceiptType = "Factura",
                    PriceShipping = 2.00m,
                    TotalAmount = 18.00m,
                    CustomerId = 8,
                    State = "Finalizado",
                    MessageStatus = "Pedido completado",
                    Location = "Av. Ferrocaril - San Agustin de Cajas",
                    Reference = "Porton azul",
                    Lat = "-11.997772765587017",
                    Lng = "-75.25037833268784",
                    ImgUrl = ""
                }
            );
            #endregion Order

            #region OrderDetail
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail
                {
                    Id = 1,
                    OrderId = 1,
                    ProductId = 21,
                    ProductName = "Pollo a la brasa ¼",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 13.00m,
                    SubTotal = 16.00m,
                    Options = "{\"Cremas y Salsas Extras\":[{\"name\":\"Porción de Mayonesa 2oz\",\"price\":1,\"quantity\":1}],\"Bebidas\":[{\"name\":\"Agua San Luis 500 ml\",\"price\":2,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 2,
                    OrderId = 2,
                    ProductId = 21,
                    ProductName = "Pollo a la brasa ¼",
                    Comment = "",
                    ProductQuantity = 2,
                    ProductPrice = 13.00m,
                    SubTotal = 26.00m,
                    Options = "{}"
                },
                new OrderDetail
                {
                    Id = 3,
                    OrderId = 3,
                    ProductId = 21,
                    ProductName = "Pollo a la brasa ¼",
                    Comment = "Papas bien doradas",
                    ProductQuantity = 2,
                    ProductPrice = 13.00m,
                    SubTotal = 32.00m,
                    Options = "{\"Bebidas\":[{\"name\":\"Coca Cola 500ml\",\"price\":3,\"quantity\":2}]}"
                },
                new OrderDetail
                {
                    Id = 4,
                    OrderId = 4,
                    ProductId = 6,
                    ProductName = "Pollo a la Parrilla",
                    Comment = "",
                    ProductQuantity = 2,
                    ProductPrice = 22.10m,
                    SubTotal = 53.20m,
                    Options = "{\"Bebidas\":[{\"name\":\"Coca Cola 500ml\",\"price\":3,\"quantity\":1}],\"Acompañamiento Extra\":[{\"name\":\"Porción de Papas Fritas\",\"price\":5,\"quantity\":1}],\"Cremas y Salsas Extras\":[{\"name\":\"Porción de Kétchup 2oz\",\"price\":1,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 5,
                    OrderId = 5,
                    ProductId = 3,
                    ProductName = "Salchibrasa",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 18.00m,
                    SubTotal = 21.00m,
                    Options = "{\"Bebidas\":[{\"name\":\"Inca Kola 500ml\",\"price\":3,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 6,
                    OrderId = 6,
                    ProductId = 1,
                    ProductName = "Pollo a la Brasa 1/2",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 22.50m,
                    SubTotal = 22.50m,
                    Options = "{}"
                },
                new OrderDetail
                {
                    Id = 7,
                    OrderId = 7,
                    ProductId = 10,
                    ProductName = "Pollo Broaster",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 16.80m,
                    SubTotal = 22.80m,
                    Options = "{\"Bebidas\":[{\"name\":\"Coca Cola 500ml\",\"price\":3,\"quantity\":2}]}"
                },
                new OrderDetail
                {
                    Id = 8,
                    OrderId = 8,
                    ProductId = 10,
                    ProductName = "Pollo Broaster",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 16.80m,
                    SubTotal = 19.80m,
                    Options = "{\"Bebidas\":[{\"name\":\"Coca Cola 500ml\",\"price\":3,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 9,
                    OrderId = 9,
                    ProductId = 3,
                    ProductName = "Salchibrasa",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 18.00m,
                    SubTotal = 21.00m,
                    Options = "{\"Bebidas\":[{\"name\":\"Coca Cola 500ml\",\"price\":3,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 10,
                    OrderId = 10,
                    ProductId = 6,
                    ProductName = "Pollo a la Parrilla",
                    Comment = "",
                    ProductQuantity = 2,
                    ProductPrice = 22.10m,
                    SubTotal = 44.20m,
                    Options = "{}"
                },
                new OrderDetail
                {
                    Id = 11,
                    OrderId = 11,
                    ProductId = 9,
                    ProductName = "Piqueo a la Brasa",
                    Comment = "",
                    ProductQuantity = 2,
                    ProductPrice = 28.00m,
                    SubTotal = 58.00m,
                    Options = "{\"Cremas y Salsas Extras\":[{\"name\":\"Porción de Mayonesa 2oz\",\"price\":1,\"quantity\":2}]}"
                },
                new OrderDetail
                {
                    Id = 12,
                    OrderId = 12,
                    ProductId = 10,
                    ProductName = "Pollo Broaster",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 16.80m,
                    SubTotal = 19.80m,
                    Options = "{\"Cremas y Salsas Extras\":[{\"name\":\"Porción de Mayonesa 2oz\",\"price\":1,\"quantity\":1}],\"Bebidas\":[{\"name\":\"Agua San Luis 500 ml\",\"price\":2,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 13,
                    OrderId = 13,
                    ProductId = 19,
                    ProductName = "Pollo a la Brasa Entero",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 50.00m,
                    SubTotal = 60.00m,
                    Options = "{\"Cremas y Salsas Extras\":[{\"name\":\"Porción de Mayonesa 2oz\",\"price\":1,\"quantity\":2}],\"Acompañamiento Extra\":[{\"name\":\"Ensalada Fresca\",\"price\":4,\"quantity\":2}]}"
                },
                new OrderDetail
                {
                    Id = 14,
                    OrderId = 14,
                    ProductId = 2,
                    ProductName = "Brasa a lo Pobre",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 16.20m,
                    SubTotal = 22.20m,
                    Options = "{\"Cremas y Salsas Extras\":[{\"name\":\"Porción de Kétchup 2oz\",\"price\":1,\"quantity\":2}],\"Bebidas\":[{\"name\":\"Agua San Luis 500 ml\",\"price\":2,\"quantity\":2}]}"
                },
                new OrderDetail
                {
                    Id = 15,
                    OrderId = 15,
                    ProductId = 3,
                    ProductName = "Salchibrasa",
                    Comment = "",
                    ProductQuantity = 2,
                    ProductPrice = 18.00m,
                    SubTotal = 44.00m,
                    Options = "{\"Bebidas\":[{\"name\":\"Coca Cola 500ml\",\"price\":3,\"quantity\":2}],\"Cremas y Salsas Extras\":[{\"name\":\"Porción de Ají 2oz\",\"price\":1,\"quantity\":2}]}"
                },
                new OrderDetail
                {
                    Id = 16,
                    OrderId = 16,
                    ProductId = 5,
                    ProductName = "Mostrito",
                    Comment = "",
                    ProductQuantity = 2,
                    ProductPrice = 14.00m,
                    SubTotal = 32.00m,
                    Options = "{\"Bebidas\":[{\"name\":\"Coca Cola 500ml\",\"price\":3,\"quantity\":1}],\"Cremas y Salsas Extras\":[{\"name\":\"Porción de Ají 2oz\",\"price\":1,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 17,
                    OrderId = 16,
                    ProductId = 1,
                    ProductName = "Pollo a la Brasa 1/2",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 22.50m,
                    SubTotal = 25.50m,
                    Options = "{\"Bebidas\":[{\"name\":\"Coca Cola 500ml\",\"price\":3,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 18,
                    OrderId = 17,
                    ProductId = 3,
                    ProductName = "Salchibrasa",
                    Comment = "",
                    ProductQuantity = 2,
                    ProductPrice = 18.00m,
                    SubTotal = 39.00m,
                    Options = "{\"Bebidas\":[{\"name\":\"Coca Cola 500ml\",\"price\":3,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 19,
                    OrderId = 17,
                    ProductId = 8,
                    ProductName = "Mollejas a la Parrilla",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 22.00m,
                    SubTotal = 25.00m,
                    Options = "{\"Cremas y Salsas Extras\":[{\"name\":\"Porción de Mayonesa 2oz\",\"price\":1,\"quantity\":1},{\"name\":\"Porción de Kétchup 2oz\",\"price\":1,\"quantity\":1},{\"name\":\"Porción de Mostaza 2oz\",\"price\":1,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 20,
                    OrderId = 18,
                    ProductId = 10,
                    ProductName = "Pollo Broaster",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 16.80m,
                    SubTotal = 20.80m,
                    Options = "{\"Cremas y Salsas Extras\":[{\"name\":\"Porción de Mayonesa 2oz\",\"price\":1,\"quantity\":1}],\"Bebidas\":[{\"name\":\"Coca Cola 500ml\",\"price\":3,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 21,
                    OrderId = 19,
                    ProductId = 10,
                    ProductName = "Pollo Broaster",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 16.80m,
                    SubTotal = 19.80m,
                    Options = "{\"Cremas y Salsas Extras\":[{\"name\":\"Porción de Mostaza 2oz\",\"price\":1,\"quantity\":1}],\"Bebidas\":[{\"name\":\"Agua San Luis 500 ml\",\"price\":2,\"quantity\":1}]}"
                },
                new OrderDetail
                {
                    Id = 22,
                    OrderId = 20,
                    ProductId = 2,
                    ProductName = "Brasa a lo Pobre",
                    Comment = "",
                    ProductQuantity = 2,
                    ProductPrice = 16.20m,
                    SubTotal = 32.40m,
                    Options = "{}"
                },
                new OrderDetail
                {
                    Id = 23,
                    OrderId = 21,
                    ProductId = 21,
                    ProductName = "Pollo a la brasa ¼",
                    Comment = "",
                    ProductQuantity = 1,
                    ProductPrice = 13.00m,
                    SubTotal = 16.00m,
                    Options = "{\"Bebidas\":[{\"name\":\"Coca Cola 500ml\",\"price\":3,\"quantity\":1}]}"
                }
            );
            #endregion OrderDetail

            #region Payment
            modelBuilder.Entity<Payment>().HasData(
                new Payment
                {
                    Id = 1,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 20.00m,
                    OrderId = 1,
                    Date = new DateTime(2025, 9, 1, 13, 30, 00)
                },
                new Payment
                {
                    Id = 2,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 29.00m,
                    OrderId = 2,
                    Date = new DateTime(2025, 9, 1, 18, 30, 00),
                },
                new Payment
                {
                    Id = 3,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 36.00m,
                    OrderId = 3,
                    Date = new DateTime(2025, 9, 2, 12, 01, 00),
                },
                new Payment
                {
                    Id = 4,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 53.20m,
                    OrderId = 4,
                    Date = new DateTime(2025, 9, 2, 14, 00, 00),
                },
                new Payment
                {
                    Id = 5,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 22.00m,
                    OrderId = 5,
                    Date = new DateTime(2025, 9, 2, 15, 10, 00),
                },
                new Payment
                {
                    Id = 6,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 25.50m,
                    OrderId = 6,
                    Date = new DateTime(2025, 9, 3, 13, 25, 00),
                },
                new Payment
                {
                    Id = 7,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 26.80m,
                    OrderId = 7,
                    Date = new DateTime(2025, 9, 3, 14, 10, 00),
                },
                new Payment
                {
                    Id = 8,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 23.80m,
                    OrderId = 8,
                    Date = new DateTime(2025, 9, 3, 17, 10, 00),
                },
                new Payment
                {
                    Id = 9,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 23.00m,
                    OrderId = 9,
                    Date = new DateTime(2025, 9, 4, 11, 45, 00),
                },
                new Payment
                {
                    Id = 10,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 44.20m,
                    OrderId = 10,
                    Date = new DateTime(2025, 9, 4, 13, 05, 00),
                },
                new Payment
                {
                    Id = 11,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 58.00m,
                    OrderId = 11,
                    Date = new DateTime(2025, 9, 4, 15, 01, 00),
                },
                new Payment
                {
                    Id = 12,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 20.80m,
                    OrderId = 12,
                    Date = new DateTime(2025, 9, 5, 12, 15, 00),
                },
                new Payment
                {
                    Id = 13,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 60.00m,
                    OrderId = 13,
                    Date = new DateTime(2025, 9, 5, 15, 10, 00),
                },
                new Payment
                {
                    Id = 14,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 23.20m,
                    OrderId = 14,
                    Date = new DateTime(2025, 9, 5, 17, 28, 00),
                },
                new Payment
                {
                    Id = 15,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 44.00m,
                    OrderId = 15,
                    Date = new DateTime(2025, 9, 6, 12, 10, 00),
                },
                new Payment
                {
                    Id = 16,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 57.50m,
                    OrderId = 16,
                    Date = new DateTime(2025, 9, 6, 14, 10, 00),
                },
                new Payment
                {
                    Id = 17,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 64.00m,
                    OrderId = 17,
                    Date = new DateTime(2025, 9, 6, 15, 10, 00),
                },
                new Payment
                {
                    Id = 18,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 22.80m,
                    OrderId = 18,
                    Date = new DateTime(2025, 9, 7, 11, 45, 00),
                },
                new Payment
                {
                    Id = 19,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 21.80m,
                    OrderId = 19,
                    Date = new DateTime(2025, 9, 7, 13, 53, 00),
                },
                new Payment
                {
                    Id = 20,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 34.40m,
                    OrderId = 20,
                    Date = new DateTime(2025, 9, 7, 13, 53, 00),
                },
                new Payment
                {
                    Id = 21,
                    Type = "Efectivo",
                    Voucher = "",
                    TotalAmount = 18.00m,
                    OrderId = 21,
                    Date = new DateTime(2025, 9, 8, 12, 12, 00),
                }
            );
            #endregion Payment

            #region Receipt
            modelBuilder.Entity<Receipt>().HasData(
                new Receipt
                {
                    Id = 1,
                    CustomerId = 1,
                    OrderId = 1,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 16.95m,
                    Igv = 3.05m,
                    Total = 20.00m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-1",
                    IssueDate = new DateTime(2025, 9, 1, 13, 30, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/8adc786e-718c-43f1-b2c0-19e29fd5b0a6.pdf"
                },
                new Receipt
                {
                    Id = 2,
                    CustomerId = 1,
                    OrderId = 2,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 24.57m,
                    Igv = 4.43m,
                    Total = 29.00m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-2",
                    IssueDate = new DateTime(2025, 9, 1, 18, 30, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/9659d17e-9a27-4bd1-ac43-7fb9a800a6b8.pdf"
                },
                new Receipt
                {
                    Id = 3,
                    CustomerId = 2,
                    OrderId = 3,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 30.50m,
                    Igv = 5.50m,
                    Total = 36.00m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-3",
                    IssueDate = new DateTime(2025, 9, 2, 12, 01, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/9d205e51-26ba-4f87-b79d-a5a39f742034.pdf"
                },
                new Receipt
                {
                    Id = 4,
                    CustomerId = 2,
                    OrderId = 4,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 45.09m,
                    Igv = 8.11m,
                    Total = 53.20m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-4",
                    IssueDate = new DateTime(2025, 9, 2, 14, 00, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/8ebe1e78-480f-48ae-bb1f-7c87ed76dae9.pdf"
                },
                new Receipt
                {
                    Id = 5,
                    CustomerId = 3,
                    OrderId = 5,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 18.64m,
                    Igv = 3.36m,
                    Total = 22.00m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-5",
                    IssueDate = new DateTime(2025, 9, 2, 15, 10, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/4895dca3-c6c2-4a0f-818e-868c0ffbf183.pdf"
                },
                new Receipt
                {
                    Id = 6,
                    CustomerId = 3,
                    OrderId = 6,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 21.61m,
                    Igv = 3.89m,
                    Total = 25.50m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-6",
                    IssueDate = new DateTime(2025, 9, 3, 13, 25, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/b6e09554-eaa8-42a6-a797-be0abfe289ff.pdf"
                },
                new Receipt
                {
                    Id = 7,
                    CustomerId = 4,
                    OrderId = 7,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 22.71m,
                    Igv = 4.09m,
                    Total = 26.80m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-7",
                    IssueDate = new DateTime(2025, 9, 3, 14, 10, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/f7ff7bb7-7112-4124-ba77-de7a3e831eec.pdf"
                },
                new Receipt
                {
                    Id = 8,
                    CustomerId = 4,
                    OrderId = 8,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 20.17m,
                    Igv = 3.63m,
                    Total = 23.80m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-8",
                    IssueDate = new DateTime(2025, 9, 3, 17, 10, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/104f1def-4d4f-40eb-8d62-1220a8ba6a6f.pdf"
                },
                new Receipt
                {
                    Id = 9,
                    CustomerId = 5,
                    OrderId = 9,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 19.48m,
                    Igv = 3.52m,
                    Total = 23.00m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-9",
                    IssueDate = new DateTime(2025, 9, 4, 11, 45, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/3eb6c8de-2527-43a0-bcb2-e32579314020.pdf"
                },
                new Receipt
                {
                    Id = 10,
                    CustomerId = 5,
                    OrderId = 10,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 37.46m,
                    Igv = 6.74m,
                    Total = 44.20m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-10",
                    IssueDate = new DateTime(2025, 9, 4, 13, 05, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/80a06baf-f17c-43a9-a51b-8063a281e28c.pdf"
                },
                new Receipt
                {
                    Id = 11,
                    CustomerId = 6,
                    OrderId = 11,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 49.15m,
                    Igv = 8.85m,
                    Total = 58.00m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-11",
                    IssueDate = new DateTime(2025, 9, 4, 15, 01, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/8fe1b8db-9979-49fd-aede-4917e9260e6c.pdf"
                },
                new Receipt
                {
                    Id = 12,
                    CustomerId = 6,
                    OrderId = 12,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 17.63m,
                    Igv = 3.17m,
                    Total = 20.80m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-12",
                    IssueDate = new DateTime(2025, 9, 5, 12, 15, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/c8536596-a707-43ac-93f5-f58a76359dfd.pdf"
                },
                new Receipt
                {
                    Id = 13,
                    CustomerId = 7,
                    OrderId = 13,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 50.84m,
                    Igv = 9.16m,
                    Total = 60.00m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-13",
                    IssueDate = new DateTime(2025, 9, 5, 15, 10, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/4f734b87-12fb-4d53-b825-1d1f85faf41c.pdf"
                },
                new Receipt
                {
                    Id = 14,
                    CustomerId = 7,
                    OrderId = 14,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 19.66m,
                    Igv = 3.54m,
                    Total = 23.20m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-14",
                    IssueDate = new DateTime(2025, 9, 5, 17, 28, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/c361a709-96bc-4e4b-a079-4c8634a57761.pdf"
                },
                new Receipt
                {
                    Id = 15,
                    CustomerId = 8,
                    OrderId = 15,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = 37.28m,
                    Igv = 6.72m,
                    Total = 44.00m,
                    State = "Emitido",
                    ReceiptNumber = "BBB1-15",
                    IssueDate = new DateTime(2025, 9, 6, 12, 10, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/b9431ef8-4891-4254-aace-c4687259cfe5.pdf"
                },
                new Receipt
                {
                    Id = 16,
                    CustomerId = 4,
                    OrderId = 16,
                    CompanyId = 1,
                    ReceiptType = "Factura",
                    Amount = 48.73m,
                    Igv = 8.77m,
                    Total = 57.50m,
                    State = "Emitido",
                    ReceiptNumber = "FFF1-1",
                    IssueDate = new DateTime(2025, 9, 6, 14, 10, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/7e421458-e071-4b6d-9324-120021e82597.pdf"
                },
                new Receipt
                {
                    Id = 17,
                    CustomerId = 6,
                    OrderId = 17,
                    CompanyId = 1,
                    ReceiptType = "Factura",
                    Amount = 54.24m,
                    Igv = 9.76m,
                    Total = 64.00m,
                    State = "Emitido",
                    ReceiptNumber = "FFF1-2",
                    IssueDate = new DateTime(2025, 9, 6, 15, 10, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/c225a5d7-945d-4d18-8e3b-21d3c12f5af0.pdf"
                },
                new Receipt
                {
                    Id = 18,
                    CustomerId = 1,
                    OrderId = 18,
                    CompanyId = 1,
                    ReceiptType = "Factura",
                    Amount = 19.32m,
                    Igv = 3.48m,
                    Total = 22.80m,
                    State = "Emitido",
                    ReceiptNumber = "FFF1-3",
                    IssueDate = new DateTime(2025, 9, 7, 11, 45, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/016d15cc-ddd0-4d54-8792-c882e7e7bffc.pdf"
                },
                new Receipt
                {
                    Id = 19,
                    CustomerId = 5,
                    OrderId = 19,
                    CompanyId = 1,
                    ReceiptType = "Factura",
                    Amount = 18.47m,
                    Igv = 3.33m,
                    Total = 21.80m,
                    State = "Emitido",
                    ReceiptNumber = "FFF1-4",
                    IssueDate = new DateTime(2025, 9, 7, 13, 53, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/0edf8b99-07a8-4658-be97-efbf0c237c81.pdf"
                },
                new Receipt
                {
                    Id = 20,
                    CustomerId = 3,
                    OrderId = 20,
                    CompanyId = 1,
                    ReceiptType = "Factura",
                    Amount = 29.15m,
                    Igv = 5.25m,
                    Total = 34.40m,
                    State = "Emitido",
                    ReceiptNumber = "FFF1-5",
                    IssueDate = new DateTime(2025, 9, 7, 22, 54, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/69d346c1-fbd0-42d5-a886-026e9c306f52.pdf"
                },
                new Receipt
                {
                    Id = 21,
                    CustomerId = 8,
                    OrderId = 21,
                    CompanyId = 1,
                    ReceiptType = "Factura",
                    Amount = 15.25m,
                    Igv = 2.75m,
                    Total = 18.00m,
                    State = "Emitido",
                    ReceiptNumber = "FFF1-6",
                    IssueDate = new DateTime(2025, 9, 8, 12, 12, 00),
                    PdfUrl = "https://www.nubefact.com/cpe/46c37cf4-0840-4d65-9768-7d2a66cd0f7b.pdf"
                }
            );
            #endregion Receipt
        }
    }
}