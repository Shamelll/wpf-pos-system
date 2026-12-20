-- Sample data for pos.db
-- Run it after Update-Database, e.g. with DB Browser for SQLite (Execute SQL tab).
-- Safe to run more than once: anything that already exists (same name) is skipped.
-- Prices are stored as text because that's how EF Core saves decimals in SQLite.

-- ---------- Categories ----------
INSERT INTO Categories (Name)
SELECT v.Name FROM (
    SELECT 'Bakery' AS Name UNION ALL
    SELECT 'Beverages' UNION ALL
    SELECT 'Books' UNION ALL
    SELECT 'Dairy' UNION ALL
    SELECT 'Fruit & Vegetables' UNION ALL
    SELECT 'Household' UNION ALL
    SELECT 'Snacks'
) AS v
WHERE NOT EXISTS (SELECT 1 FROM Categories c WHERE lower(c.Name) = lower(v.Name));

-- ---------- Products ----------
-- (name, price, quantity, category name)
INSERT INTO Products (Name, Price, Quantity, CategoryId)
SELECT v.Name, v.Price, v.Quantity, c.Id
FROM (
    SELECT 'Sourdough Bread'      AS Name, '42.90' AS Price, 12 AS Quantity, 'Bakery' AS Category UNION ALL
    SELECT 'Cinnamon Bun',                 '19.00',          30,             'Bakery'             UNION ALL
    SELECT 'Croissant',                    '17.50',          25,             'Bakery'             UNION ALL
    SELECT 'Rye Crispbread',               '29.90',          18,             'Bakery'             UNION ALL

    SELECT 'Coffee 450 g',                 '64.90',          20,             'Beverages'          UNION ALL
    SELECT 'Orange Juice 1 L',             '27.50',          24,             'Beverages'          UNION ALL
    SELECT 'Sparkling Water 1.5 L',        '14.90',          40,             'Beverages'          UNION ALL
    SELECT 'Cola 33 cl',                   '12.00',          48,             'Beverages'          UNION ALL
    SELECT 'Green Tea 20 bags',            '34.90',           0,             'Beverages'          UNION ALL

    SELECT 'Clean Code',                  '389.00',           4,             'Books'              UNION ALL
    SELECT 'The Pragmatic Programmer',    '429.00',           3,             'Books'              UNION ALL
    SELECT 'Swedish Cookbook',            '249.00',           6,             'Books'              UNION ALL

    SELECT 'Milk 1.5 L',                   '19.90',          35,             'Dairy'              UNION ALL
    SELECT 'Greek Yoghurt 1 kg',           '39.90',          15,             'Dairy'              UNION ALL
    SELECT 'Cheddar 450 g',                '59.00',          10,             'Dairy'              UNION ALL
    SELECT 'Butter 500 g',                 '54.90',          14,             'Dairy'              UNION ALL

    SELECT 'Bananas 1 kg',                 '24.90',          30,             'Fruit & Vegetables' UNION ALL
    SELECT 'Apples 1 kg',                  '29.90',          26,             'Fruit & Vegetables' UNION ALL
    SELECT 'Tomatoes 500 g',               '22.50',          20,             'Fruit & Vegetables' UNION ALL
    SELECT 'Cucumber',                     '14.90',          18,             'Fruit & Vegetables' UNION ALL

    SELECT 'Dish Soap 500 ml',             '24.90',          16,             'Household'          UNION ALL
    SELECT 'Paper Towels 4-pack',          '44.90',          12,             'Household'          UNION ALL
    SELECT 'Trash Bags 20-pack',           '32.00',           9,             'Household'          UNION ALL

    SELECT 'Potato Chips',                 '27.90',          30,             'Snacks'             UNION ALL
    SELECT 'Milk Chocolate 200 g',         '32.90',          22,             'Snacks'             UNION ALL
    SELECT 'Salted Peanuts',               '21.90',           0,             'Snacks'             UNION ALL
    SELECT 'Licorice Mix',                 '19.90',          17,             'Snacks'
) AS v
JOIN Categories c ON lower(c.Name) = lower(v.Category)
WHERE NOT EXISTS (SELECT 1 FROM Products p WHERE lower(p.Name) = lower(v.Name));
