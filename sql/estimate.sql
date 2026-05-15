DROP TABLE IF EXISTS Estimate;
GO

CREATE TABLE Estimate (
    EstimateId INT NOT NULL PRIMARY KEY,
    EstimateDate DATE NOT NULL,
    CustomerName NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(50) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    State NVARCHAR(100) NOT NULL,
    ZipCode NVARCHAR(20) NOT NULL,
    Amount DECIMAL(18, 2) NOT NULL
);
GO

INSERT INTO Estimate (EstimateId, EstimateDate, CustomerName, Phone, Email, City, State, ZipCode, Amount)
VALUES
    (1001, '2026-04-01', N'Aya Tanaka', N'555-0101', N'aya.tanaka@example.com', N'Seattle', N'WA', N'98101', 1250.00),
    (1002, '2026-04-03', N'Ken Sato', N'555-0102', N'ken.sato@example.com', N'Bellevue', N'WA', N'98004', 980.50),
    (1003, '2026-04-05', N'Mika Suzuki', N'555-0103', N'mika.suzuki@example.com', N'Portland', N'OR', N'97205', 1499.99),
    (1004, '2026-04-07', N'John Miller', N'555-0104', N'john.miller@example.com', N'Spokane', N'WA', N'99201', 875.25),
    (1005, '2026-04-10', N'Emi Kobayashi', N'555-0105', N'emi.kobayashi@example.com', N'Tacoma', N'WA', N'98402', 2100.00),
    (1006, '2026-04-12', N'Noah Davis', N'555-0106', N'noah.davis@example.com', N'Eugene', N'OR', N'97401', 650.75),
    (1007, '2026-04-14', N'Yui Nakamura', N'555-0107', N'yui.nakamura@example.com', N'Redmond', N'WA', N'98052', 1325.00),
    (1008, '2026-04-16', N'Olivia Brown', N'555-0108', N'olivia.brown@example.com', N'Boise', N'ID', N'83702', 1880.40),
    (1009, '2026-04-18', N'Haru Ito', N'555-0109', N'haru.ito@example.com', N'Kirkland', N'WA', N'98033', 945.00),
    (1010, '2026-04-21', N'Liam Wilson', N'555-0110', N'liam.wilson@example.com', N'Vancouver', N'WA', N'98660', 1675.35),
    (1011, '2026-04-24', N'Sara Johnson', N'555-0111', N'sara.johnson@example.com', N'Salem', N'OR', N'97301', 730.00),
    (1000000, '2026-04-27', N'Ren Yamada', N'555-0112', N'ren.yamada@example.com', N'Yakima', N'WA', N'98901', 1195.80);
GO
