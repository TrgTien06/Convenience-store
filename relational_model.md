# Mô hình Quan hệ – ConvenienceStore
> Chuyển từ ERD sang Lược đồ Quan hệ. **PK** = gạch chân | *FK* = in nghiêng | `?` = nullable

---

## Quy tắc chuyển đổi áp dụng

| Loại quan hệ | Quy tắc đặt FK |
|---|---|
| **1 : N** | FK đặt ở phía **N** (bảng con), trỏ về PK bảng cha |
| **1 : N (nullable)** | FK đặt phía N, cho phép NULL (khách vãng lai, địa chỉ tùy chọn) |
| **N : M** | Tạo **bảng trung gian** chứa 2 FK làm khóa ghép |
| **Tự tham chiếu 1:N** | FK trỏ về chính bảng đó (ParentId → CategoryId) |

---

## 🟦 Thực thể hữu hình

---

### 1. CATEGORY
```
CATEGORY (
    CategoryId   INT          NOT NULL,   ← PK
    Name         VARCHAR(100) NOT NULL,
    IsPerishable CHAR(1)      NOT NULL DEFAULT 'N',
    AllowReturn  CHAR(1)      NOT NULL DEFAULT 'Y',
    ParentId     INT          NULL,       ← FK → CATEGORY(CategoryId)  [tự tham chiếu]

    CONSTRAINT PK_CATEGORY PRIMARY KEY (CategoryId),
    CONSTRAINT FK_CATEGORY_PARENT FOREIGN KEY (ParentId) REFERENCES CATEGORY(CategoryId)
)
```
> **Ghi chú:** `ParentId = NULL` → danh mục gốc (root). Cho phép cấu trúc cây đa cấp.

---

### 2. STORE
```
STORE (
    StoreId    INT          NOT NULL,   ← PK
    Name       VARCHAR(100) NOT NULL,
    Address    VARCHAR(255) NOT NULL,
    Phone      VARCHAR(20)  NULL,
    Lat        DECIMAL(9,6) NULL,
    Lng        DECIMAL(9,6) NULL,
    OpenTime   VARCHAR(5)   NULL,
    CloseTime  VARCHAR(5)   NULL,
    IsActive   CHAR(1)      NOT NULL DEFAULT 'Y',

    CONSTRAINT PK_STORE PRIMARY KEY (StoreId)
)
```

---

### 3. STAFF
```
STAFF (
    StaffId      INT          NOT NULL,   ← PK
    FullName     VARCHAR(100) NOT NULL,
    Phone        VARCHAR(20)  NOT NULL,
    Email        VARCHAR(100) NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    Role         VARCHAR(20)  NOT NULL DEFAULT 'CASHIER',
    IsActive     CHAR(1)      NOT NULL DEFAULT 'Y',
    StoreId      INT          NULL,       ← FK → STORE(StoreId)

    CONSTRAINT PK_STAFF PRIMARY KEY (StaffId),
    CONSTRAINT FK_STAFF_STORE FOREIGN KEY (StoreId) REFERENCES STORE(StoreId)
)
```
> **Ghi chú:** `StoreId = NULL` → nhân viên chưa được phân công cửa hàng.

---

### 4. CUSTOMER
```
CUSTOMER (
    CustomerId   INT          NOT NULL,   ← PK
    FullName     VARCHAR(100) NOT NULL,
    Phone        VARCHAR(20)  NOT NULL,
    Email        VARCHAR(100) NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    LoyaltyPoints DECIMAL(10,2) NOT NULL DEFAULT 0,
    Gender       CHAR(1)      NULL,
    DateOfBirth  DATE         NULL,
    Address      VARCHAR(255) NULL,
    IsActive     CHAR(1)      NOT NULL DEFAULT 'Y',
    CreatedAt    TIMESTAMP    NOT NULL,

    CONSTRAINT PK_CUSTOMER PRIMARY KEY (CustomerId)
)
```

---

### 5. PRODUCT
```
PRODUCT (
    ProductId   INT            NOT NULL,   ← PK
    Sku         VARCHAR(50)    NOT NULL UNIQUE,
    Name        VARCHAR(200)   NOT NULL,
    UnitPrice   DECIMAL(12,2)  NOT NULL,
    CostPrice   DECIMAL(12,2)  NULL,
    Unit        VARCHAR(20)    NULL,
    Description CLOB           NULL,
    ImageUrl    VARCHAR(500)   NULL,
    IsActive    CHAR(1)        NOT NULL DEFAULT 'Y',
    CategoryId  INT            NOT NULL,   ← FK → CATEGORY(CategoryId)

    CONSTRAINT PK_PRODUCT PRIMARY KEY (ProductId),
    CONSTRAINT FK_PRODUCT_CATEGORY FOREIGN KEY (CategoryId) REFERENCES CATEGORY(CategoryId)
)
```

