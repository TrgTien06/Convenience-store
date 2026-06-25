-- ===== VIEW 1: Tổng quan sản phẩm + danh mục + tồn kho =====
CREATE OR REPLACE VIEW V_PRODUCT_OVERVIEW AS
SELECT p."PRODUCT_ID",
    p."SKU",
    p."NAME" AS PRODUCT_NAME,
    c."NAME" AS CATEGORY_NAME,
    p."UNIT_PRICE",
    p."COST_PRICE",
    (p."UNIT_PRICE" - p."COST_PRICE") AS PROFIT_PER_UNIT,
    p."UNIT",
    p."IS_ACTIVE",
    NVL(SUM(i."QUANTITY"), 0) AS TOTAL_STOCK,
    CASE
        WHEN NVL(SUM(i."QUANTITY"), 0) = 0 THEN 'HET_HANG'
        WHEN NVL(SUM(i."QUANTITY"), 0) <= 30 THEN 'SAP_HET'
        ELSE 'CON_HANG'
    END AS STOCK_STATUS
FROM "PRODUCTS" p
    LEFT JOIN "CATEGORIES" c ON p."CATEGORY_ID" = c."CATEGORY_ID"
    LEFT JOIN "INVENTORIES" i ON p."PRODUCT_ID" = i."PRODUCT_ID"
GROUP BY p."PRODUCT_ID",
    p."SKU",
    p."NAME",
    c."NAME",
    p."UNIT_PRICE",
    p."COST_PRICE",
    p."UNIT",
    p."IS_ACTIVE";
-- ===== VIEW 2: Thống kê đơn hàng theo khách hàng =====
CREATE OR REPLACE VIEW V_CUSTOMER_ORDER_STATS AS
SELECT c."CUSTOMER_ID",
    c."FULL_NAME",
    c."PHONE",
    c."EMAIL",
    c."LOYALTY_POINTS",
    COUNT(o."ORDER_ID") AS TOTAL_ORDERS,
    NVL(
        SUM(
            CASE
                WHEN o."STATUS" = 'COMPLETED' THEN 1
                ELSE 0
            END
        ),
        0
    ) AS COMPLETED_ORDERS,
    NVL(
        SUM(
            CASE
                WHEN o."STATUS" = 'CANCELLED' THEN 1
                ELSE 0
            END
        ),
        0
    ) AS CANCELLED_ORDERS,
    NVL(
        SUM(
            CASE
                WHEN o."STATUS" = 'COMPLETED' THEN o."TOTAL_AMOUNT"
                ELSE 0
            END
        ),
        0
    ) AS TOTAL_SPENT,
    CASE
        WHEN NVL(
            SUM(
                CASE
                    WHEN o."STATUS" = 'COMPLETED' THEN o."TOTAL_AMOUNT"
                    ELSE 0
                END
            ),
            0
        ) >= 500000 THEN 'VIP'
        WHEN NVL(
            SUM(
                CASE
                    WHEN o."STATUS" = 'COMPLETED' THEN o."TOTAL_AMOUNT"
                    ELSE 0
                END
            ),
            0
        ) >= 200000 THEN 'GOLD'
        WHEN NVL(
            SUM(
                CASE
                    WHEN o."STATUS" = 'COMPLETED' THEN o."TOTAL_AMOUNT"
                    ELSE 0
                END
            ),
            0
        ) >= 50000 THEN 'SILVER'
        ELSE 'BRONZE'
    END AS CUSTOMER_TIER
FROM "CUSTOMERS" c
    LEFT JOIN "ORDERS" o ON c."CUSTOMER_ID" = o."CUSTOMER_ID"
GROUP BY c."CUSTOMER_ID",
    c."FULL_NAME",
    c."PHONE",
    c."EMAIL",
    c."LOYALTY_POINTS";
-- ===== VIEW 3: Doanh thu theo cửa hàng (dùng ROWNUM) =====
CREATE OR REPLACE VIEW V_STORE_REVENUE_RANKING AS
SELECT ROWNUM AS RANK_NO,
    t.*
