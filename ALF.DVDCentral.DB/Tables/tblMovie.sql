CREATE TABLE [dbo].[tblMovie]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [Title] VARCHAR(50) NOT NULL, 
    [Description] VARCHAR(MAX) NOT NULL, 
    [FormatId] INT NOT NULL, 
    [GenreId] INT NOT NULL, 
    [RatingId] INT NOT NULL, 
    [Cost] MONEY NOT NULL, 
    [InStkQty] INT NOT NULL, 
    [ImagePath] VARCHAR(MAX) NOT NULL
)
