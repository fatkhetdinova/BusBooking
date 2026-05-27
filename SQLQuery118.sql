SELECT t.Id,
       r.DepartureCity + ' → ' + r.ArrivalCity AS Маршрут,
       t.DepartureTime,
       t.ArrivalTime
FROM Trips t
JOIN Routes r ON t.RouteId = r.Id
ORDER BY t.DepartureTime;