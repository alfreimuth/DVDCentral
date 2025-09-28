BEGIN
	INSERT INTO tblOrder (Id, CustomerId, OrderDate, ShipDate, UserId)
	VALUES
	(1, 1, '2023-10-01', '2023-10-03', '1'),  -- John Doe
	(2, 2, '2023-10-02', '2023-10-04', '2'),  -- Jane Smith
	(3, 3, '2023-10-03', '2023-10-05', '3');  -- Alice Johnson
END