FROM (
        SELECT s."STORE_ID",
            s."NAME" AS STORE_NAME,
            s."ADDRESS",
            COUNT(o."ORDER_ID") AS TOTAL_ORDERS,
            NVL(SUM(o."TOTAL_AMOUNT"), 0) AS TOTAL_REVENUE,
            NVL(SUM(o."DISCOUNT_AMOUNT"), 0) AS TOTAL_DISCOUNT,
            NVL(AVG(o."TOTAL_AMOUNT"), 0) AS AVG_ORDER_VALUE
        FROM "STORES" s
            LEFT JOIN "ORDERS" o ON s."STORE_ID" = o."STORE_ID"
            AND o."STATUS" = 'COMPLETED'
        GROUP BY s."STORE_ID",
            s."NAME",
            s."ADDRESS"
        ORDER BY NVL(SUM(o."TOTAL_AMOUNT"), 0) DESC
    ) t;
-- ===== VIEW 4: Sản phẩm sắp hết hạn =====
CREATE OR REPLACE VIEW V_EXPIRING_PRODUCTS AS
SELECT pl."LOT_ID",
    pl."LOT_NUMBER",
    p."NAME" AS PRODUCT_NAME,
    s."NAME" AS STORE_NAME,
    pl."EXP_DATE",
    pl."REMAINING_QTY",
    ROUND(
        CAST(pl."EXP_DATE" AS DATE) - CAST(SYSDATE AS DATE)
    ) AS DAYS_UNTIL_EXPIRY,
    CASE
        WHEN CAST(pl."EXP_DATE" AS DATE) <= CAST(SYSDATE AS DATE) THEN 'DA_HET_HAN'
        WHEN ROUND(
            CAST(pl."EXP_DATE" AS DATE) - CAST(SYSDATE AS DATE)
        ) <= 3 THEN 'SAP_HET_HAN'
        WHEN ROUND(
            CAST(pl."EXP_DATE" AS DATE) - CAST(SYSDATE AS DATE)
        ) <= 7 THEN 'CAN_CANH_BAO'
        ELSE 'CON_HAN'
    END AS EXPIRY_STATUS
FROM "PRODUCT_LOTS" pl
    JOIN "PRODUCTS" p ON pl."PRODUCT_ID" = p."PRODUCT_ID"
    JOIN "STORES" s ON pl."STORE_ID" = s."STORE_ID"
WHERE pl."REMAINING_QTY" > 0
ORDER BY pl."EXP_DATE" ASC;
-- ===== SEQUENCE cho mã đơn hàng tùy chỉnh =====
CREATE SEQUENCE SEQ_ORDER_CODE START WITH 1000 INCREMENT BY 1 NOCACHE NOCYCLE;
-- ===== SEQUENCE cho mã khuyến mãi =====
CREATE SEQUENCE SEQ_PROMOTION_CODE START WITH 1 INCREMENT BY 1 NOCACHE NOCYCLE;
-- ===== SEQUENCE cho log hoạt động =====
CREATE SEQUENCE SEQ_ACTIVITY_LOG START WITH 1 INCREMENT BY 1 NOCACHE NOCYCLE;
-- ===== FUNCTION 1: Tính tổng doanh thu theo khoảng thời gian =====
CREATE OR REPLACE FUNCTION FN_GET_REVENUE(
        p_store_id IN NUMBER,
        p_from_date IN DATE,
        p_to_date IN DATE
    ) RETURN NUMBER IS v_revenue NUMBER := 0;
BEGIN
SELECT NVL(SUM("TOTAL_AMOUNT"), 0) INTO v_revenue
FROM "ORDERS"
WHERE "STORE_ID" = p_store_id
    AND "STATUS" = 'COMPLETED'
    AND "CREATED_AT" >= p_from_date
    AND "CREATED_AT" <= p_to_date;
RETURN v_revenue;
END;
/ -- ===== FUNCTION 2: Tính điểm loyalty cho đơn hàng =====
CREATE OR REPLACE FUNCTION FN_CALCULATE_LOYALTY_POINTS(p_total_amount IN NUMBER) RETURN NUMBER IS v_points NUMBER := 0;
BEGIN -- Cứ 10.000đ = 1 điểm, VIP (>500k) được x2
v_points := FLOOR(p_total_amount / 10000);
IF p_total_amount >= 500000 THEN v_points := v_points * 2;
ELSIF p_total_amount >= 200000 THEN v_points := FLOOR(v_points * 1.5);
END IF;
RETURN v_points;
END;
/ -- ===== FUNCTION 3: Kiểm tra sản phẩm còn đủ tồn kho không =====
CREATE OR REPLACE FUNCTION FN_CHECK_STOCK(
        p_product_id IN NUMBER,
        p_store_id IN NUMBER,
        p_quantity IN NUMBER
    ) RETURN VARCHAR2 IS v_current_qty NUMBER := 0;
