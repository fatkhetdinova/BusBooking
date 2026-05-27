INSERT INTO Buses (Model, RegistrationNumber, TotalSeats, HasAirConditioning, HasWC, HasTV)
SELECT 'Mercedes-Benz Tourismo', 'A123ВС', 50, 1, 1, 1
WHERE NOT EXISTS (SELECT 1 FROM Buses WHERE Model = 'Mercedes-Benz Tourismo');

INSERT INTO Buses (Model, RegistrationNumber, TotalSeats, HasAirConditioning, HasWC, HasTV)
SELECT 'Mercedes-Benz Sprinter', 'В456НК', 20, 1, 0, 1
WHERE NOT EXISTS (SELECT 1 FROM Buses WHERE Model = 'Mercedes-Benz Sprinter');

INSERT INTO Buses (Model, RegistrationNumber, TotalSeats, HasAirConditioning, HasWC, HasTV)
SELECT 'Mercedes-Benz E-Class', 'К789ХМ', 4, 1, 0, 1
WHERE NOT EXISTS (SELECT 1 FROM Buses WHERE Model = 'Mercedes-Benz E-Class');