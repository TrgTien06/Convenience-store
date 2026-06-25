using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ConvenienceStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CATEGORIES",
                columns: table => new
                {
                    CATEGORY_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NAME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    PARENT_ID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    IS_PERISHABLE = table.Column<string>(type: "NVARCHAR2(1)", maxLength: 1, nullable: false, defaultValue: "N"),
                    ALLOW_RETURN = table.Column<string>(type: "NVARCHAR2(1)", maxLength: 1, nullable: false, defaultValue: "Y")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CATEGORIES", x => x.CATEGORY_ID);
                    table.ForeignKey(
                        name: "FK_CATEGORIES_CATEGORIES_PARENT_ID",
                        column: x => x.PARENT_ID,
                        principalTable: "CATEGORIES",
                        principalColumn: "CATEGORY_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CUSTOMERS",
                columns: table => new
                {
                    CUSTOMER_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    FULL_NAME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    PHONE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    EMAIL = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    PASSWORD_HASH = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    LOYALTY_POINTS = table.Column<decimal>(type: "NUMBER(10,2)", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    IS_ACTIVE = table.Column<string>(type: "NVARCHAR2(1)", maxLength: 1, nullable: false, defaultValue: "Y"),
                    GENDER = table.Column<string>(type: "NVARCHAR2(1)", maxLength: 1, nullable: true),
                    DATE_OF_BIRTH = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true),
                    ADDRESS = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CUSTOMERS", x => x.CUSTOMER_ID);
                });

            migrationBuilder.CreateTable(
                name: "STORES",
                columns: table => new
                {
                    STORE_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NAME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    ADDRESS = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    PHONE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    LAT = table.Column<decimal>(type: "decimal(10,7)", nullable: true),
                    LNG = table.Column<decimal>(type: "decimal(10,7)", nullable: true),
                    OPEN_TIME = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    CLOSE_TIME = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    IS_ACTIVE = table.Column<string>(type: "NVARCHAR2(1)", maxLength: 1, nullable: false, defaultValue: "Y")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_STORES", x => x.STORE_ID);
                });

            migrationBuilder.CreateTable(
                name: "PRODUCTS",
                columns: table => new
                {
                    PRODUCT_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    SKU = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: false),
                    CATEGORY_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UNIT_PRICE = table.Column<decimal>(type: "NUMBER(12,2)", nullable: false),
                    COST_PRICE = table.Column<decimal>(type: "NUMBER(12,2)", nullable: true),
                    UNIT = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    IMAGE_URL = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    IS_ACTIVE = table.Column<string>(type: "NVARCHAR2(1)", maxLength: 1, nullable: false, defaultValue: "Y")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PRODUCTS", x => x.PRODUCT_ID);
                    table.ForeignKey(
                        name: "FK_PRODUCTS_CATEGORIES_CATEGORY_ID",
                        column: x => x.CATEGORY_ID,
                        principalTable: "CATEGORIES",
                        principalColumn: "CATEGORY_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CUSTOMER_ADDRESSES",
                columns: table => new
                {
                    ADDRESS_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    CUSTOMER_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    LABEL = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    STREET = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: false),
                    DISTRICT = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    CITY = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    LAT = table.Column<decimal>(type: "decimal(10,7)", nullable: true),
                    LNG = table.Column<decimal>(type: "decimal(10,7)", nullable: true),
                    IS_DEFAULT = table.Column<string>(type: "NVARCHAR2(1)", maxLength: 1, nullable: false, defaultValue: "N")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CUSTOMER_ADDRESSES", x => x.ADDRESS_ID);
                    table.ForeignKey(
                        name: "FK_CUSTOMER_ADDRESSES_CUSTOMERS_CUSTOMER_ID",
                        column: x => x.CUSTOMER_ID,
                        principalTable: "CUSTOMERS",
                        principalColumn: "CUSTOMER_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "STAFF",
                columns: table => new
                {
                    STAFF_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    FULL_NAME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    PHONE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    EMAIL = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    PASSWORD_HASH = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    ROLE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: false),
                    STORE_ID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    IS_ACTIVE = table.Column<string>(type: "NVARCHAR2(1)", maxLength: 1, nullable: false, defaultValue: "Y")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_STAFF", x => x.STAFF_ID);
                    table.ForeignKey(
                        name: "FK_STAFF_STORES_STORE_ID",
                        column: x => x.STORE_ID,
                        principalTable: "STORES",
                        principalColumn: "STORE_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "INVENTORIES",
                columns: table => new
                {
                    INVENTORY_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    PRODUCT_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    STORE_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    QUANTITY = table.Column<decimal>(type: "NUMBER(10,3)", nullable: false),
                    LOW_STOCK_THRESHOLD = table.Column<decimal>(type: "NUMBER(10,3)", nullable: false),
                    LAST_UPDATED = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INVENTORIES", x => x.INVENTORY_ID);
                    table.ForeignKey(
                        name: "FK_INVENTORIES_PRODUCTS_PRODUCT_ID",
                        column: x => x.PRODUCT_ID,
                        principalTable: "PRODUCTS",
                        principalColumn: "PRODUCT_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_INVENTORIES_STORES_STORE_ID",
                        column: x => x.STORE_ID,
                        principalTable: "STORES",
                        principalColumn: "STORE_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PRODUCT_LOTS",
                columns: table => new
                {
                    LOT_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    PRODUCT_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    STORE_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    LOT_NUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    MFG_DATE = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true),
                    EXP_DATE = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    QUANTITY = table.Column<decimal>(type: "NUMBER(10,3)", nullable: false),
                    REMAINING_QTY = table.Column<decimal>(type: "NUMBER(10,3)", nullable: false),
                    IMPORT_DATE = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PRODUCT_LOTS", x => x.LOT_ID);
                    table.ForeignKey(
                        name: "FK_PRODUCT_LOTS_PRODUCTS_PRODUCT_ID",
                        column: x => x.PRODUCT_ID,
                        principalTable: "PRODUCTS",
                        principalColumn: "PRODUCT_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PRODUCT_LOTS_STORES_STORE_ID",
                        column: x => x.STORE_ID,
                        principalTable: "STORES",
                        principalColumn: "STORE_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PRODUCT_REVIEWS",
                columns: table => new
                {
                    REVIEW_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    PRODUCT_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    USER_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    USER_NAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    RATING = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    COMMENT = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PRODUCT_REVIEWS", x => x.REVIEW_ID);
                    table.ForeignKey(
                        name: "FK_PRODUCT_REVIEWS_PRODUCTS_PRODUCT_ID",
                        column: x => x.PRODUCT_ID,
                        principalTable: "PRODUCTS",
                        principalColumn: "PRODUCT_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ORDERS",
                columns: table => new
                {
                    ORDER_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    CUSTOMER_ID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    STORE_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ORDER_TYPE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    STATUS = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false, defaultValue: "PENDING"),
                    SUBTOTAL = table.Column<decimal>(type: "NUMBER(14,2)", nullable: false),
                    SHIPPING_FEE = table.Column<decimal>(type: "NUMBER(10,2)", nullable: false),
                    DISCOUNT_AMOUNT = table.Column<decimal>(type: "NUMBER(10,2)", nullable: false),
                    TOTAL_AMOUNT = table.Column<decimal>(type: "NUMBER(14,2)", nullable: false),
                    PAYMENT_METHOD = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    PAYMENT_STATUS = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false, defaultValue: "UNPAID"),
                    DELIVERY_ADDRESS_ID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    QR_CODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    NOTES = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CREATED_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    COMPLETED_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ORDERS", x => x.ORDER_ID);
                    table.ForeignKey(
                        name: "FK_ORDERS_CUSTOMERS_CUSTOMER_ID",
                        column: x => x.CUSTOMER_ID,
                        principalTable: "CUSTOMERS",
                        principalColumn: "CUSTOMER_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ORDERS_CUSTOMER_ADDRESSES_DELIVERY_ADDRESS_ID",
                        column: x => x.DELIVERY_ADDRESS_ID,
                        principalTable: "CUSTOMER_ADDRESSES",
                        principalColumn: "ADDRESS_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ORDERS_STORES_STORE_ID",
                        column: x => x.STORE_ID,
                        principalTable: "STORES",
                        principalColumn: "STORE_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FLASH_SALES",
                columns: table => new
                {
                    FLASH_SALE_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    PRODUCT_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    STORE_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DISCOUNT_PCT = table.Column<decimal>(type: "NUMBER(5,2)", nullable: false),
                    START_TIME = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    END_TIME = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    TRIGGERED_BY = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: false, defaultValue: "MANUAL"),
                    LOT_ID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    IS_ACTIVE = table.Column<string>(type: "NVARCHAR2(1)", maxLength: 1, nullable: false, defaultValue: "Y")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FLASH_SALES", x => x.FLASH_SALE_ID);
                    table.ForeignKey(
                        name: "FK_FLASH_SALES_PRODUCTS_PRODUCT_ID",
                        column: x => x.PRODUCT_ID,
                        principalTable: "PRODUCTS",
                        principalColumn: "PRODUCT_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FLASH_SALES_PRODUCT_LOTS_LOT_ID",
                        column: x => x.LOT_ID,
                        principalTable: "PRODUCT_LOTS",
                        principalColumn: "LOT_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_FLASH_SALES_STORES_STORE_ID",
                        column: x => x.STORE_ID,
                        principalTable: "STORES",
                        principalColumn: "STORE_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ORDER_ITEMS",
                columns: table => new
                {
                    ORDER_ITEM_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ORDER_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    PRODUCT_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    LOT_ID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    QUANTITY = table.Column<decimal>(type: "NUMBER(10,3)", nullable: false),
                    UNIT_PRICE = table.Column<decimal>(type: "NUMBER(12,2)", nullable: false),
                    ITEM_DISCOUNT = table.Column<decimal>(type: "NUMBER(10,2)", nullable: false),
                    LINE_TOTAL = table.Column<decimal>(type: "NUMBER(14,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ORDER_ITEMS", x => x.ORDER_ITEM_ID);
                    table.ForeignKey(
                        name: "FK_ORDER_ITEMS_ORDERS_ORDER_ID",
                        column: x => x.ORDER_ID,
                        principalTable: "ORDERS",
                        principalColumn: "ORDER_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ORDER_ITEMS_PRODUCTS_PRODUCT_ID",
                        column: x => x.PRODUCT_ID,
                        principalTable: "PRODUCTS",
                        principalColumn: "PRODUCT_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ORDER_ITEMS_PRODUCT_LOTS_LOT_ID",
                        column: x => x.LOT_ID,
                        principalTable: "PRODUCT_LOTS",
                        principalColumn: "LOT_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RETURNS",
                columns: table => new
                {
                    RETURN_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ORDER_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ORDER_ITEM_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CUSTOMER_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REASON = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    IMAGE_URLS = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    QUANTITY_RETURN = table.Column<decimal>(type: "NUMBER(10,3)", nullable: false),
                    STATUS = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false, defaultValue: "PENDING"),
                    RESOLUTION = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    REFUND_AMOUNT = table.Column<decimal>(type: "NUMBER(12,2)", nullable: true),
                    APPROVED_BY = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CREATED_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    RESOLVED_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RETURNS", x => x.RETURN_ID);
                    table.ForeignKey(
                        name: "FK_RETURNS_CUSTOMERS_CUSTOMER_ID",
                        column: x => x.CUSTOMER_ID,
                        principalTable: "CUSTOMERS",
                        principalColumn: "CUSTOMER_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RETURNS_ORDERS_ORDER_ID",
                        column: x => x.ORDER_ID,
                        principalTable: "ORDERS",
                        principalColumn: "ORDER_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RETURNS_ORDER_ITEMS_ORDER_ITEM_ID",
                        column: x => x.ORDER_ITEM_ID,
                        principalTable: "ORDER_ITEMS",
                        principalColumn: "ORDER_ITEM_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RETURNS_STAFF_APPROVED_BY",
                        column: x => x.APPROVED_BY,
                        principalTable: "STAFF",
                        principalColumn: "STAFF_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "CATEGORIES",
                columns: new[] { "CATEGORY_ID", "ALLOW_RETURN", "IS_PERISHABLE", "NAME", "PARENT_ID" },
                values: new object[,]
                {
                    { 1, "Y", "N", "Nước giải khát", null },
                    { 2, "Y", "N", "Bánh kẹo", null },
                    { 3, "Y", "N", "Mì - Cháo - Phở", null },
                    { 4, "N", "Y", "Sữa - Sữa chua", null },
                    { 5, "N", "Y", "Đồ ăn nhanh", null },
                    { 6, "Y", "N", "Đồ dùng cá nhân", null },
                    { 7, "Y", "N", "Văn phòng phẩm", null },
                    { 8, "Y", "N", "Đồ uống có cồn", null }
                });

            migrationBuilder.InsertData(
                table: "CUSTOMERS",
                columns: new[] { "CUSTOMER_ID", "ADDRESS", "CREATED_AT", "DATE_OF_BIRTH", "EMAIL", "FULL_NAME", "GENDER", "IS_ACTIVE", "LOYALTY_POINTS", "PASSWORD_HASH", "PHONE" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), null, "an.nguyen@gmail.com", "Nguyễn Văn An", null, "Y", 150m, "$2a$11$6kWVCZo3l75Az12vN/4CzOaQa.H/t4f89E7C9S4.XGJIU5vOb5NK.", "0901111111" },
                    { 2, null, new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "binh.tran@gmail.com", "Trần Thị Bình", null, "Y", 320m, "$2a$11$jQbf.yoO.GEZTQ7SE0jc3OiffLbKWPGJRrMWR2tWlsD6DYJg7qVvu", "0902222222" },
                    { 3, null, new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Utc), null, "cuong.le@gmail.com", "Lê Hoàng Cường", null, "Y", 80m, "$2a$11$VcYCfgAbaZkU2LndbJoy6ePAhLd2WhlbVQbnvisWeLvxh2fmEIQE2", "0903333333" },
                    { 4, null, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), null, "dung.pham@gmail.com", "Phạm Minh Dũng", null, "Y", 500m, "$2a$11$N8It1gi3fc5eG/6rCv1yxeSP0eezC7sUaTJAe218bmF8Cf8hjW1JW", "0904444444" },
                    { 5, null, new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, "em.hoang@gmail.com", "Hoàng Thị Em", null, "Y", 0m, "$2a$11$zKVkoHmcxcAMYs5J0DZj8OyXx6.Nrp3u8OGdMN7Gf2/fVbcBXMKTi", "0905555555" }
                });

            migrationBuilder.InsertData(
                table: "STORES",
                columns: new[] { "STORE_ID", "ADDRESS", "CLOSE_TIME", "IS_ACTIVE", "LAT", "LNG", "NAME", "OPEN_TIME", "PHONE" },
                values: new object[,]
                {
                    { 1, "123 Nguyễn Huệ, Quận 1, TP.HCM", "23:00", "Y", 10.7731m, 106.7030m, "HTT Nguyễn Huệ", "06:00", "028-1234-5678" },
                    { 2, "456 Lê Lợi, Quận 1, TP.HCM", "23:00", "Y", 10.7726m, 106.6980m, "HTT Lê Lợi", "06:00", "028-8765-4321" },
                    { 3, "789 Phạm Văn Đồng, Thủ Đức, TP.HCM", "23:59", "Y", 10.8380m, 106.6830m, "HTT Phạm Văn Đồng", "00:00", "028-1111-2222" }
                });

            migrationBuilder.InsertData(
                table: "CUSTOMER_ADDRESSES",
                columns: new[] { "ADDRESS_ID", "CITY", "CUSTOMER_ID", "DISTRICT", "IS_DEFAULT", "LABEL", "LAT", "LNG", "STREET" },
                values: new object[,]
                {
                    { 1, "TP.HCM", 1, "Quận 1", "Y", "Nhà", 10.7720m, 106.6980m, "45 Nguyễn Trãi" },
                    { 2, "TP.HCM", 1, "Quận 1", "N", "Công ty", 10.7730m, 106.7000m, "100 Lê Lợi" },
                    { 3, "TP.HCM", 2, "Quận 5", "Y", "Nhà", 10.7540m, 106.6780m, "78 Trần Hưng Đạo" },
                    { 4, "TP.HCM", 3, "Thủ Đức", "Y", "Nhà", 10.8350m, 106.6800m, "200 Phạm Văn Đồng" },
                    { 5, "TP.HCM", 4, "Quận 3", "Y", "Nhà", 10.7780m, 106.6900m, "55 Võ Văn Tần" },
                    { 6, "TP.HCM", 5, "Quận 1", "Y", "Nhà", 10.7735m, 106.7035m, "12 Nguyễn Huệ" }
                });

            migrationBuilder.InsertData(
                table: "ORDERS",
                columns: new[] { "ORDER_ID", "COMPLETED_AT", "CREATED_AT", "CUSTOMER_ID", "DELIVERY_ADDRESS_ID", "DISCOUNT_AMOUNT", "NOTES", "ORDER_TYPE", "PAYMENT_METHOD", "PAYMENT_STATUS", "QR_CODE", "SHIPPING_FEE", "STATUS", "STORE_ID", "SUBTOTAL", "TOTAL_AMOUNT" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 25, 10, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 25, 10, 30, 0, 0, DateTimeKind.Utc), 1, null, 0m, "Khách quen", "IN_STORE", "CASH", "PAID", null, 0m, "COMPLETED", 1, 46000m, 46000m },
                    { 3, new DateTime(2026, 3, 27, 14, 5, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 27, 14, 0, 0, 0, DateTimeKind.Utc), 3, null, 0m, null, "IN_STORE", "CASH", "PAID", null, 0m, "COMPLETED", 3, 35000m, 35000m },
                    { 6, new DateTime(2026, 3, 29, 16, 5, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 29, 16, 0, 0, 0, DateTimeKind.Utc), 1, null, 0m, null, "IN_STORE", "CASH", "PAID", null, 0m, "COMPLETED", 1, 24000m, 24000m },
                    { 8, new DateTime(2026, 3, 30, 12, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 30, 12, 0, 0, 0, DateTimeKind.Utc), 4, null, 10000m, null, "IN_STORE", "BANK_TRANSFER", "PAID", null, 0m, "COMPLETED", 1, 150000m, 140000m }
                });

            migrationBuilder.InsertData(
                table: "PRODUCTS",
                columns: new[] { "PRODUCT_ID", "CATEGORY_ID", "COST_PRICE", "DESCRIPTION", "IMAGE_URL", "IS_ACTIVE", "NAME", "SKU", "UNIT", "UNIT_PRICE" },
                values: new object[,]
                {
                    { 1, 1, 8500m, "Nước ngọt Coca Cola lon 330ml", null, "Y", "Coca Cola lon 330ml", "NGK-001", "Lon", 12000m },
                    { 2, 1, 8000m, "Nước ngọt Pepsi lon 330ml", null, "Y", "Pepsi lon 330ml", "NGK-002", "Lon", 11000m },
                    { 3, 1, 8000m, "Nước ngọt 7Up lon 330ml", null, "Y", "7Up lon 330ml", "NGK-003", "Lon", 11000m },
                    { 4, 1, 3500m, "Nước tinh khiết Aquafina 500ml", null, "Y", "Nước suối Aquafina 500ml", "NGK-004", "Chai", 6000m },
                    { 5, 1, 7000m, "Trà xanh không độ 500ml", null, "Y", "Trà xanh 0 độ 500ml", "NGK-005", "Chai", 10000m },
                    { 6, 1, 11000m, "Nước tăng lực Red Bull 250ml", null, "Y", "Red Bull 250ml", "NGK-006", "Lon", 15000m },
                    { 7, 1, 7000m, "Nước tăng lực Sting vị dâu", null, "Y", "Sting dâu 330ml", "NGK-007", "Chai", 10000m },
                    { 8, 1, 7000m, "Trà C2 vị chanh 455ml", null, "Y", "C2 chanh 455ml", "NGK-008", "Chai", 10000m },
                    { 9, 2, 16000m, "Bánh quy Oreo socola 133g", null, "Y", "Bánh Oreo 133g", "BK-001", "Gói", 22000m },
                    { 10, 2, 13000m, "Snack khoai tây Lay's 95g", null, "Y", "Snack Lay's 95g", "BK-002", "Gói", 18000m },
                    { 11, 2, 5500m, "Kẹo Mentos bạc hà 37g", null, "Y", "Kẹo Mentos 37g", "BK-003", "Thỏi", 8000m },
                    { 12, 2, 8500m, "Socola KitKat 2 ngón", null, "Y", "Socola KitKat 2F", "BK-004", "Thanh", 12000m },
                    { 13, 2, 20000m, "Bánh Chocopie hộp 6 cái", null, "Y", "Bánh Chocopie 6 cái", "BK-005", "Hộp", 28000m },
                    { 14, 2, 4500m, "Snack Oishi vị tôm 40g", null, "Y", "Snack Oishi tôm 40g", "BK-006", "Gói", 7000m },
                    { 15, 3, 3500m, "Mì Hảo Hảo tôm chua cay 75g", null, "Y", "Mì Hảo Hảo tôm chua cay", "MI-001", "Gói", 5000m },
                    { 16, 3, 3500m, "Mì 3 Miền tôm chua cay", null, "Y", "Mì 3 Miền tôm chua cay", "MI-002", "Gói", 5000m },
                    { 17, 3, 5500m, "Phở bò Vifon 65g", null, "Y", "Phở bò Vifon", "MI-003", "Gói", 8000m },
                    { 18, 3, 5000m, "Mì Omachi xốt bò hầm 80g", null, "Y", "Mì Omachi xốt bò hầm", "MI-004", "Gói", 7000m },
                    { 19, 3, 8500m, "Cháo Cây Thị vị gà 50g", null, "Y", "Cháo Cây Thị gà", "MI-005", "Gói", 12000m },
                    { 20, 4, 6000m, "Sữa tươi tiệt trùng TH 180ml", null, "Y", "Sữa tươi TH True Milk 180ml", "SUA-001", "Hộp", 8000m },
                    { 21, 4, 5000m, "Sữa đậu nành Fami 200ml", null, "Y", "Sữa đậu nành Fami 200ml", "SUA-002", "Hộp", 7000m },
                    { 22, 4, 4000m, "Sữa chua Vinamilk có đường", null, "Y", "Sữa chua Vinamilk 100g", "SUA-003", "Hộp", 6000m },
                    { 23, 4, 6000m, "Sữa lúa mạch Milo 180ml", null, "Y", "Sữa Milo 180ml", "SUA-004", "Hộp", 8000m },
                    { 24, 4, 16000m, "Sữa lên men Yakult lốc 5 chai", null, "Y", "Yakult 5 chai", "SUA-005", "Lốc", 22000m },
                    { 25, 5, 5500m, "Xúc xích CP 40g", null, "Y", "Xúc xích CP 40g", "DAN-001", "Cây", 8000m },
                    { 26, 5, 10000m, "Bánh mì que nhân phô mai", null, "Y", "Bánh mì que phô mai", "DAN-002", "Cái", 15000m },
                    { 27, 5, 18000m, "Cơm cuộn rong biển HTT", null, "Y", "Cơm cuộn rong biển", "DAN-003", "Hộp", 25000m },
                    { 28, 5, 14000m, "Sandwich trứng HTT", null, "Y", "Sandwich trứng", "DAN-004", "Cái", 20000m },
                    { 29, 5, 25000m, "Tokbokki sốt cay Hàn Quốc", null, "Y", "Tokbokki Hàn Quốc", "DAN-005", "Hộp", 35000m },
                    { 30, 5, 20000m, "Gà rán giòn 1 miếng", null, "Y", "Gà rán 1 miếng", "DAN-006", "Cái", 29000m },
                    { 31, 6, 13000m, "Kem đánh răng PS bạc hà 100g", null, "Y", "Kem đánh răng PS 100g", "CN-001", "Tuýp", 18000m },
                    { 32, 6, 25000m, "Dầu gội Clear mát lạnh 140ml", null, "Y", "Dầu gội Clear 140ml", "CN-002", "Chai", 35000m },
                    { 33, 6, 30000m, "Sữa tắm Lifebuoy 250ml", null, "Y", "Sữa tắm Lifebuoy 250ml", "CN-003", "Chai", 42000m },
                    { 34, 6, 10000m, "Khăn giấy Pulppy 100 tờ", null, "Y", "Khăn giấy Pulppy 100 tờ", "CN-004", "Gói", 15000m },
                    { 35, 6, 8000m, "Bàn chải Colgate Slim Soft", null, "Y", "Bàn chải Colgate", "CN-005", "Cái", 12000m },
                    { 36, 7, 3000m, "Bút bi Thiên Long xanh", null, "Y", "Bút bi Thiên Long TL-027", "VP-001", "Cây", 5000m },
                    { 37, 7, 5500m, "Vở 96 trang kẻ ngang", null, "Y", "Vở 96 trang", "VP-002", "Cuốn", 8000m },
                    { 38, 7, 7000m, "Keo dán UHU 8ml", null, "Y", "Keo dán UHU 8ml", "VP-003", "Tuýp", 10000m },
                    { 39, 7, 1800m, "Bút chì 2B Thiên Long", null, "Y", "Bút chì 2B", "VP-004", "Cây", 3000m },
                    { 40, 7, 1800m, "Tẩy 2B Thiên Long", null, "Y", "Tẩy 2B", "VP-005", "Cái", 3000m },
                    { 41, 8, 11000m, "Bia Tiger lon 330ml", null, "Y", "Bia Tiger lon 330ml", "BIA-001", "Lon", 15000m },
                    { 42, 8, 13000m, "Bia Heineken lon 330ml", null, "Y", "Bia Heineken lon 330ml", "BIA-002", "Lon", 18000m },
                    { 43, 8, 10000m, "Bia Sài Gòn Special lon 330ml", null, "Y", "Bia Sài Gòn Special 330ml", "BIA-003", "Lon", 14000m },
                    { 44, 8, 8500m, "Bia 333 lon 330ml", null, "Y", "Bia 333 lon 330ml", "BIA-004", "Lon", 12000m },
                    { 45, 8, 180000m, "Rượu vang đỏ Chile 750ml", null, "Y", "Rượu vang Chile 750ml", "BIA-005", "Chai", 250000m }
                });

            migrationBuilder.InsertData(
                table: "STAFF",
                columns: new[] { "STAFF_ID", "EMAIL", "FULL_NAME", "IS_ACTIVE", "PASSWORD_HASH", "PHONE", "ROLE", "STORE_ID" },
                values: new object[,]
                {
                    { 1, "admin@gmail.com", "Quản trị viên HTT", "Y", "$2a$11$vvZVJYiqtfH2UUsbQsLYQun6nJxqY0eajULH.CEfuazM7H0Ko5M8q", "0900000000", "ADMIN", 1 },
                    { 2, "hoa.nguyen@htt.vn", "Nguyễn Thị Hoa", "Y", "$2a$11$dt9ehRj2VBnRSUlpnSgnTOXMIBZR2ehodyDY2oRPCshmvrPSUS/3S", "0911111111", "MANAGER", 1 },
                    { 3, "bao.tran@htt.vn", "Trần Văn Bảo", "Y", "$2a$11$B1Yo2.nXh3JfTTVwX89x7.qbkweEh97EPRIAAzOQGVsm8yGAr2XaG", "0922222222", "CASHIER", 1 },
                    { 4, "cam.le@htt.vn", "Lê Thị Cẩm", "Y", "$2a$11$GWCLHDEv5IraS/QupDaoqO273fXkqeTJditqWkYB7joifh1xu8lU6", "0933333333", "PICKER", 1 },
                    { 5, "dat.pham@htt.vn", "Phạm Văn Đạt", "Y", "$2a$11$yzHbgH6gwn5607Xg1AquNuja09t1NTV0/yskE43JOPXKFEvyQUQWq", "0944444444", "MANAGER", 2 },
                    { 6, "giang.hoang@htt.vn", "Hoàng Thị Giang", "Y", "$2a$11$mfqI/NWogJO4MCbR2xVgFOl5xOWJC39BjdMrYYYSeXu4IIEzvAw5O", "0955555555", "CASHIER", 3 }
                });

            migrationBuilder.InsertData(
                table: "FLASH_SALES",
                columns: new[] { "FLASH_SALE_ID", "DISCOUNT_PCT", "END_TIME", "IS_ACTIVE", "LOT_ID", "PRODUCT_ID", "START_TIME", "STORE_ID", "TRIGGERED_BY" },
                values: new object[,]
                {
                    { 1, 20m, new DateTime(2026, 3, 30, 18, 0, 0, 0, DateTimeKind.Utc), "Y", null, 1, new DateTime(2026, 3, 30, 12, 0, 0, 0, DateTimeKind.Utc), 1, "MANUAL" },
                    { 2, 15m, new DateTime(2026, 3, 30, 18, 0, 0, 0, DateTimeKind.Utc), "Y", null, 15, new DateTime(2026, 3, 30, 12, 0, 0, 0, DateTimeKind.Utc), 1, "MANUAL" },
                    { 4, 10m, new DateTime(2026, 3, 28, 22, 0, 0, 0, DateTimeKind.Utc), "N", null, 42, new DateTime(2026, 3, 28, 18, 0, 0, 0, DateTimeKind.Utc), 2, "MANUAL" }
                });

            migrationBuilder.InsertData(
                table: "INVENTORIES",
                columns: new[] { "INVENTORY_ID", "LAST_UPDATED", "LOW_STOCK_THRESHOLD", "PRODUCT_ID", "QUANTITY", "STORE_ID" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 1, 100m, 1 },
                    { 2, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 2, 100m, 1 },
                    { 3, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 3, 100m, 1 },
                    { 4, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 4, 100m, 1 },
                    { 5, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 5, 100m, 1 },
                    { 6, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 6, 100m, 1 },
                    { 7, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 7, 100m, 1 },
                    { 8, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 8, 100m, 1 },
                    { 9, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 9, 100m, 1 },
                    { 10, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 10, 100m, 1 },
                    { 11, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 11, 100m, 1 },
                    { 12, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 12, 100m, 1 },
                    { 13, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 13, 100m, 1 },
                    { 14, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 14, 100m, 1 },
                    { 15, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 15, 100m, 1 },
                    { 16, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 16, 100m, 1 },
                    { 17, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 17, 100m, 1 },
                    { 18, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 18, 100m, 1 },
                    { 19, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 19, 100m, 1 },
                    { 20, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 20, 100m, 1 },
                    { 21, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 21, 100m, 1 },
                    { 22, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 22, 100m, 1 },
                    { 23, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 23, 100m, 1 },
                    { 24, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 24, 100m, 1 },
                    { 25, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 25, 100m, 1 },
                    { 26, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 26, 100m, 1 },
                    { 27, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 27, 100m, 1 },
                    { 28, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 28, 100m, 1 },
                    { 29, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 29, 100m, 1 },
                    { 30, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 30, 100m, 1 },
                    { 31, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 31, 100m, 1 },
                    { 32, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 32, 100m, 1 },
                    { 33, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 33, 100m, 1 },
                    { 34, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 34, 100m, 1 },
                    { 35, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 35, 100m, 1 },
                    { 36, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 36, 100m, 1 },
                    { 37, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 37, 100m, 1 },
                    { 38, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 38, 100m, 1 },
                    { 39, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 39, 100m, 1 },
                    { 40, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 40, 100m, 1 },
                    { 41, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 41, 100m, 1 },
                    { 42, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 42, 100m, 1 },
                    { 43, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 43, 100m, 1 },
                    { 44, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 44, 100m, 1 },
                    { 45, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 45, 100m, 1 },
                    { 46, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 1, 80m, 2 },
                    { 47, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 2, 80m, 2 },
                    { 48, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 3, 80m, 2 },
                    { 49, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 4, 80m, 2 },
                    { 50, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 5, 80m, 2 },
                    { 51, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 6, 80m, 2 },
                    { 52, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 7, 80m, 2 },
                    { 53, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 8, 80m, 2 },
                    { 54, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 9, 80m, 2 },
                    { 55, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 10, 80m, 2 },
                    { 56, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 11, 80m, 2 },
                    { 57, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 12, 80m, 2 },
                    { 58, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 13, 80m, 2 },
                    { 59, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 14, 80m, 2 },
                    { 60, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 15, 80m, 2 },
                    { 61, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 16, 80m, 2 },
                    { 62, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 17, 80m, 2 },
                    { 63, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 18, 80m, 2 },
                    { 64, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 19, 80m, 2 },
                    { 65, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 20, 80m, 2 },
                    { 66, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 21, 80m, 2 },
                    { 67, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 22, 80m, 2 },
                    { 68, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 23, 80m, 2 },
                    { 69, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 24, 80m, 2 },
                    { 70, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 25, 80m, 2 },
                    { 71, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 26, 80m, 2 },
                    { 72, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 27, 80m, 2 },
                    { 73, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 28, 80m, 2 },
                    { 74, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 29, 80m, 2 },
                    { 75, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 30, 80m, 2 },
                    { 76, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 31, 80m, 2 },
                    { 77, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 32, 80m, 2 },
                    { 78, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 33, 80m, 2 },
                    { 79, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 34, 80m, 2 },
                    { 80, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 35, 80m, 2 },
                    { 81, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 36, 80m, 2 },
                    { 82, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 37, 80m, 2 },
                    { 83, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 38, 80m, 2 },
                    { 84, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 39, 80m, 2 },
                    { 85, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 40, 80m, 2 },
                    { 86, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 41, 80m, 2 },
                    { 87, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 42, 80m, 2 },
                    { 88, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 43, 80m, 2 },
                    { 89, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 44, 80m, 2 },
                    { 90, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 45, 80m, 2 },
                    { 91, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 1, 60m, 3 },
                    { 92, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 2, 60m, 3 },
                    { 93, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 3, 60m, 3 },
                    { 94, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 4, 60m, 3 },
                    { 95, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 5, 60m, 3 },
                    { 96, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 6, 60m, 3 },
                    { 97, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 7, 60m, 3 },
                    { 98, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 8, 60m, 3 },
                    { 99, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 9, 60m, 3 },
                    { 100, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 10, 60m, 3 },
                    { 101, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 11, 60m, 3 },
                    { 102, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 12, 60m, 3 },
                    { 103, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 13, 60m, 3 },
                    { 104, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 14, 60m, 3 },
                    { 105, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 15, 60m, 3 },
                    { 106, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 16, 60m, 3 },
                    { 107, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 17, 60m, 3 },
                    { 108, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 18, 60m, 3 },
                    { 109, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 19, 60m, 3 },
                    { 110, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 20, 60m, 3 },
                    { 111, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 21, 60m, 3 },
                    { 112, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 22, 60m, 3 },
                    { 113, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 23, 60m, 3 },
                    { 114, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 24, 60m, 3 },
                    { 115, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 25, 60m, 3 },
                    { 116, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 26, 60m, 3 },
                    { 117, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 27, 60m, 3 },
                    { 118, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 28, 60m, 3 },
                    { 119, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 29, 60m, 3 },
                    { 120, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 30, 60m, 3 },
                    { 121, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 31, 60m, 3 },
                    { 122, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 32, 60m, 3 },
                    { 123, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 33, 60m, 3 },
                    { 124, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 34, 60m, 3 },
                    { 125, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 35, 60m, 3 },
                    { 126, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 36, 60m, 3 },
                    { 127, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 37, 60m, 3 },
                    { 128, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 38, 60m, 3 },
                    { 129, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 39, 60m, 3 },
                    { 130, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 40, 60m, 3 },
                    { 131, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 41, 60m, 3 },
                    { 132, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 42, 60m, 3 },
                    { 133, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 43, 60m, 3 },
                    { 134, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 44, 60m, 3 },
                    { 135, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 45, 60m, 3 }
                });

            migrationBuilder.InsertData(
                table: "ORDERS",
                columns: new[] { "ORDER_ID", "COMPLETED_AT", "CREATED_AT", "CUSTOMER_ID", "DELIVERY_ADDRESS_ID", "DISCOUNT_AMOUNT", "NOTES", "ORDER_TYPE", "PAYMENT_METHOD", "PAYMENT_STATUS", "QR_CODE", "SHIPPING_FEE", "STATUS", "STORE_ID", "SUBTOTAL", "TOTAL_AMOUNT" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 3, 26, 10, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 26, 9, 0, 0, 0, DateTimeKind.Utc), 2, 3, 5000m, "Giao trước 12h", "DELIVERY", "MOMO", "PAID", null, 15000m, "COMPLETED", 1, 75000m, 85000m },
                    { 4, new DateTime(2026, 3, 28, 19, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 28, 18, 0, 0, 0, DateTimeKind.Utc), 4, 5, 20000m, "VIP - miễn phí ship", "DELIVERY", "BANK_TRANSFER", "PAID", null, 0m, "COMPLETED", 2, 320000m, 300000m },
                    { 5, null, new DateTime(2026, 3, 30, 8, 0, 0, 0, DateTimeKind.Utc), 5, 6, 0m, null, "DELIVERY", "COD", "PENDING", null, 15000m, "PROCESSING", 1, 55000m, 70000m },
                    { 7, null, new DateTime(2026, 3, 29, 11, 0, 0, 0, DateTimeKind.Utc), 2, 3, 0m, "Khách hủy đơn", "DELIVERY", "MOMO", "REFUNDED", null, 15000m, "CANCELLED", 1, 42000m, 57000m }
                });

            migrationBuilder.InsertData(
                table: "ORDER_ITEMS",
                columns: new[] { "ORDER_ITEM_ID", "ITEM_DISCOUNT", "LINE_TOTAL", "LOT_ID", "ORDER_ID", "PRODUCT_ID", "QUANTITY", "UNIT_PRICE" },
                values: new object[,]
                {
                    { 1, 0m, 24000m, null, 1, 1, 2m, 12000m },
                    { 2, 0m, 10000m, null, 1, 15, 2m, 5000m },
                    { 3, 0m, 12000m, null, 1, 12, 1m, 12000m },
                    { 7, 0m, 30000m, null, 3, 41, 2m, 15000m },
                    { 8, 2000m, 5000m, null, 3, 14, 1m, 7000m },
                    { 15, 0m, 24000m, null, 6, 1, 2m, 12000m },
                    { 17, 0m, 54000m, null, 8, 42, 3m, 18000m },
                    { 18, 0m, 42000m, null, 8, 43, 3m, 14000m },
                    { 19, 0m, 36000m, null, 8, 10, 2m, 18000m },
                    { 20, 0m, 16000m, null, 8, 11, 2m, 8000m }
                });

            migrationBuilder.InsertData(
                table: "PRODUCT_LOTS",
                columns: new[] { "LOT_ID", "EXP_DATE", "IMPORT_DATE", "LOT_NUMBER", "MFG_DATE", "PRODUCT_ID", "QUANTITY", "REMAINING_QTY", "STORE_ID" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-SUA-001", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, 50m, 45m, 1 },
                    { 2, new DateTime(2026, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-SUA-002", new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, 50m, 50m, 1 },
                    { 3, new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-SC-001", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, 60m, 55m, 1 },
                    { 4, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-YAK-001", new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, 40m, 40m, 1 },
                    { 5, new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-XX-001", new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, 80m, 60m, 1 },
                    { 6, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-SW-001", new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, 20m, 18m, 1 },
                    { 7, new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-CC-001", new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, 15m, 10m, 1 },
                    { 8, new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-MILO-001", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, 40m, 35m, 2 }
                });

            migrationBuilder.InsertData(
                table: "PRODUCT_REVIEWS",
                columns: new[] { "REVIEW_ID", "COMMENT", "CREATED_AT", "PRODUCT_ID", "RATING", "USER_ID", "USER_NAME" },
                values: new object[,]
                {
                    { 1, "Coca Cola luôn ngon, uống mát lạnh!", new DateTime(2026, 3, 25, 18, 0, 0, 0, DateTimeKind.Utc), 1, 5, 1, "Nguyễn Văn An" },
                    { 2, "Mì Hảo Hảo vị chua cay rất đậm đà", new DateTime(2026, 3, 26, 12, 0, 0, 0, DateTimeKind.Utc), 15, 4, 2, "Trần Thị Bình" },
                    { 3, "Tokbokki ngon lắm, sốt cay vừa phải", new DateTime(2026, 3, 27, 14, 0, 0, 0, DateTimeKind.Utc), 29, 5, 2, "Trần Thị Bình" },
                    { 4, "Heineken chất lượng, uống rất mượt", new DateTime(2026, 3, 28, 20, 0, 0, 0, DateTimeKind.Utc), 42, 5, 4, "Phạm Minh Dũng" },
                    { 5, "Rượu vang Chile giá tốt, vị ổn", new DateTime(2026, 3, 29, 10, 0, 0, 0, DateTimeKind.Utc), 45, 4, 4, "Phạm Minh Dũng" },
                    { 6, "Cơm cuộn tạm được, hơi ít nhân", new DateTime(2026, 3, 30, 9, 0, 0, 0, DateTimeKind.Utc), 27, 3, 5, "Hoàng Thị Em" },
                    { 7, "Sữa TH True Milk thơm ngon, tươi mát", new DateTime(2026, 3, 26, 8, 0, 0, 0, DateTimeKind.Utc), 20, 5, 1, "Nguyễn Văn An" },
                    { 8, "Bút Thiên Long viết trơn, mực đều", new DateTime(2026, 3, 27, 16, 0, 0, 0, DateTimeKind.Utc), 36, 4, 3, "Lê Hoàng Cường" }
                });

            migrationBuilder.InsertData(
                table: "FLASH_SALES",
                columns: new[] { "FLASH_SALE_ID", "DISCOUNT_PCT", "END_TIME", "IS_ACTIVE", "LOT_ID", "PRODUCT_ID", "START_TIME", "STORE_ID", "TRIGGERED_BY" },
                values: new object[] { 3, 40m, new DateTime(2026, 3, 30, 23, 59, 0, 0, DateTimeKind.Utc), "Y", 7, 27, new DateTime(2026, 3, 30, 6, 0, 0, 0, DateTimeKind.Utc), 1, "EXPIRY" });

            migrationBuilder.InsertData(
                table: "ORDER_ITEMS",
                columns: new[] { "ORDER_ITEM_ID", "ITEM_DISCOUNT", "LINE_TOTAL", "LOT_ID", "ORDER_ID", "PRODUCT_ID", "QUANTITY", "UNIT_PRICE" },
                values: new object[,]
                {
                    { 4, 0m, 16000m, 1, 2, 20, 2m, 8000m },
                    { 5, 0m, 28000m, null, 2, 13, 1m, 28000m },
                    { 6, 4000m, 31000m, null, 2, 29, 1m, 35000m },
                    { 9, 0m, 250000m, null, 4, 45, 1m, 250000m },
                    { 10, 0m, 36000m, null, 4, 42, 2m, 18000m },
                    { 11, 2000m, 34000m, null, 4, 10, 2m, 18000m },
                    { 12, 0m, 20000m, 6, 5, 28, 1m, 20000m },
                    { 13, 0m, 25000m, 7, 5, 27, 1m, 25000m },
                    { 14, 1000m, 10000m, null, 5, 2, 1m, 11000m },
                    { 16, 0m, 42000m, null, 7, 33, 1m, 42000m }
                });

            migrationBuilder.InsertData(
                table: "RETURNS",
                columns: new[] { "RETURN_ID", "APPROVED_BY", "CREATED_AT", "CUSTOMER_ID", "IMAGE_URLS", "ORDER_ID", "ORDER_ITEM_ID", "QUANTITY_RETURN", "REASON", "REFUND_AMOUNT", "RESOLUTION", "RESOLVED_AT", "STATUS" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2026, 3, 25, 15, 0, 0, 0, DateTimeKind.Utc), 1, null, 1, 2, 1m, "Mì bị rách gói, không sử dụng được", 5000m, "Đổi sản phẩm mới", new DateTime(2026, 3, 25, 16, 0, 0, 0, DateTimeKind.Utc), "APPROVED" },
                    { 2, 5, new DateTime(2026, 3, 29, 10, 0, 0, 0, DateTimeKind.Utc), 4, null, 4, 11, 1m, "Snack hết hạn sử dụng", 17000m, "Hoàn tiền", new DateTime(2026, 3, 29, 11, 0, 0, 0, DateTimeKind.Utc), "APPROVED" },
                    { 3, null, new DateTime(2026, 3, 30, 9, 0, 0, 0, DateTimeKind.Utc), 2, null, 2, 6, 1m, "Tokbokki bị hỏng bao bì", null, null, null, "PENDING" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CATEGORIES_PARENT_ID",
                table: "CATEGORIES",
                column: "PARENT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_CUSTOMER_ADDRESSES_CUSTOMER_ID",
                table: "CUSTOMER_ADDRESSES",
                column: "CUSTOMER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_CUSTOMERS_EMAIL",
                table: "CUSTOMERS",
                column: "EMAIL",
                unique: true,
                filter: "\"EMAIL\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CUSTOMERS_PHONE",
                table: "CUSTOMERS",
                column: "PHONE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FLASH_SALES_IS_ACTIVE_START_TIME_END_TIME",
                table: "FLASH_SALES",
                columns: new[] { "IS_ACTIVE", "START_TIME", "END_TIME" });

            migrationBuilder.CreateIndex(
                name: "IX_FLASH_SALES_LOT_ID",
                table: "FLASH_SALES",
                column: "LOT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_FLASH_SALES_PRODUCT_ID_STORE_ID",
                table: "FLASH_SALES",
                columns: new[] { "PRODUCT_ID", "STORE_ID" });

            migrationBuilder.CreateIndex(
                name: "IX_FLASH_SALES_STORE_ID",
                table: "FLASH_SALES",
                column: "STORE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_INVENTORIES_PRODUCT_ID_STORE_ID",
                table: "INVENTORIES",
                columns: new[] { "PRODUCT_ID", "STORE_ID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_INVENTORIES_STORE_ID",
                table: "INVENTORIES",
                column: "STORE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ORDER_ITEMS_LOT_ID",
                table: "ORDER_ITEMS",
                column: "LOT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ORDER_ITEMS_ORDER_ID",
                table: "ORDER_ITEMS",
                column: "ORDER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ORDER_ITEMS_PRODUCT_ID",
                table: "ORDER_ITEMS",
                column: "PRODUCT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ORDERS_CREATED_AT",
                table: "ORDERS",
                column: "CREATED_AT",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_ORDERS_CUSTOMER_ID",
                table: "ORDERS",
                column: "CUSTOMER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ORDERS_DELIVERY_ADDRESS_ID",
                table: "ORDERS",
                column: "DELIVERY_ADDRESS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ORDERS_STORE_ID_STATUS",
                table: "ORDERS",
                columns: new[] { "STORE_ID", "STATUS" });

            migrationBuilder.CreateIndex(
                name: "IX_PRODUCT_LOTS_EXP_DATE_STORE_ID_REMAINING_QTY",
                table: "PRODUCT_LOTS",
                columns: new[] { "EXP_DATE", "STORE_ID", "REMAINING_QTY" });

            migrationBuilder.CreateIndex(
                name: "IX_PRODUCT_LOTS_PRODUCT_ID",
                table: "PRODUCT_LOTS",
                column: "PRODUCT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PRODUCT_LOTS_STORE_ID",
                table: "PRODUCT_LOTS",
                column: "STORE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PRODUCT_REVIEWS_PRODUCT_ID",
                table: "PRODUCT_REVIEWS",
                column: "PRODUCT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PRODUCTS_CATEGORY_ID",
                table: "PRODUCTS",
                column: "CATEGORY_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PRODUCTS_SKU",
                table: "PRODUCTS",
                column: "SKU",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RETURNS_APPROVED_BY",
                table: "RETURNS",
                column: "APPROVED_BY");

            migrationBuilder.CreateIndex(
                name: "IX_RETURNS_CUSTOMER_ID_STATUS",
                table: "RETURNS",
                columns: new[] { "CUSTOMER_ID", "STATUS" });

            migrationBuilder.CreateIndex(
                name: "IX_RETURNS_ORDER_ID",
                table: "RETURNS",
                column: "ORDER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_RETURNS_ORDER_ITEM_ID",
                table: "RETURNS",
                column: "ORDER_ITEM_ID");

            migrationBuilder.CreateIndex(
                name: "IX_STAFF_EMAIL",
                table: "STAFF",
                column: "EMAIL",
                unique: true,
                filter: "\"EMAIL\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_STAFF_PHONE",
                table: "STAFF",
                column: "PHONE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_STAFF_STORE_ID_ROLE",
                table: "STAFF",
                columns: new[] { "STORE_ID", "ROLE" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FLASH_SALES");

            migrationBuilder.DropTable(
                name: "INVENTORIES");

            migrationBuilder.DropTable(
                name: "PRODUCT_REVIEWS");

            migrationBuilder.DropTable(
                name: "RETURNS");

            migrationBuilder.DropTable(
                name: "ORDER_ITEMS");

            migrationBuilder.DropTable(
                name: "STAFF");

            migrationBuilder.DropTable(
                name: "ORDERS");

            migrationBuilder.DropTable(
                name: "PRODUCT_LOTS");

            migrationBuilder.DropTable(
                name: "CUSTOMER_ADDRESSES");

            migrationBuilder.DropTable(
                name: "PRODUCTS");

            migrationBuilder.DropTable(
                name: "STORES");

            migrationBuilder.DropTable(
                name: "CUSTOMERS");

            migrationBuilder.DropTable(
                name: "CATEGORIES");
        }
    }
}