BEGIN
SELECT NVL("QUANTITY", 0) INTO v_current_qty
FROM "INVENTORIES"
WHERE "PRODUCT_ID" = p_product_id
    AND "STORE_ID" = p_store_id;
IF v_current_qty >= p_quantity THEN RETURN 'Y';
ELSE RETURN 'N';
END IF;
EXCEPTION
WHEN NO_DATA_FOUND THEN RETURN 'N';
END;
/ -- ===== FUNCTION 4: Tạo mã đơn hàng (dùng SEQUENCE) =====
CREATE OR REPLACE FUNCTION FN_GENERATE_ORDER_CODE(p_store_id IN NUMBER) RETURN VARCHAR2 IS v_code VARCHAR2(20);
BEGIN v_code := 'ORD-' || TO_CHAR(p_store_id) || '-' || TO_CHAR(SEQ_ORDER_CODE.NEXTVAL, 'FM0000');
RETURN v_code;
END;
/ -- ===== PROCEDURE 1: Đặt hàng (trừ tồn kho + cộng loyalty) =====
CREATE OR REPLACE PROCEDURE SP_PLACE_ORDER(
        p_order_id IN NUMBER,
        p_result OUT VARCHAR2
    ) IS v_customer_id NUMBER;
v_store_id NUMBER;
v_total_amount NUMBER;
v_points NUMBER;
v_product_id NUMBER;
v_quantity NUMBER;
v_current_stock NUMBER;
CURSOR cur_items IS
SELECT "PRODUCT_ID",
    "QUANTITY"
FROM "ORDER_ITEMS"
WHERE "ORDER_ID" = p_order_id;
BEGIN -- Lấy thông tin đơn hàng
SELECT "CUSTOMER_ID",
    "STORE_ID",
    "TOTAL_AMOUNT" INTO v_customer_id,
    v_store_id,
    v_total_amount
FROM "ORDERS"
WHERE "ORDER_ID" = p_order_id;
-- Kiểm tra và trừ tồn kho từng sản phẩm
FOR item IN cur_items LOOP
SELECT NVL("QUANTITY", 0) INTO v_current_stock
FROM "INVENTORIES"
WHERE "PRODUCT_ID" = item."PRODUCT_ID"
    AND "STORE_ID" = v_store_id;
IF v_current_stock < item."QUANTITY" THEN p_result := 'LOI: San pham ID ' || item."PRODUCT_ID" || ' khong du ton kho';
ROLLBACK;
RETURN;
END IF;
UPDATE "INVENTORIES"
SET "QUANTITY" = "QUANTITY" - item."QUANTITY",
    "LAST_UPDATED" = SYSDATE
WHERE "PRODUCT_ID" = item."PRODUCT_ID"
    AND "STORE_ID" = v_store_id;
END LOOP;
-- Cập nhật trạng thái đơn hàng
UPDATE "ORDERS"
SET "STATUS" = 'COMPLETED',
    "PAYMENT_STATUS" = 'PAID',
    "COMPLETED_AT" = SYSDATE
WHERE "ORDER_ID" = p_order_id;
-- Cộng điểm loyalty
IF v_customer_id IS NOT NULL THEN v_points := FN_CALCULATE_LOYALTY_POINTS(v_total_amount);
UPDATE "CUSTOMERS"
SET "LOYALTY_POINTS" = "LOYALTY_POINTS" + v_points
WHERE "CUSTOMER_ID" = v_customer_id;
END IF;
COMMIT;
p_result := 'THANH_CONG: Don hang ' || p_order_id || ' da hoan thanh. Cong ' || v_points || ' diem.';
EXCEPTION
WHEN OTHERS THEN ROLLBACK;
p_result := 'LOI: ' || SQLERRM;
END;
/ -- ===== PROCEDURE 2: Báo cáo doanh thu theo ngày (dùng ROWNUM) =====
CREATE OR REPLACE PROCEDURE SP_DAILY_REVENUE_REPORT(
        p_store_id IN NUMBER,
        p_date IN DATE,
        p_cursor OUT SYS_REFCURSOR
    ) IS BEGIN OPEN p_cursor FOR
