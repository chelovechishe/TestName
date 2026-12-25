using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Directors",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Surname = table.Column<string>(type: "text", nullable: false),
                    Patronymic = table.Column<string>(type: "text", nullable: false),
                    IsCurrent = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Directors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EducationForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Educations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Educations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FormAttestations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormAttestations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Grades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Specialities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specialities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AdmissionRequirements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MinAverageScore = table.Column<double>(type: "double precision", nullable: false),
                    MinEducationId = table.Column<int>(type: "integer", nullable: true),
                    MinBirthDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RequirePassport = table.Column<bool>(type: "boolean", nullable: false),
                    RequireSnils = table.Column<bool>(type: "boolean", nullable: false),
                    RequireEducationDoc = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionRequirements_Educations_MinEducationId",
                        column: x => x.MinEducationId,
                        principalTable: "Educations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Applications",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Surname = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Patronymic = table.Column<string>(type: "text", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PassportSeries = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    PassportNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    SnilsNumber = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    EducationId = table.Column<int>(type: "integer", nullable: true),
                    OrganizationName = table.Column<string>(type: "text", nullable: true),
                    Series = table.Column<string>(type: "text", nullable: true),
                    Number = table.Column<string>(type: "text", nullable: true),
                    IssueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AverageScore = table.Column<double>(type: "double precision", nullable: true),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    RejectReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Applications_Educations_EducationId",
                        column: x => x.EducationId,
                        principalTable: "Educations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GroupName = table.Column<string>(type: "text", nullable: false),
                    SpecialityId = table.Column<int>(type: "integer", nullable: true),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    EducationBase = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Groups_Specialities_SpecialityId",
                        column: x => x.SpecialityId,
                        principalTable: "Specialities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Surname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Patronymic = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RegistrationAddress = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    ActualAddress = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Passport_Series = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    Passport_Number = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    Passport_WhoIssued = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Passport_IssueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Passport_Code = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    Snils_Number = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    Snils_BirthPlace = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Snils_Sex = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    Snils_RegistrationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Document_OrganizationName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Document_Series = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Document_Number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Document_IssueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Document_AverageScore = table.Column<double>(type: "double precision", nullable: true),
                    PaymentMethod = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DiscountPercent = table.Column<decimal>(type: "numeric", nullable: true),
                    EducationId = table.Column<int>(type: "integer", nullable: true),
                    GroupId = table.Column<long>(type: "bigint", nullable: true),
                    ContractNumber = table.Column<string>(type: "text", nullable: true),
                    ContractDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EducationFormId = table.Column<int>(type: "integer", nullable: true),
                    IsSurnameDeclinable = table.Column<bool>(type: "boolean", nullable: false),
                    DiplomaSPOId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_EducationForms_EducationFormId",
                        column: x => x.EducationFormId,
                        principalTable: "EducationForms",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Students_Educations_EducationId",
                        column: x => x.EducationId,
                        principalTable: "Educations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Students_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Syllabi",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SubjectId = table.Column<long>(type: "bigint", nullable: false),
                    Hours = table.Column<int>(type: "integer", nullable: false),
                    FormAttestationId = table.Column<int>(type: "integer", nullable: false),
                    GroupId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Syllabi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Syllabi_FormAttestations_FormAttestationId",
                        column: x => x.FormAttestationId,
                        principalTable: "FormAttestations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Syllabi_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Syllabi_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdditionalDocs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    IsPassScaned = table.Column<bool>(type: "boolean", nullable: false),
                    IsSnilsScaned = table.Column<bool>(type: "boolean", nullable: false),
                    IsEdDocScaned = table.Column<bool>(type: "boolean", nullable: false),
                    IsContractScaned = table.Column<bool>(type: "boolean", nullable: false),
                    IsPhotoScaned = table.Column<bool>(type: "boolean", nullable: false),
                    Is086yScaned = table.Column<bool>(type: "boolean", nullable: false),
                    IsMillDocScaned = table.Column<bool>(type: "boolean", nullable: false),
                    IsApplicationScaned = table.Column<bool>(type: "boolean", nullable: false),
                    PassScanPath = table.Column<string>(type: "text", nullable: true),
                    SnilsScanPath = table.Column<string>(type: "text", nullable: true),
                    EdDocScanPath = table.Column<string>(type: "text", nullable: true),
                    ContractScanPath = table.Column<string>(type: "text", nullable: true),
                    PhotoScanPath = table.Column<string>(type: "text", nullable: true),
                    Spravka086yScanPath = table.Column<string>(type: "text", nullable: true),
                    MillDocScanPath = table.Column<string>(type: "text", nullable: true),
                    ApplicationScanPath = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdditionalDocs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdditionalDocs_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Declensions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    PartOfName = table.Column<string>(type: "text", nullable: true),
                    Nominative = table.Column<string>(type: "text", nullable: true),
                    Genitive = table.Column<string>(type: "text", nullable: true),
                    Dative = table.Column<string>(type: "text", nullable: true),
                    Accusative = table.Column<string>(type: "text", nullable: true),
                    Instrumental = table.Column<string>(type: "text", nullable: true),
                    Prepositional = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Declensions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Declensions_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DiplomaSPOs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StudentId = table.Column<long>(type: "bigint", nullable: true),
                    OrganizationName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Series = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    IssueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Qualification = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiplomaSPOs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiplomaSPOs_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Movements",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Course = table.Column<string>(type: "text", nullable: false),
                    MoveNumber = table.Column<long>(type: "bigint", nullable: false),
                    MoveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OrderId = table.Column<long>(type: "bigint", nullable: false),
                    StudentId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Movements_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Movements_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Totals",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StudentId = table.Column<long>(type: "bigint", nullable: true),
                    DemonstrationExamId = table.Column<long>(type: "bigint", nullable: true),
                    DiplomaId = table.Column<long>(type: "bigint", nullable: true),
                    DiplomaWorkId = table.Column<long>(type: "bigint", nullable: true),
                    DirectorId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Totals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Totals_Directors_DirectorId",
                        column: x => x.DirectorId,
                        principalTable: "Directors",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Totals_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StudySyllabusAttestations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    SyllabusId = table.Column<long>(type: "bigint", nullable: false),
                    GradeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudySyllabusAttestations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudySyllabusAttestations_Grades_GradeId",
                        column: x => x.GradeId,
                        principalTable: "Grades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudySyllabusAttestations_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudySyllabusAttestations_Syllabi_SyllabusId",
                        column: x => x.SyllabusId,
                        principalTable: "Syllabi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DemonstrationExams",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    GradeId = table.Column<int>(type: "integer", nullable: true),
                    ProtocolDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ProtocolNumber = table.Column<string>(type: "text", nullable: true),
                    Qualification = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemonstrationExams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DemonstrationExams_Grades_GradeId",
                        column: x => x.GradeId,
                        principalTable: "Grades",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DemonstrationExams_Totals_Id",
                        column: x => x.Id,
                        principalTable: "Totals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Diplomas",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    RegistrationNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    IsuueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsRed = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diplomas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Diplomas_Totals_Id",
                        column: x => x.Id,
                        principalTable: "Totals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DiplomWorks",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Theme = table.Column<string>(type: "text", nullable: true),
                    GradeId = table.Column<int>(type: "integer", nullable: true),
                    ProtocolDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ProtocolNumber = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiplomWorks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiplomWorks_Grades_GradeId",
                        column: x => x.GradeId,
                        principalTable: "Grades",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DiplomWorks_Totals_Id",
                        column: x => x.Id,
                        principalTable: "Totals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalDocs_StudentId",
                table: "AdditionalDocs",
                column: "StudentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionRequirements_MinEducationId",
                table: "AdmissionRequirements",
                column: "MinEducationId");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_EducationId",
                table: "Applications",
                column: "EducationId");

            migrationBuilder.CreateIndex(
                name: "IX_Declensions_StudentId",
                table: "Declensions",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_DemonstrationExams_GradeId",
                table: "DemonstrationExams",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_DiplomaSPOs_StudentId",
                table: "DiplomaSPOs",
                column: "StudentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiplomWorks_GradeId",
                table: "DiplomWorks",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_SpecialityId",
                table: "Groups",
                column: "SpecialityId");

            migrationBuilder.CreateIndex(
                name: "IX_Movements_OrderId",
                table: "Movements",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Movements_StudentId",
                table: "Movements",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_EducationFormId",
                table: "Students",
                column: "EducationFormId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_EducationId",
                table: "Students",
                column: "EducationId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_GroupId",
                table: "Students",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_StudySyllabusAttestations_GradeId",
                table: "StudySyllabusAttestations",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_StudySyllabusAttestations_StudentId",
                table: "StudySyllabusAttestations",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudySyllabusAttestations_SyllabusId",
                table: "StudySyllabusAttestations",
                column: "SyllabusId");

            migrationBuilder.CreateIndex(
                name: "IX_Syllabi_FormAttestationId",
                table: "Syllabi",
                column: "FormAttestationId");

            migrationBuilder.CreateIndex(
                name: "IX_Syllabi_GroupId",
                table: "Syllabi",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Syllabi_SubjectId",
                table: "Syllabi",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Totals_DirectorId",
                table: "Totals",
                column: "DirectorId");

            migrationBuilder.CreateIndex(
                name: "IX_Totals_StudentId",
                table: "Totals",
                column: "StudentId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdditionalDocs");

            migrationBuilder.DropTable(
                name: "AdmissionRequirements");

            migrationBuilder.DropTable(
                name: "Applications");

            migrationBuilder.DropTable(
                name: "Declensions");

            migrationBuilder.DropTable(
                name: "DemonstrationExams");

            migrationBuilder.DropTable(
                name: "Diplomas");

            migrationBuilder.DropTable(
                name: "DiplomaSPOs");

            migrationBuilder.DropTable(
                name: "DiplomWorks");

            migrationBuilder.DropTable(
                name: "Movements");

            migrationBuilder.DropTable(
                name: "StudySyllabusAttestations");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Totals");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Grades");

            migrationBuilder.DropTable(
                name: "Syllabi");

            migrationBuilder.DropTable(
                name: "Directors");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "FormAttestations");

            migrationBuilder.DropTable(
                name: "Subjects");

            migrationBuilder.DropTable(
                name: "EducationForms");

            migrationBuilder.DropTable(
                name: "Educations");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "Specialities");
        }
    }
}
