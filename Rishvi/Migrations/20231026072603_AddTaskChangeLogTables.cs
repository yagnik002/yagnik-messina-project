using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddTaskChangeLogTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "GeneralSettings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Key",
                table: "GeneralSettings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.CreateTable(
                name: "TaskPriority",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskPriorityName = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    TaskPriorityCssClass = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    TaskPriorityIcon = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    IsPending = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0"),
                    IsDeployed = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0"),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskPriority", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskPriority_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskPriority_AdminUser_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TaskStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskStatusName = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    TaskStatusCssClass = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    TaskStatusIcon = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    IsPending = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0"),
                    IsDeployed = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0"),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskStatus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskStatus_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskStatus_AdminUser_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TaskType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskTypeName = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    TaskTypeCssClass = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    TaskTypeIcon = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    IsPending = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0"),
                    IsDeployed = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0"),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskType_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskType_AdminUser_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Version",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionNumber = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    IsStaging = table.Column<bool>(type: "bit", nullable: false),
                    IsProduction = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0"),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Version", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Version_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Version_AdminUser_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Task",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskTitle = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    TaskDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sequence = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    ParentTaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CurrentTaskStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskPriorityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Task", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Task_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Task_AdminUser_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id"
                        );
                    table.ForeignKey(
                        name: "FK_Task_Task_ParentTaskId",
                        column: x => x.ParentTaskId,
                        principalTable: "Task",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Task_TaskPriority_TaskPriorityId",
                        column: x => x.TaskPriorityId,
                        principalTable: "TaskPriority",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Task_TaskStatus_CurrentTaskStatusId",
                        column: x => x.CurrentTaskStatusId,
                        principalTable: "TaskStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Task_TaskType_TaskTypeId",
                        column: x => x.TaskTypeId,
                        principalTable: "TaskType",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ChangeLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChangeLogDescription = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()"),
                    PublishedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChangeLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChangeLogs_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChangeLogs_AdminUser_PublishedById",
                        column: x => x.PublishedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ChangeLogs_AdminUser_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ChangeLogs_Version_VersionId",
                        column: x => x.VersionId,
                        principalTable: "Version",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ChangeLogWiseTask",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChangeLogId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChangeLogWiseTaskDescription = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    TaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChangeLogWiseTask", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChangeLogWiseTask_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);

                    table.ForeignKey(
                        name: "FK_ChangeLogWiseTask_ChangeLogs_ChangeLogId",
                        column: x => x.ChangeLogId,
                        principalTable: "ChangeLogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ChangeLogWiseTask_Task_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Task",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                       name: "FK_ChangeLogWiseTask_AdminUser_UpdatedById",
                       column: x => x.UpdatedById,
                       principalTable: "AdminUser",
                       principalColumn: "Id",
                       onDelete: ReferentialAction.NoAction
                       );
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChangeLogs_CreatedById",
                table: "ChangeLogs",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeLogs_PublishedById",
                table: "ChangeLogs",
                column: "PublishedById");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeLogs_UpdatedById",
                table: "ChangeLogs",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeLogs_VersionId",
                table: "ChangeLogs",
                column: "VersionId");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeLogWiseTask_ChangeLogId",
                table: "ChangeLogWiseTask",
                column: "ChangeLogId");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeLogWiseTask_CreatedById",
                table: "ChangeLogWiseTask",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeLogWiseTask_TaskId",
                table: "ChangeLogWiseTask",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeLogWiseTask_UpdatedById",
                table: "ChangeLogWiseTask",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Task_CreatedById",
                table: "Task",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Task_CurrentTaskStatusId",
                table: "Task",
                column: "CurrentTaskStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Task_ParentTaskId",
                table: "Task",
                column: "ParentTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Task_TaskPriorityId",
                table: "Task",
                column: "TaskPriorityId");

            migrationBuilder.CreateIndex(
                name: "IX_Task_TaskTypeId",
                table: "Task",
                column: "TaskTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Task_UpdatedById",
                table: "Task",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskPriority_CreatedById",
                table: "TaskPriority",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskPriority_UpdatedById",
                table: "TaskPriority",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskStatus_CreatedById",
                table: "TaskStatus",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskStatus_UpdatedById",
                table: "TaskStatus",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskType_CreatedById",
                table: "TaskType",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskType_UpdatedById",
                table: "TaskType",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Version_CreatedById",
                table: "Version",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Version_UpdatedById",
                table: "Version",
                column: "UpdatedById");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChangeLogWiseTask");

            migrationBuilder.DropTable(
                name: "ChangeLogs");

            migrationBuilder.DropTable(
                name: "Task");

            migrationBuilder.DropTable(
                name: "Version");

            migrationBuilder.DropTable(
                name: "TaskPriority");

            migrationBuilder.DropTable(
                name: "TaskStatus");

            migrationBuilder.DropTable(
                name: "TaskType");

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "GeneralSettings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Key",
                table: "GeneralSettings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }
    }
}