SELECT ROWNUM AS STT,
    p."NAME" AS PRODUCT_NAME,
    SUM(oi."QUANTITY") AS TOTAL_QTY_SOLD,
    SUM(oi."LINE_TOTAL") AS TOTAL_REVENUE,
    SUM(oi."QUANTITY" * p."COST_PRICE") AS TOTAL_COST,
    SUM(oi."LINE_TOTAL") - SUM(oi."QUANTITY" * p."COST_PRICE") AS PROFIT
FROM "ORDER_ITEMS" oi
    JOIN "ORDERS" o ON oi."ORDER_ID" = o."ORDER_ID"
    JOIN "PRODUCTS" p ON oi."PRODUCT_ID" = p."PRODUCT_ID"
WHERE o."STORE_ID" = p_store_id
    AND o."STATUS" = 'COMPLETED'
    AND TRUNC(o."COMPLETED_AT") = TRUNC(p_date)
GROUP BY p."NAME"
ORDER BY SUM(oi."LINE_TOTAL") DESC;
END;
/ -- ===== PROCEDURE 3: Tự động tạo Flash Sale cho SP sắp hết hạn =====
CREATE OR REPLACE PROCEDURE SP_AUTO_FLASH_SALE_EXPIRY(
        p_days_before_expiry IN NUMBER DEFAULT 3,
        p_discount_pct IN NUMBER DEFAULT 30,
        p_count OUT NUMBER
    ) IS BEGIN p_count := 0;
FOR lot IN (
    SELECT pl."LOT_ID",
        pl."PRODUCT_ID",
        pl."STORE_ID",
        pl."EXP_DATE"
    FROM "PRODUCT_LOTS" pl
    WHERE pl."REMAINING_QTY" > 0
        AND ROUND(
            CAST(pl."EXP_DATE" AS DATE) - CAST(SYSDATE AS DATE)
        ) <= p_days_before_expiry
        AND ROUND(
            CAST(pl."EXP_DATE" AS DATE) - CAST(SYSDATE AS DATE)
        ) >= 0
        AND NOT EXISTS (
            SELECT 1
            FROM "FLASH_SALES" fs
            WHERE fs."PRODUCT_ID" = pl."PRODUCT_ID"
                AND fs."STORE_ID" = pl."STORE_ID"
                AND fs."LOT_ID" = pl."LOT_ID"
                AND fs."IS_ACTIVE" = 'Y'
        )
) LOOP
INSERT INTO "FLASH_SALES" (
        "FLASH_SALE_ID",
        "PRODUCT_ID",
        "STORE_ID",
        "DISCOUNT_PCT",
        "START_TIME",
        "END_TIME",
        "TRIGGERED_BY",
        "LOT_ID",
        "IS_ACTIVE"
    )
VALUES (
        SEQ_PROMOTION_CODE.NEXTVAL,
        lot."PRODUCT_ID",
        lot."STORE_ID",
        p_discount_pct,
        SYSDATE,
        lot."EXP_DATE",
        'EXPIRY',
        lot."LOT_ID",
        'Y'
    );
p_count := p_count + 1;
END LOOP;
COMMIT;
END;
/ -- ===== PROCEDURE 4: Xử lý trả hàng =====
CREATE OR REPLACE PROCEDURE SP_PROCESS_RETURN(
        p_return_id IN NUMBER,
        p_staff_id IN NUMBER,
        p_resolution IN VARCHAR2,
        p_result OUT VARCHAR2
    ) IS v_return_rec "RETURNS" %ROWTYPE;
v_store_id NUMBER;
v_refund NUMBER;
BEGIN -- Lấy thông tin return
SELECT * INTO v_return_rec
FROM "RETURNS"
WHERE "RETURN_ID" = p_return_id;
IF v_return_rec."STATUS" != 'PENDING' THEN p_result := 'LOI: Yeu cau tra hang da duoc xu ly';
RETURN;
END IF;
-- Lấy store_id từ order
SELECT "STORE_ID" INTO v_store_id
FROM "ORDERS"
WHERE "ORDER_ID" = v_return_rec."ORDER_ID";
-- Tính tiền hoàn
SELECT ("UNIT_PRICE" - NVL("ITEM_DISCOUNT", 0)) * v_return_rec."QUANTITY_RETURN" INTO v_refund
FROM "ORDER_ITEMS"
WHERE "ORDER_ITEM_ID" = v_return_rec."ORDER_ITEM_ID";
-- Cập nhật return
UPDATE "RETURNS"
SET "STATUS" = 'APPROVED',
    "RESOLUTION" = p_resolution,
    "REFUND_AMOUNT" = v_refund,
    "APPROVED_BY" = p_staff_id,
    "RESOLVED_AT" = SYSDATE
