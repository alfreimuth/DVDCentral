BEGIN
	INSERT INTO tblOrderItem (Id, OrderId, Quantity, MovieId, Cost)
	VALUES 
	(1, 1, 1, 1, 14.99),  -- Inception
	(2, 1, 2, 3, 19.98),  -- Pulp Fiction
	(3, 2, 1, 2, 19.99),  -- The Dark Knight
	(4, 2, 1, 4, 12.99),  -- Jurassic Park
	(5, 3, 3, 5, 74.97);  -- Avatar
END