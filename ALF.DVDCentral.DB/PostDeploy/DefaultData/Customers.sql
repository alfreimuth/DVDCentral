BEGIN
	INSERT INTO tblCustomer (Id, FirstName, LastName, UserId, Address, City, State, Zip, Phone)
	VALUES 
	(1, 'John', 'Doe', '1', '123 Main St', 'Anytown', 'CA', '90210', '920-555-1234'),
	(2, 'Jane', 'Smith', '2', '456 Oak St', 'Othertown', 'TX', '75001', '214-555-5678'),
	(3, 'Alice', 'Johnson', '3', '789 Pine St', 'Sometown', 'FL', '33101', '305-555-9012'),
	(4, 'Bob', 'Brown', '4', '321 Maple St', 'Anycity', 'NY', '10001', '212-555-3456'),
	(5, 'Charlie', 'Davis', '5', '654 Cedar St', 'Othercity', 'IL', '60601', '312-555-7890');
END