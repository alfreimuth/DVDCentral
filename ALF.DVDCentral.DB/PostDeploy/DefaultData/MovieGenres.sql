BEGIN
	INSERT INTO tblMovieGenre (Id, MovieId, GenreId)
	VALUES 
	(1, 1, 1),  -- Action
	(2, 1, 5),  -- Science Fiction
	(3, 2, 2),  -- Comedy
	(4, 3, 3),  -- Drama
	(5, 4, 4),  -- Horror
	(6, 5, 1),  -- Action
	(7, 5, 3);  -- Drama
END