-- 1. Удаляем индексы, которые зависят от колонки AssignedBusId
DROP INDEX IF EXISTS [IX_CharterRequests_AssignedBusId] ON [CharterRequests];

-- 2. Удаляем внешние ключи
ALTER TABLE CharterRequests DROP CONSTRAINT IF EXISTS [FK_CharterRequests_Buses_AssignedBusId];
ALTER TABLE CharterRequests DROP CONSTRAINT IF EXISTS [FK_CharterRequests_Buses];

-- 3. Удаляем старые колонки
ALTER TABLE CharterRequests DROP COLUMN IF EXISTS [AssignedBusId];
ALTER TABLE CharterRequests DROP COLUMN IF EXISTS [AssignedVehicleId];

-- 4. Добавляем новую колонку AssignedVehicleId
ALTER TABLE CharterRequests ADD [AssignedVehicleId] INT NULL;

-- 5. Добавляем внешний ключ
ALTER TABLE CharterRequests ADD CONSTRAINT [FK_CharterRequests_Buses] 
FOREIGN KEY ([AssignedVehicleId]) REFERENCES [Buses]([Id]);

-- 6. Добавляем колонку TransportType (если ещё нет)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CharterRequests' AND COLUMN_NAME = 'TransportType')
BEGIN
    ALTER TABLE CharterRequests ADD [TransportType] NVARCHAR(50) NOT NULL DEFAULT 'Bus';
END

-- 7. Добавляем колонку Price (если ещё нет)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CharterRequests' AND COLUMN_NAME = 'Price')
BEGIN
    ALTER TABLE CharterRequests ADD [Price] DECIMAL(18,2) NULL;
END

-- 8. Проверяем результат
SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'CharterRequests'
ORDER BY ORDINAL_POSITION;