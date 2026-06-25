# Mô hình ERD Đầy Đủ – ConvenienceStore
> **13 thực thể** | Đầy đủ bản số | Chưa đưa FK vào thuộc tính

---

## Phân loại thực thể

| # | Thực thể | Loại | Mô tả |
|---|---|---|---|
| 1 | **CATEGORY** | 🟦 Hữu hình | Danh mục sản phẩm |
| 2 | **STORE** | 🟦 Hữu hình | Cửa hàng vật lý |
| 3 | **STAFF** | 🟦 Hữu hình | Nhân viên |
| 4 | **CUSTOMER** | 🟦 Hữu hình | Khách hàng |
| 5 | **PRODUCT** | 🟦 Hữu hình | Sản phẩm |
| 6 | **CUSTOMER_ADDRESS** | 🟦 Hữu hình | Địa chỉ giao hàng |
| 7 | **ORDER** | 🟧 Khái niệm | Sự kiện đặt hàng |
| 8 | **ORDER_ITEM** | 🟧 Khái niệm | Chi tiết dòng đơn hàng |
| 9 | **INVENTORY** | 🟧 Khái niệm | Trạng thái tồn kho |
| 10 | **PRODUCT_LOT** | 🟧 Khái niệm | Sự kiện nhập lô hàng |
| 11 | **FLASH_SALE** | 🟧 Khái niệm | Sự kiện khuyến mãi |
| 12 | **PRODUCT_REVIEW** | 🟧 Khái niệm | Đánh giá sản phẩm |
| 13 | **RETURN** | 🟧 Khái niệm | Sự kiện hoàn trả |

---

## Sơ đồ ERD

```mermaid
erDiagram

    %% ══════════════════════════════════════
    %%  🟦 THỰC THỂ HỮU HÌNH
    %% ══════════════════════════════════════

    CATEGORY {
        int     CategoryId      PK
        string  Name
        char    IsPerishable        "Y/N – hàng dễ hỏng"
        char    AllowReturn         "Y/N – cho phép hoàn"
    }

    STORE {
        int     StoreId         PK
        string  Name
        string  Address
        string  Phone
        decimal Lat
        decimal Lng
        string  OpenTime
        string  CloseTime
        char    IsActive            "Y/N"
    }

    STAFF {
        int     StaffId         PK
        string  FullName
        string  Phone
        string  Email
        string  PasswordHash
        string  Role                "CASHIER / MANAGER …"
        char    IsActive            "Y/N"
    }

    CUSTOMER {
        int     CustomerId      PK
        string  FullName
        string  Phone
        string  Email
        string  PasswordHash
        decimal LoyaltyPoints
        char    Gender              "M / F / O"
        date    DateOfBirth
        string  Address
        char    IsActive            "Y/N"
        date    CreatedAt
    }

    PRODUCT {
        int     ProductId       PK
        string  Sku
        string  Name
        decimal UnitPrice
        decimal CostPrice
        string  Unit
        string  Description
        string  ImageUrl
        char    IsActive            "Y/N"
    }

    CUSTOMER_ADDRESS {
        int     AddressId       PK
        string  Label               "Nhà / Công ty …"
        string  Street
        string  District
        string  City
        decimal Lat
        decimal Lng
        char    IsDefault           "Y/N"
    }

    %% ══════════════════════════════════════
    %%  🟧 THỰC THỂ KHÁI NIỆM / TRỪU TƯỢNG
    %% ══════════════════════════════════════

    ORDER {
        int     OrderId         PK
        string  OrderType           "OFFLINE / ONLINE"
        string  Status              "PENDING / DONE …"
        decimal Subtotal
        decimal ShippingFee
        decimal DiscountAmount
        decimal TotalAmount
        string  PaymentMethod
        string  PaymentStatus       "PAID / UNPAID"
        string  QrCode
        string  Notes
        date    CreatedAt
        date    CompletedAt
    }

    ORDER_ITEM {
        int     OrderItemId     PK
        decimal Quantity
        decimal UnitPrice
        decimal ItemDiscount
        decimal LineTotal
    }

    INVENTORY {
        int     InventoryId     PK
        decimal Quantity
        decimal LowStockThreshold
        date    LastUpdated
    }

    PRODUCT_LOT {
        int     LotId           PK
        string  LotNumber
        date    MfgDate
        date    ExpDate
        decimal Quantity
        decimal RemainingQty
        date    ImportDate
    }

    FLASH_SALE {
        int     FlashSaleId     PK
        decimal DiscountPct
        date    StartTime
        date    EndTime
        string  TriggeredBy         "MANUAL / AUTO"
        char    IsActive            "Y/N"
    }

    PRODUCT_REVIEW {
        int     ReviewId        PK
        string  UserName
        int     Rating              "1 – 5"
        string  Comment
        date    CreatedAt
    }

    RETURN {
        int     ReturnId        PK
        string  Reason
        string  ImageUrls
        decimal QuantityReturn
        string  Status              "PENDING / APPROVED …"
        string  Resolution
        decimal RefundAmount
        date    CreatedAt
        date    ResolvedAt
    }

    %% ══════════════════════════════════════
    %%  QUAN HỆ & BẢN SỐ
    %% ══════════════════════════════════════

    %% --- Danh mục tự tham chiếu ---
    CATEGORY    ||--o{     CATEGORY        : "chứa danh mục con (0..N)"

    %% --- Danh mục → Sản phẩm ---
    CATEGORY    ||--|{     PRODUCT         : "phân loại (1..N)"

    %% --- Cửa hàng ---
    STORE       ||--o{     STAFF           : "có nhân viên (0..N)"
    STORE       ||--o{     ORDER           : "xử lý đơn (0..N)"
    STORE       ||--o{     INVENTORY       : "quản lý tồn kho (0..N)"
    STORE       ||--o{     PRODUCT_LOT     : "nhập lô hàng (0..N)"
    STORE       ||--o{     FLASH_SALE      : "tổ chức KM (0..N)"

    %% --- Khách hàng ---
    CUSTOMER    ||--o{     CUSTOMER_ADDRESS : "có địa chỉ (0..N)"
    CUSTOMER    ||--o{     ORDER            : "đặt hàng (0..N)"
    CUSTOMER    ||--o{     PRODUCT_REVIEW   : "đánh giá (0..N)"
    CUSTOMER    ||--o{     RETURN           : "yêu cầu hoàn (0..N)"

    %% --- Địa chỉ → Đơn hàng (giao hàng) ---
    CUSTOMER_ADDRESS |o--o{ ORDER           : "giao đến (0..N)"

    %% --- Sản phẩm ---
    PRODUCT     ||--o{     INVENTORY        : "tồn kho tại (0..N)"
    PRODUCT     ||--o{     PRODUCT_LOT      : "nhập theo lô (0..N)"
    PRODUCT     ||--|{     ORDER_ITEM       : "xuất hiện trong (1..N)"
    PRODUCT     ||--o{     FLASH_SALE       : "được giảm giá (0..N)"
    PRODUCT     ||--o{     PRODUCT_REVIEW   : "được đánh giá (0..N)"

    %% --- Đơn hàng ---
    ORDER       ||--|{     ORDER_ITEM       : "gồm các dòng (1..N)"
    ORDER       ||--o{     RETURN           : "có yêu cầu hoàn (0..N)"

    %% --- Chi tiết đơn hàng ---
    ORDER_ITEM  ||--o{     RETURN           : "bị hoàn trả (0..N)"
    ORDER_ITEM  }o--o|     PRODUCT_LOT      : "xuất từ lô (0..1)"

    %% --- Lô hàng → Flash Sale ---
    PRODUCT_LOT |o--o{     FLASH_SALE       : "kích hoạt KM (0..N)"

    %% --- Nhân viên phê duyệt hoàn trả ---
    STAFF       |o--o{     RETURN           : "phê duyệt (0..N)"
```