WHERE "RETURN_ID" = p_return_id;
-- Hoàn lại tồn kho
UPDATE "INVENTORIES"
SET "QUANTITY" = "QUANTITY" + v_return_rec."QUANTITY_RETURN",
    "LAST_UPDATED" = SYSDATE
WHERE "PRODUCT_ID" = (
        SELECT "PRODUCT_ID"
        FROM "ORDER_ITEMS"
        WHERE "ORDER_ITEM_ID" = v_return_rec."ORDER_ITEM_ID"
    )
    AND "STORE_ID" = v_store_id;
COMMIT;
p_result := 'THANH_CONG: Hoan ' || v_refund || ' dong';
EXCEPTION
WHEN OTHERS THEN ROLLBACK;
p_result := 'LOI: ' || SQLERRM;
END;
/ -- ===== TRIGGER 1: Tự động cảnh báo khi tồn kho thấp =====
CREATE OR REPLACE TRIGGER TRG_LOW_STOCK_WARNING
AFTER
UPDATE OF "QUANTITY" ON "INVENTORIES" FOR EACH ROW
    WHEN (
        NEW."QUANTITY" <= NEW."LOW_STOCK_THRESHOLD"
        AND OLD."QUANTITY" > OLD."LOW_STOCK_THRESHOLD"
    ) BEGIN -- Log cảnh báo (insert vào bảng log nếu có, hoặc dùng DBMS_OUTPUT)
    DBMS_OUTPUT.PUT_LINE(
        'CANH BAO: San pham ID ' || :NEW. "PRODUCT_ID" || ' tai Store ID ' || :NEW. "STORE_ID" || ' con ' || :NEW. "QUANTITY" || ' (nguong: ' || :NEW. "LOW_STOCK_THRESHOLD" || ')'
    );
END;
/ -- ===== TRIGGER 2: Tự động cập nhật LAST_UPDATED khi thay đổi tồn kho =====
CREATE OR REPLACE TRIGGER TRG_INVENTORY_TIMESTAMP BEFORE
UPDATE ON "INVENTORIES" FOR EACH ROW BEGIN :NEW. "LAST_UPDATED" := SYSDATE;
END;
/ -- ===== TRIGGER 3: Không cho xóa đơn hàng đã hoàn thành =====
CREATE OR REPLACE TRIGGER TRG_PREVENT_DELETE_COMPLETED_ORDER BEFORE DELETE ON "ORDERS" FOR EACH ROW BEGIN IF :OLD. "STATUS" = 'COMPLETED' THEN RAISE_APPLICATION_ERROR(
        -20001,
        'Khong the xoa don hang da hoan thanh (Order ID: ' || :OLD. "ORDER_ID" || ')'
    );
END IF;
END;
/ -- ===== TRIGGER 4: Tự động tạo QR Code khi tạo đơn hàng =====
CREATE OR REPLACE TRIGGER TRG_AUTO_QR_CODE BEFORE
INSERT ON "ORDERS" FOR EACH ROW BEGIN IF :NEW. "QR_CODE" IS NULL THEN :NEW. "QR_CODE" := 'QR-' || TO_CHAR(:NEW. "STORE_ID") || '-' || TO_CHAR(SYSDATE, 'YYYYMMDD') || '-' || TO_CHAR(SEQ_ORDER_CODE.NEXTVAL, 'FM0000');
END IF;
IF :NEW. "CREATED_AT" IS NULL THEN :NEW. "CREATED_AT" := SYSDATE;
END IF;
END;
/ -- ===== PACKAGE SPECIFICATION =====
CREATE OR REPLACE PACKAGE PKG_STORE_MANAGEMENT AS -- Hằng số
    C_VIP_THRESHOLD CONSTANT NUMBER := 500000;