---

### 6. CUSTOMER_ADDRESS
```
CUSTOMER_ADDRESS (
    AddressId  INT          NOT NULL,   ← PK
    Label      VARCHAR(50)  NULL,
    Street     VARCHAR(255) NOT NULL,
    District   VARCHAR(100) NOT NULL,
    City       VARCHAR(100) NOT NULL,
    Lat        DECIMAL(9,6) NULL,
    Lng        DECIMAL(9,6) NULL,
    IsDefault  CHAR(1)      NOT NULL DEFAULT 'N',
    CustomerId INT          NOT NULL,   ← FK → CUSTOMER(CustomerId)

    CONSTRAINT PK_CUSTOMER_ADDRESS PRIMARY KEY (AddressId),
    CONSTRAINT FK_CADDR_CUSTOMER FOREIGN KEY (CustomerId) REFERENCES CUSTOMER(CustomerId)
)
```

---

## 🟧 Thực thể khái niệm / trừu tượng

---

### 7. ORDER
```
ORDER (
    OrderId           INT           NOT NULL,   ← PK
    OrderType         VARCHAR(10)   NOT NULL DEFAULT 'OFFLINE',
    Status            VARCHAR(20)   NOT NULL DEFAULT 'PENDING',
    Subtotal          DECIMAL(12,2) NOT NULL,
    ShippingFee       DECIMAL(10,2) NOT NULL DEFAULT 0,
    DiscountAmount    DECIMAL(10,2) NOT NULL DEFAULT 0,
    TotalAmount       DECIMAL(12,2) NOT NULL,
    PaymentMethod     VARCHAR(30)   NULL,
    PaymentStatus     VARCHAR(20)   NOT NULL DEFAULT 'UNPAID',
    QrCode            VARCHAR(200)  NULL,
    Notes             VARCHAR(500)  NULL,
    CreatedAt         TIMESTAMP     NOT NULL,
    CompletedAt       TIMESTAMP     NULL,
    CustomerId        INT           NULL,       ← FK → CUSTOMER(CustomerId)    [khách vãng lai = NULL]
    StoreId           INT           NOT NULL,   ← FK → STORE(StoreId)
    DeliveryAddressId INT           NULL,       ← FK → CUSTOMER_ADDRESS(AddressId) [đơn offline = NULL]

    CONSTRAINT PK_ORDER PRIMARY KEY (OrderId),
    CONSTRAINT FK_ORDER_CUSTOMER  FOREIGN KEY (CustomerId)        REFERENCES CUSTOMER(CustomerId),
    CONSTRAINT FK_ORDER_STORE     FOREIGN KEY (StoreId)           REFERENCES STORE(StoreId),
    CONSTRAINT FK_ORDER_ADDR      FOREIGN KEY (DeliveryAddressId) REFERENCES CUSTOMER_ADDRESS(AddressId)
)
```

---

### 8. ORDER_ITEM
```
ORDER_ITEM (
    OrderItemId  INT           NOT NULL,   ← PK
    Quantity     DECIMAL(10,2) NOT NULL,
    UnitPrice    DECIMAL(12,2) NOT NULL,
    ItemDiscount DECIMAL(10,2) NOT NULL DEFAULT 0,
    LineTotal    DECIMAL(12,2) NOT NULL,
    OrderId      INT           NOT NULL,   ← FK → ORDER(OrderId)
    ProductId    INT           NOT NULL,   ← FK → PRODUCT(ProductId)
    LotId        INT           NULL,       ← FK → PRODUCT_LOT(LotId)  [tuỳ chọn]

    CONSTRAINT PK_ORDER_ITEM   PRIMARY KEY (OrderItemId),
    CONSTRAINT FK_OI_ORDER     FOREIGN KEY (OrderId)   REFERENCES ORDER(OrderId),
    CONSTRAINT FK_OI_PRODUCT   FOREIGN KEY (ProductId) REFERENCES PRODUCT(ProductId),
    CONSTRAINT FK_OI_LOT       FOREIGN KEY (LotId)     REFERENCES PRODUCT_LOT(LotId)
)
```

---