---

## Diễn giải bản số chi tiết

### 🟦 Nhóm quan hệ – Thực thể hữu hình

| Quan hệ | Bản số | Ghi chú |
|---|---|---|
| CATEGORY → CATEGORY | `1 : 0..N` | Danh mục cha chứa 0 hoặc nhiều danh mục con |
| CATEGORY → PRODUCT | `1 : 1..N` | Mỗi danh mục có ít nhất 1 sản phẩm |
| STORE → STAFF | `1 : 0..N` | Cửa hàng có thể chưa có nhân viên nào |
| CUSTOMER → CUSTOMER_ADDRESS | `1 : 0..N` | Khách hàng lưu 0 hoặc nhiều địa chỉ |

### 🟧 Nhóm quan hệ – Thực thể khái niệm

| Quan hệ | Bản số | Ghi chú |
|---|---|---|
| CUSTOMER → ORDER | `1 : 0..N` | Có thể chưa đặt đơn nào (khách vãng lai) |
| CUSTOMER_ADDRESS → ORDER | `0..1 : 0..N` | Địa chỉ tùy chọn (đơn offline không cần) |
| STORE → ORDER | `1 : 0..N` | Cửa hàng xử lý 0 hoặc nhiều đơn |
| ORDER → ORDER_ITEM | `1 : 1..N` | Mỗi đơn bắt buộc có ít nhất 1 dòng sản phẩm |
| PRODUCT → ORDER_ITEM | `1 : 1..N` | Sản phẩm xuất hiện trong 1 hoặc nhiều dòng |
| ORDER_ITEM → PRODUCT_LOT | `0..N : 0..1` | Dòng hàng có thể gắn với 1 lô cụ thể |
| ORDER → RETURN | `1 : 0..N` | Một đơn có thể có 0 hoặc nhiều yêu cầu hoàn |
| ORDER_ITEM → RETURN | `1 : 0..N` | Một dòng có thể bị hoàn trả 0 hoặc nhiều lần |
| PRODUCT → FLASH_SALE | `1 : 0..N` | Sản phẩm có 0 hoặc nhiều đợt flash sale |
| PRODUCT_LOT → FLASH_SALE | `0..1 : 0..N` | Lô hàng tùy chọn kích hoạt flash sale |
| STORE → INVENTORY | `1 : 0..N` | Mỗi cửa hàng quản lý tồn kho riêng |
| PRODUCT → INVENTORY | `1 : 0..N` | Sản phẩm có tồn kho tại 0 hoặc nhiều cửa hàng |
| STAFF → RETURN | `0..1 : 0..N` | Nhân viên tùy chọn phê duyệt yêu cầu hoàn |
| CUSTOMER → PRODUCT_REVIEW | `1 : 0..N` | Khách hàng viết 0 hoặc nhiều đánh giá |
| PRODUCT → PRODUCT_REVIEW | `1 : 0..N` | Sản phẩm nhận 0 hoặc nhiều đánh giá |