C_GOLD_THRESHOLD CONSTANT NUMBER := 200000;
-- Function: Lấy doanh thu
FUNCTION get_revenue(
    p_store_id NUMBER,
    p_from_date DATE,
    p_to_date DATE
) RETURN NUMBER;
-- Function: Lấy top sản phẩm bán chạy
FUNCTION get_top_products(
    p_store_id NUMBER,
    p_top_n NUMBER DEFAULT 5
) RETURN SYS_REFCURSOR;
-- Procedure: Báo cáo tổng hợp
PROCEDURE generate_summary_report(
    p_store_id IN NUMBER,
    p_from_date IN DATE,
    p_to_date IN DATE,
    p_total_revenue OUT NUMBER,
    p_total_orders OUT NUMBER,
    p_total_customers OUT NUMBER,
    p_avg_order_value OUT NUMBER
);
-- Procedure: Cập nhật hạng khách hàng
PROCEDURE update_customer_tiers;
END PKG_STORE_MANAGEMENT;
/ -- ===== PACKAGE BODY =====
CREATE OR REPLACE PACKAGE BODY PKG_STORE_MANAGEMENT AS FUNCTION get_revenue(
        p_store_id NUMBER,
        p_from_date DATE,
        p_to_date DATE
    ) RETURN NUMBER IS v_revenue NUMBER := 0;
BEGIN
SELECT NVL(SUM("TOTAL_AMOUNT"), 0) INTO v_revenue
FROM "ORDERS"
WHERE "STORE_ID" = p_store_id
    AND "STATUS" = 'COMPLETED'
    AND "CREATED_AT" >= p_from_date
    AND "CREATED_AT" <= p_to_date;
RETURN v_revenue;
END;
FUNCTION get_top_products(
    p_store_id NUMBER,
    p_top_n NUMBER DEFAULT 5
) RETURN SYS_REFCURSOR IS v_cursor SYS_REFCURSOR;
BEGIN OPEN v_cursor FOR
SELECT *
FROM (
        SELECT ROWNUM AS RANK_NO,
            p."NAME" AS PRODUCT_NAME,
            SUM(oi."QUANTITY") AS TOTAL_SOLD,
            SUM(oi."LINE_TOTAL") AS TOTAL_REVENUE
        FROM "ORDER_ITEMS" oi
            JOIN "ORDERS" o ON oi."ORDER_ID" = o."ORDER_ID"
            JOIN "PRODUCTS" p ON oi."PRODUCT_ID" = p."PRODUCT_ID"
        WHERE o."STORE_ID" = p_store_id
            AND o."STATUS" = 'COMPLETED'
        GROUP BY p."NAME"
        ORDER BY SUM(oi."QUANTITY") DESC
    )
WHERE ROWNUM <= p_top_n;
RETURN v_cursor;
END;
PROCEDURE generate_summary_report(
    p_store_id IN NUMBER,
    p_from_date IN DATE,
    p_to_date IN DATE,
    p_total_revenue OUT NUMBER,
    p_total_orders OUT NUMBER,
    p_total_customers OUT NUMBER,
    p_avg_order_value OUT NUMBER
) IS BEGIN
SELECT NVL(SUM("TOTAL_AMOUNT"), 0),
    COUNT("ORDER_ID"),
    COUNT(DISTINCT "CUSTOMER_ID"),
    NVL(AVG("TOTAL_AMOUNT"), 0) INTO p_total_revenue,
    p_total_orders,
    p_total_customers,
    p_avg_order_value
FROM "ORDERS"
WHERE "STORE_ID" = p_store_id
    AND "STATUS" = 'COMPLETED'
    AND "CREATED_AT" >= p_from_date
    AND "CREATED_AT" <= p_to_date;
END;
PROCEDURE update_customer_tiers IS BEGIN FOR cust IN (
    SELECT "CUSTOMER_ID",
        NVL(
            SUM(
                CASE
                    WHEN "STATUS" = 'COMPLETED' THEN "TOTAL_AMOUNT"
                    ELSE 0
                END
            ),
            0
        ) AS total_spent
    FROM "CUSTOMERS" c
        LEFT JOIN "ORDERS" o ON c."CUSTOMER_ID" = o."CUSTOMER_ID"
    GROUP BY c."CUSTOMER_ID"
) LOOP
UPDATE "CUSTOMERS"
SET "LOYALTY_POINTS" = CASE
        WHEN cust.total_spent >= C_VIP_THRESHOLD THEN 500
        WHEN cust.total_spent >= C_GOLD_THRESHOLD THEN 200
        ELSE "LOYALTY_POINTS"
    END
WHERE "CUSTOMER_ID" = cust."CUSTOMER_ID";
END LOOP;
COMMIT;
END;
END PKG_STORE_MANAGEMENT;
/