### 9. INVENTORY
```
INVENTORY (
    InventoryId       INT           NOT NULL,   ← PK
    Quantity          DECIMAL(10,2) NOT NULL DEFAULT 0,
    LowStockThreshold DECIMAL(10,2) NOT NULL DEFAULT 5,
    LastUpdated       TIMESTAMP     NOT NULL,
    ProductId         INT           NOT NULL,   ← FK → PRODUCT(ProductId)
    StoreId           INT           NOT NULL,   ← FK → STORE(StoreId)

    CONSTRAINT PK_INVENTORY      PRIMARY KEY (InventoryId),
    CONSTRAINT FK_INV_PRODUCT    FOREIGN KEY (ProductId) REFERENCES PRODUCT(ProductId),
    CONSTRAINT FK_INV_STORE      FOREIGN KEY (StoreId)   REFERENCES STORE(StoreId),
    CONSTRAINT UQ_INV_PROD_STORE UNIQUE (ProductId, StoreId)   -- Mỗi sp chỉ có 1 bản ghi tồn kho/cửa hàng
)
```

---

### 10. PRODUCT_LOT
```
PRODUCT_LOT (
    LotId        INT           NOT NULL,   ← PK
    LotNumber    VARCHAR(50)   NOT NULL,
    MfgDate      DATE          NULL,
    ExpDate      DATE          NOT NULL,
    Quantity     DECIMAL(10,2) NOT NULL,
    RemainingQty DECIMAL(10,2) NOT NULL,
    ImportDate   DATE          NOT NULL,
    ProductId    INT           NOT NULL,   ← FK → PRODUCT(ProductId)
    StoreId      INT           NOT NULL,   ← FK → STORE(StoreId)

    CONSTRAINT PK_PRODUCT_LOT PRIMARY KEY (LotId),
    CONSTRAINT FK_LOT_PRODUCT  FOREIGN KEY (ProductId) REFERENCES PRODUCT(ProductId),
    CONSTRAINT FK_LOT_STORE    FOREIGN KEY (StoreId)   REFERENCES STORE(StoreId)
)
```

---

### 11. FLASH_SALE
```
FLASH_SALE (
    FlashSaleId INT           NOT NULL,   ← PK
    DiscountPct DECIMAL(5,2)  NOT NULL,
    StartTime   TIMESTAMP     NOT NULL,
    EndTime     TIMESTAMP     NOT NULL,
    TriggeredBy VARCHAR(20)   NOT NULL DEFAULT 'MANUAL',
    IsActive    CHAR(1)       NOT NULL DEFAULT 'Y',
    ProductId   INT           NOT NULL,   ← FK → PRODUCT(ProductId)
    StoreId     INT           NOT NULL,   ← FK → STORE(StoreId)
    LotId       INT           NULL,       ← FK → PRODUCT_LOT(LotId)  [tuỳ chọn, AUTO trigger]

    CONSTRAINT PK_FLASH_SALE  PRIMARY KEY (FlashSaleId),
    CONSTRAINT FK_FS_PRODUCT  FOREIGN KEY (ProductId) REFERENCES PRODUCT(ProductId),
    CONSTRAINT FK_FS_STORE    FOREIGN KEY (StoreId)   REFERENCES STORE(StoreId),
    CONSTRAINT FK_FS_LOT      FOREIGN KEY (LotId)     REFERENCES PRODUCT_LOT(LotId)
)
```

---

### 12. PRODUCT_REVIEW
```
PRODUCT_REVIEW (
    ReviewId   INT          NOT NULL,   ← PK
    UserName   VARCHAR(100) NOT NULL,
    Rating     INT          NOT NULL,   -- CHECK (Rating BETWEEN 1 AND 5)
    Comment    VARCHAR(500) NOT NULL,
    CreatedAt  TIMESTAMP    NOT NULL,
    ProductId  INT          NOT NULL,   ← FK → PRODUCT(ProductId)
    UserId     INT          NOT NULL,   ← FK → CUSTOMER(CustomerId)

    CONSTRAINT PK_PRODUCT_REVIEW PRIMARY KEY (ReviewId),
    CONSTRAINT FK_PR_PRODUCT     FOREIGN KEY (ProductId) REFERENCES PRODUCT(ProductId),
    CONSTRAINT FK_PR_CUSTOMER    FOREIGN KEY (UserId)     REFERENCES CUSTOMER(CustomerId),
    CONSTRAINT CHK_RATING        CHECK (Rating BETWEEN 1 AND 5)
)
```

---

