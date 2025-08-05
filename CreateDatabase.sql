-- Create Invoices table
CREATE TABLE Invoices (
    InvoiceNum AUTOINCREMENT PRIMARY KEY,
    InvoiceDate DATETIME NOT NULL,
    TotalCost CURRENCY NOT NULL
);

-- Create ItemDesc table 
CREATE TABLE ItemDesc (
    ItemCode TEXT(10) PRIMARY KEY,
    ItemDesc TEXT(50) NOT NULL,
    Cost CURRENCY NOT NULL
);

-- Create LineItems table
CREATE TABLE LineItems (
    LineItemNum AUTOINCREMENT PRIMARY KEY,
    InvoiceNum INTEGER NOT NULL,
    ItemCode TEXT(10) NOT NULL,
    CONSTRAINT FK_Invoice FOREIGN KEY (InvoiceNum) REFERENCES Invoices(InvoiceNum),
    CONSTRAINT FK_Item FOREIGN KEY (ItemCode) REFERENCES ItemDesc(ItemCode)
);

-- Insert sample coffee shop items
INSERT INTO ItemDesc (ItemCode, ItemDesc, Cost) VALUES
('COFFEE1', 'Regular Coffee', 2.50),
('COFFEE2', 'Espresso', 3.00),
('COFFEE3', 'Cappuccino', 4.50),
('COFFEE4', 'Latte', 5.00),
('COFFEE5', 'Mocha', 5.50),
('COFFEE6', 'Americano', 3.50),
('COFFEE7', 'Macchiato', 4.75),
('COFFEE8', 'Cold Brew', 4.00),
('COFFEE9', 'Iced Latte', 5.50),
('COFFEE10', 'Frappuccino', 6.00),
('PASTRY1', 'Croissant', 3.50),
('PASTRY2', 'Muffin', 3.00),
('PASTRY3', 'Bagel', 2.50),
('PASTRY4', 'Scone', 3.25),
('PASTRY5', 'Danish', 3.75),
('SNACK1', 'Cookie', 2.00),
('SNACK2', 'Brownie', 3.50),
('SNACK3', 'Cake Slice', 4.50),
('TEA1', 'Green Tea', 2.50),
('TEA2', 'Black Tea', 2.50);