CREATE TABLE dbo.CarModels_Import
(
    [_MARK] NVARCHAR(100) NULL,
    [Марка] NVARCHAR(200) NULL,
    [Марка кириллица] NVARCHAR(200) NULL,
    [Популярная марка] NVARCHAR(200) NULL,
    [Страна] NVARCHAR(200) NULL,
    [Год марки от] NVARCHAR(50) NULL,
    [Год марки до] NVARCHAR(50) NULL,
    [MODEL_ID] NVARCHAR(100) NULL,
    [Модель] NVARCHAR(200) NULL,
    [Модель кириллица] NVARCHAR(200) NULL,
    [Класс] NVARCHAR(100) NULL,
    [Год модели от] NVARCHAR(50) NULL,
    [Год модели до] NVARCHAR(50) NULL
);

BULK INSERT dbo.CarModels_Import
FROM '../Imports/cars.csv'
WITH
(
    FORMAT = 'CSV',
    FIRSTROW = 2,
    FIELDTERMINATOR = ',',
    ROWTERMINATOR = '\n',
    CODEPAGE = '65001'
);

INSERT INTO dbo.CarModels
(
    Id,
    Brand,
    BrandRus,
    Model,
    ModelRus,
    SearchText,
    SearchTextRus
)
SELECT
    NEWID(),
    [Марка],
    [Марка кириллица],
    [Модель],
    [Модель кириллица],
    LOWER(CONCAT([Марка], ' ', [Модель])),
    LOWER(CONCAT([Марка кириллица], ' ', [Модель кириллица]))
FROM dbo.CarModels_Import;
DROP TABLE dbo.CarModels_Import;