using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "FormaPagamento",
                columns: table => new
                {
                    Codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Descricao = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    BaixaSaldoConta = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    Ativo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormaPagamento", x => x.Codigo);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Pessoa",
                columns: table => new
                {
                    Codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nome = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Cpf = table.Column<string>(type: "varchar(11)", maxLength: 11, nullable: false),
                    Rg = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    DataNascimento = table.Column<DateOnly>(type: "date", nullable: false),
                    Uf = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false),
                    Cidade = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    EnderecoRua = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    EnderecoNumero = table.Column<int>(type: "int", nullable: true),
                    EnderecoComplemento = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Cep = table.Column<string>(type: "varchar(8)", maxLength: 8, nullable: false),
                    Ativo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pessoa", x => x.Codigo);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Conta",
                columns: table => new
                {
                    Codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CodigoPessoa = table.Column<int>(type: "int", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Agencia = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    ContaNumero = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    DigitoVerificador = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false),
                    InstituicaoFinanceira = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    SaldoInicial = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false, defaultValue: 0m),
                    GerenteConta = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    Ativo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conta", x => x.Codigo);
                    table.ForeignKey(
                        name: "FK_Conta_Pessoa_CodigoPessoa",
                        column: x => x.CodigoPessoa,
                        principalTable: "Pessoa",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Movimentacao",
                columns: table => new
                {
                    Codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CodigoPessoa = table.Column<int>(type: "int", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    DataMovimentacao = table.Column<DateOnly>(type: "date", nullable: false),
                    DataVencimento = table.Column<DateOnly>(type: "date", nullable: false),
                    ValorTotal = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movimentacao", x => x.Codigo);
                    table.ForeignKey(
                        name: "FK_Movimentacao_Pessoa_CodigoPessoa",
                        column: x => x.CodigoPessoa,
                        principalTable: "Pessoa",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PagamentoMovimentacao",
                columns: table => new
                {
                    Codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CodigoMovimentacao = table.Column<int>(type: "int", nullable: false),
                    CodigoConta = table.Column<int>(type: "int", nullable: false),
                    CodigoFormaPagamento = table.Column<int>(type: "int", nullable: false),
                    DataPagamento = table.Column<DateOnly>(type: "date", nullable: false),
                    ValorPago = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagamentoMovimentacao", x => x.Codigo);
                    table.ForeignKey(
                        name: "FK_PagamentoMovimentacao_Conta_CodigoConta",
                        column: x => x.CodigoConta,
                        principalTable: "Conta",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PagamentoMovimentacao_FormaPagamento_CodigoFormaPagamento",
                        column: x => x.CodigoFormaPagamento,
                        principalTable: "FormaPagamento",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PagamentoMovimentacao_Movimentacao_CodigoMovimentacao",
                        column: x => x.CodigoMovimentacao,
                        principalTable: "Movimentacao",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Conta_CodigoPessoa",
                table: "Conta",
                column: "CodigoPessoa");

            migrationBuilder.CreateIndex(
                name: "IX_Movimentacao_CodigoPessoa",
                table: "Movimentacao",
                column: "CodigoPessoa");

            migrationBuilder.CreateIndex(
                name: "IX_PagamentoMovimentacao_CodigoConta",
                table: "PagamentoMovimentacao",
                column: "CodigoConta");

            migrationBuilder.CreateIndex(
                name: "IX_PagamentoMovimentacao_CodigoFormaPagamento",
                table: "PagamentoMovimentacao",
                column: "CodigoFormaPagamento");

            migrationBuilder.CreateIndex(
                name: "IX_PagamentoMovimentacao_CodigoMovimentacao",
                table: "PagamentoMovimentacao",
                column: "CodigoMovimentacao");

            migrationBuilder.CreateIndex(
                name: "IX_Pessoa_Cpf",
                table: "Pessoa",
                column: "Cpf",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PagamentoMovimentacao");

            migrationBuilder.DropTable(
                name: "Conta");

            migrationBuilder.DropTable(
                name: "FormaPagamento");

            migrationBuilder.DropTable(
                name: "Movimentacao");

            migrationBuilder.DropTable(
                name: "Pessoa");
        }
    }
}
