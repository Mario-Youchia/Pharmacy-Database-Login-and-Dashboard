USE PharmacyManagementSystem;
GO

SELECT
    CAST(SaleDate AS DATE) AS SaleDate,
    SUM(Sales.Quantity * Products.PricePerUnit) AS TotalPrice
FROM Sales
LEFT JOIN Products
    ON Sales.ProductID = Products.ID
GROUP BY CAST(SaleDate AS DATE);
