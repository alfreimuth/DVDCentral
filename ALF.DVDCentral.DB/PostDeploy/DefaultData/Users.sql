BEGIN
	INSERT INTO tblUser (Id, FirstName, LastName, UserId, Password)
	VALUES
	(1, 'John', 'Doe', 'jdoe', 'password123'),
	(2, 'Jane', 'Smith', 'jsmith', 'securepass'),
	(3, 'Alice', 'Johnson', 'ajohnson', 'alicepwd'),
	(4, 'Bob', 'Williams', 'bwilliams', 'bobspass'),
	(5, 'Carol', 'Brown', 'cbrown', 'carolpw');
END