### 13. RETURN
```
RETURN (
    ReturnId       INT           NOT NULL,   ← PK
    Reason         VARCHAR(500)  NOT NULL,
    ImageUrls      CLOB          NULL,
    QuantityReturn DECIMAL(10,2) NOT NULL,
    Status         VARCHAR(20)   NOT NULL DEFAULT 'PENDING',
    Resolution     VARCHAR(500)  NULL,
    RefundAmount   DECIMAL(12,2) NULL,
    CreatedAt      TIMESTAMP     NOT NULL,
    ResolvedAt     TIMESTAMP     NULL,
    OrderId        INT           NOT NULL,   ← FK → ORDER(OrderId)
    OrderItemId    INT           NOT NULL,   ← FK → ORDER_ITEM(OrderItemId)
    CustomerId     INT           NOT NULL,   ← FK → CUSTOMER(CustomerId)
    ApprovedBy     INT           NULL,       ← FK → STAFF(StaffId)  [NULL = chưa phê duyệt]

    CONSTRAINT PK_RETURN         PRIMARY KEY (ReturnId),
    CONSTRAINT FK_RET_ORDER      FOREIGN KEY (OrderId)     REFERENCES ORDER(OrderId),
    CONSTRAINT FK_RET_ORDER_ITEM FOREIGN KEY (OrderItemId) REFERENCES ORDER_ITEM(OrderItemId),
    CONSTRAINT FK_RET_CUSTOMER   FOREIGN KEY (CustomerId)  REFERENCES CUSTOMER(CustomerId),
    CONSTRAINT FK_RET_STAFF      FOREIGN KEY (ApprovedBy)  REFERENCES STAFF(StaffId)
)
```

---

## Tổng hợp tất cả khóa ngoại (FK)

| Bảng | Foreign Key | Trỏ đến | Nullable? |
|---|---|---|---|
| CATEGORY | ParentId | CATEGORY(CategoryId) | ✅ NULL = gốc |
| STAFF | StoreId | STORE(StoreId) | ✅ NULL = chưa phân công |
| PRODUCT | CategoryId | CATEGORY(CategoryId) | ❌ bắt buộc |
| CUSTOMER_ADDRESS | CustomerId | CUSTOMER(CustomerId) | ❌ bắt buộc |
| ORDER | CustomerId | CUSTOMER(CustomerId) | ✅ NULL = vãng lai |
| ORDER | StoreId | STORE(StoreId) | ❌ bắt buộc |
| ORDER | DeliveryAddressId | CUSTOMER_ADDRESS(AddressId) | ✅ NULL = offline |
| ORDER_ITEM | OrderId | ORDER(OrderId) | ❌ bắt buộc |
| ORDER_ITEM | ProductId | PRODUCT(ProductId) | ❌ bắt buộc |
| ORDER_ITEM | LotId | PRODUCT_LOT(LotId) | ✅ tùy chọn |
| INVENTORY | ProductId | PRODUCT(ProductId) | ❌ bắt buộc |
| INVENTORY | StoreId | STORE(StoreId) | ❌ bắt buộc |
| PRODUCT_LOT | ProductId | PRODUCT(ProductId) | ❌ bắt buộc |
| PRODUCT_LOT | StoreId | STORE(StoreId) | ❌ bắt buộc |
| FLASH_SALE | ProductId | PRODUCT(ProductId) | ❌ bắt buộc |
| FLASH_SALE | StoreId | STORE(StoreId) | ❌ bắt buộc |
| FLASH_SALE | LotId | PRODUCT_LOT(LotId) | ✅ NULL = kích hoạt thủ công |
| PRODUCT_REVIEW | ProductId | PRODUCT(ProductId) | ❌ bắt buộc |
| PRODUCT_REVIEW | UserId | CUSTOMER(CustomerId) | ❌ bắt buộc |
| RETURN | OrderId | ORDER(OrderId) | ❌ bắt buộc |
| RETURN | OrderItemId | ORDER_ITEM(OrderItemId) | ❌ bắt buộc |
| RETURN | CustomerId | CUSTOMER(CustomerId) | ❌ bắt buộc |
| RETURN | ApprovedBy | STAFF(StaffId) | ✅ NULL = chưa phê duyệt |

---

## Thứ tự tạo bảng (tránh lỗi FK chưa tồn tại)

```
1. CATEGORY          (tự tham chiếu – tạo bảng trước, thêm FK sau)
2. STORE
3. CUSTOMER
4. STAFF             (FK → STORE)
5. PRODUCT           (FK → CATEGORY)
6. CUSTOMER_ADDRESS  (FK → CUSTOMER)
7. INVENTORY         (FK → PRODUCT, STORE)
8. PRODUCT_LOT       (FK → PRODUCT, STORE)
9. FLASH_SALE        (FK → PRODUCT, STORE, PRODUCT_LOT)
10. PRODUCT_REVIEW   (FK → PRODUCT, CUSTOMER)
11. ORDER            (FK → CUSTOMER, STORE, CUSTOMER_ADDRESS)
12. ORDER_ITEM       (FK → ORDER, PRODUCT, PRODUCT_LOT)
13. RETURN           (FK → ORDER, ORDER_ITEM, CUSTOMER, STAFF)
```
