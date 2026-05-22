using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DeunaImpulsa360.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CategoriasNegocio",
                columns: table => new
                {
                    IdCategoriaNegocio = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Activa = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriasNegocio", x => x.IdCategoriaNegocio);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Rol = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Correo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.IdUsuario);
                });

            migrationBuilder.CreateTable(
                name: "Negocios",
                columns: table => new
                {
                    IdNegocio = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdUsuarioPropietario = table.Column<int>(type: "integer", nullable: true),
                    IdCategoriaNegocio = table.Column<int>(type: "integer", nullable: true),
                    NombreNegocio = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Propietario = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Direccion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    TipoOperacion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ManejaInventario = table.Column<bool>(type: "boolean", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Negocios", x => x.IdNegocio);
                    table.ForeignKey(
                        name: "FK_Negocios_CategoriasNegocio_IdCategoriaNegocio",
                        column: x => x.IdCategoriaNegocio,
                        principalTable: "CategoriasNegocio",
                        principalColumn: "IdCategoriaNegocio",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Negocios_Usuarios_IdUsuarioPropietario",
                        column: x => x.IdUsuarioPropietario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemsNegocio",
                columns: table => new
                {
                    IdItemNegocio = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdNegocio = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    TipoItem = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Precio = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    ManejaStock = table.Column<bool>(type: "boolean", nullable: false),
                    Stock = table.Column<int>(type: "integer", nullable: true),
                    StockMinimo = table.Column<int>(type: "integer", nullable: true),
                    Estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsNegocio", x => x.IdItemNegocio);
                    table.ForeignKey(
                        name: "FK_ItemsNegocio_Negocios_IdNegocio",
                        column: x => x.IdNegocio,
                        principalTable: "Negocios",
                        principalColumn: "IdNegocio",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ventas",
                columns: table => new
                {
                    IdVenta = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdNegocio = table.Column<int>(type: "integer", nullable: false),
                    IdCliente = table.Column<int>(type: "integer", nullable: true),
                    Total = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    MetodoPago = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    EstadoPago = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    FechaVenta = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GeneroGiro = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ventas", x => x.IdVenta);
                    table.ForeignKey(
                        name: "FK_Ventas_Negocios_IdNegocio",
                        column: x => x.IdNegocio,
                        principalTable: "Negocios",
                        principalColumn: "IdNegocio",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ventas_Usuarios_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AlertasNegocio",
                columns: table => new
                {
                    IdAlertaNegocio = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdNegocio = table.Column<int>(type: "integer", nullable: false),
                    IdItemNegocio = table.Column<int>(type: "integer", nullable: true),
                    Titulo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Mensaje = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    TipoAlerta = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Nivel = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Leida = table.Column<bool>(type: "boolean", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertasNegocio", x => x.IdAlertaNegocio);
                    table.ForeignKey(
                        name: "FK_AlertasNegocio_ItemsNegocio_IdItemNegocio",
                        column: x => x.IdItemNegocio,
                        principalTable: "ItemsNegocio",
                        principalColumn: "IdItemNegocio",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AlertasNegocio_Negocios_IdNegocio",
                        column: x => x.IdNegocio,
                        principalTable: "Negocios",
                        principalColumn: "IdNegocio",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Promociones",
                columns: table => new
                {
                    IdPromocion = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdNegocio = table.Column<int>(type: "integer", nullable: false),
                    IdItemNegocio = table.Column<int>(type: "integer", nullable: true),
                    Titulo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    TipoPromocion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ValorDescuento = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "interval", nullable: true),
                    HoraFin = table.Column<TimeSpan>(type: "interval", nullable: true),
                    FechaInicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Activa = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Promociones", x => x.IdPromocion);
                    table.ForeignKey(
                        name: "FK_Promociones_ItemsNegocio_IdItemNegocio",
                        column: x => x.IdItemNegocio,
                        principalTable: "ItemsNegocio",
                        principalColumn: "IdItemNegocio",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Promociones_Negocios_IdNegocio",
                        column: x => x.IdNegocio,
                        principalTable: "Negocios",
                        principalColumn: "IdNegocio",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetallesVenta",
                columns: table => new
                {
                    IdDetalleVenta = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdVenta = table.Column<int>(type: "integer", nullable: false),
                    IdItemNegocio = table.Column<int>(type: "integer", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "numeric(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesVenta", x => x.IdDetalleVenta);
                    table.ForeignKey(
                        name: "FK_DetallesVenta_ItemsNegocio_IdItemNegocio",
                        column: x => x.IdItemNegocio,
                        principalTable: "ItemsNegocio",
                        principalColumn: "IdItemNegocio",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesVenta_Ventas_IdVenta",
                        column: x => x.IdVenta,
                        principalTable: "Ventas",
                        principalColumn: "IdVenta",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GirosRuleta",
                columns: table => new
                {
                    IdGiroRuleta = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdVenta = table.Column<int>(type: "integer", nullable: false),
                    IdCliente = table.Column<int>(type: "integer", nullable: true),
                    IdPromocion = table.Column<int>(type: "integer", nullable: true),
                    TipoGiro = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    MontoCompra = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    Nivel = table.Column<int>(type: "integer", nullable: false),
                    Usado = table.Column<bool>(type: "boolean", nullable: false),
                    FechaGenerado = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaUsado = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GirosRuleta", x => x.IdGiroRuleta);
                    table.ForeignKey(
                        name: "FK_GirosRuleta_Promociones_IdPromocion",
                        column: x => x.IdPromocion,
                        principalTable: "Promociones",
                        principalColumn: "IdPromocion",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GirosRuleta_Usuarios_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GirosRuleta_Ventas_IdVenta",
                        column: x => x.IdVenta,
                        principalTable: "Ventas",
                        principalColumn: "IdVenta",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Recompensas",
                columns: table => new
                {
                    IdRecompensa = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdGiroRuleta = table.Column<int>(type: "integer", nullable: false),
                    IdCliente = table.Column<int>(type: "integer", nullable: true),
                    IdPromocion = table.Column<int>(type: "integer", nullable: true),
                    Premio = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TipoRecompensa = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Valor = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    Estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    FechaGanada = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaAcreditacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recompensas", x => x.IdRecompensa);
                    table.ForeignKey(
                        name: "FK_Recompensas_GirosRuleta_IdGiroRuleta",
                        column: x => x.IdGiroRuleta,
                        principalTable: "GirosRuleta",
                        principalColumn: "IdGiroRuleta",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Recompensas_Promociones_IdPromocion",
                        column: x => x.IdPromocion,
                        principalTable: "Promociones",
                        principalColumn: "IdPromocion",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Recompensas_Usuarios_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlertasNegocio_IdItemNegocio",
                table: "AlertasNegocio",
                column: "IdItemNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_AlertasNegocio_IdNegocio",
                table: "AlertasNegocio",
                column: "IdNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVenta_IdItemNegocio",
                table: "DetallesVenta",
                column: "IdItemNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVenta_IdVenta",
                table: "DetallesVenta",
                column: "IdVenta");

            migrationBuilder.CreateIndex(
                name: "IX_GirosRuleta_IdCliente",
                table: "GirosRuleta",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_GirosRuleta_IdPromocion",
                table: "GirosRuleta",
                column: "IdPromocion");

            migrationBuilder.CreateIndex(
                name: "IX_GirosRuleta_IdVenta",
                table: "GirosRuleta",
                column: "IdVenta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemsNegocio_IdNegocio",
                table: "ItemsNegocio",
                column: "IdNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_IdCategoriaNegocio",
                table: "Negocios",
                column: "IdCategoriaNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_IdUsuarioPropietario",
                table: "Negocios",
                column: "IdUsuarioPropietario");

            migrationBuilder.CreateIndex(
                name: "IX_Promociones_IdItemNegocio",
                table: "Promociones",
                column: "IdItemNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_Promociones_IdNegocio",
                table: "Promociones",
                column: "IdNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_Recompensas_IdCliente",
                table: "Recompensas",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_Recompensas_IdGiroRuleta",
                table: "Recompensas",
                column: "IdGiroRuleta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recompensas_IdPromocion",
                table: "Recompensas",
                column: "IdPromocion");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdCliente",
                table: "Ventas",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdNegocio",
                table: "Ventas",
                column: "IdNegocio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlertasNegocio");

            migrationBuilder.DropTable(
                name: "DetallesVenta");

            migrationBuilder.DropTable(
                name: "Recompensas");

            migrationBuilder.DropTable(
                name: "GirosRuleta");

            migrationBuilder.DropTable(
                name: "Promociones");

            migrationBuilder.DropTable(
                name: "Ventas");

            migrationBuilder.DropTable(
                name: "ItemsNegocio");

            migrationBuilder.DropTable(
                name: "Negocios");

            migrationBuilder.DropTable(
                name: "CategoriasNegocio");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
