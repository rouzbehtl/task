/*
 Task 2 / Part B — SQL Server
 Assumed schema is documented in docs/answer-fa.md.
 Adapt table/column names and types to the actual database.
*/

-- BEFORE: non-SARGable date expression and SELECT *
SELECT o.*, so.*, oi.*, p.*
FROM dbo.Orders AS o
JOIN dbo.SellerOrders AS so ON so.OrderId = o.OrderId
JOIN dbo.OrderItems AS oi ON oi.SellerOrderId = so.SellerOrderId
JOIN dbo.Products AS p ON p.ProductId = oi.ProductId
WHERE so.SellerId = 200
  AND CONVERT(date, o.CreatedAt) >= '2026-11-01'
  AND CONVERT(date, o.CreatedAt) <  '2026-12-01';
GO

-- Suggested starting indexes. Check existing indexes/PKs before creating.
CREATE INDEX IX_SellerOrders_SellerId_OrderId
ON dbo.SellerOrders (SellerId, OrderId)
INCLUDE (SellerOrderId);
GO

CREATE INDEX IX_OrderItems_SellerOrderId
ON dbo.OrderItems (SellerOrderId)
INCLUDE (OrderItemId, ProductId, Quantity, UnitPrice);
GO

CREATE INDEX IX_Orders_CreatedAt_OrderId
ON dbo.Orders (CreatedAt, OrderId)
INCLUDE (Status);
GO

-- AFTER: SARGable half-open date range and explicit projection.
DECLARE @SellerId int = 200;
DECLARE @FromDate datetime2(0) = '2026-11-01T00:00:00';
DECLARE @ToDate datetime2(0) = '2026-12-01T00:00:00';

SET STATISTICS IO ON;
SET STATISTICS TIME ON;

SELECT
    o.OrderId, o.CreatedAt, o.Status,
    so.SellerOrderId, so.SellerId,
    oi.OrderItemId, oi.ProductId, p.Name AS ProductName,
    oi.Quantity, oi.UnitPrice
FROM dbo.SellerOrders AS so
JOIN dbo.Orders AS o ON o.OrderId = so.OrderId
JOIN dbo.OrderItems AS oi ON oi.SellerOrderId = so.SellerOrderId
JOIN dbo.Products AS p ON p.ProductId = oi.ProductId
WHERE so.SellerId = @SellerId
  AND o.CreatedAt >= @FromDate
  AND o.CreatedAt < @ToDate
ORDER BY o.CreatedAt DESC, o.OrderId DESC;

SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;
GO

/*
SSMS: Ctrl+M (Include Actual Execution Plan).
Inspect actual vs estimated rows, scans, excessive key lookups,
sort/hash operators, spills, memory grants and implicit conversions.
Compare logical reads and CPU/elapsed time with STATISTICS IO/TIME.
*/
