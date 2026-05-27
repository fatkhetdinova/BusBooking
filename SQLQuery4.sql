INSERT INTO Buses (Model, RegistrationNumber, TotalSeats, HasAirConditioning, HasWC, HasTV)
VALUES ('Mercedes-Benz Tourismo', 'А123ВС', 50, 1, 1, 1);

INSERT INTO Buses (Model, RegistrationNumber, TotalSeats, HasAirConditioning, HasWC, HasTV)
VALUES ('Mercedes-Benz Sprinter', 'В456НК', 20, 1, 0, 1);

INSERT INTO Buses (Model, RegistrationNumber, TotalSeats, HasAirConditioning, HasWC, HasTV)
VALUES ('Mercedes-Benz E-Class', 'К789ХМ', 4, 1, 0, 1);

-- Добавляем маршруты
INSERT INTO Routes (Name, DepartureCity, ArrivalCity, BasePrice, TravelTimeHours)
VALUES ('Казань-Москва', 'Казань', 'Москва', 2500, 12);

INSERT INTO Routes (Name, DepartureCity, ArrivalCity, BasePrice, TravelTimeHours)
VALUES ('Казань-Нижний Новгород', 'Казань', 'Нижний Новгород', 1500, 6);

INSERT INTO Routes (Name, DepartureCity, ArrivalCity, BasePrice, TravelTimeHours)
VALUES ('Казань-Самара', 'Казань', 'Самара', 1200, 5);