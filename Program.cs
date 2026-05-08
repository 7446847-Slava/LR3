using System;
using System.Collections.Generic;
using System.IO;

namespace LR3
{
    public abstract class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public virtual void Login()
        {
            Console.WriteLine($"[Система] Користувач {Name} увійшов у систему.");
        }
    }

    public class Customer : User
    {
        public int LoyaltyPoints { get; set; } = 0;

        public Ticket BookTicket(Session session, Seat seat)
        {
            if (seat.IsBooked)
            {
                throw new InvalidOperationException("Місце вже зайняте!");
            }

            seat.Reserve();
            LoyaltyPoints += 10; 
            
            Console.WriteLine($"[Успіх] {Name} забронював місце {seat.Row}-{seat.Number} на фільм '{session.Movie.Title}'.");
            
            return new Ticket { Id = new Random().Next(1000, 9999), Session = session, Seat = seat, Status = "Оплачено" };
        }
    }

    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int DurationMinutes { get; set; }
        public string Genre { get; set; }

        public void GetDetails()
        {
            Console.WriteLine($"Фільм: {Title} | Жанр: {Genre} | Тривалість: {DurationMinutes} хв.");
        }
    }

    public class Seat
    {
        public int Row { get; set; }
        public int Number { get; set; }
        public bool IsBooked { get; private set; }

        public Seat(int row, int number)
        {
            Row = row;
            Number = number;
            IsBooked = false;
        }

        public void Reserve()
        {
            IsBooked = true;
        }
    }

    public class Session
    {
        public int Id { get; set; }
        public Movie Movie { get; set; }
        public DateTime StartTime { get; set; }
        public decimal Price { get; set; }
        public List<Seat> Seats { get; set; }

        public Session(Movie movie, DateTime startTime, decimal price)
        {
            Movie = movie;
            StartTime = startTime;
            Price = price;
            
            Seats = new List<Seat>();
            for (int r = 1; r <= 2; r++)
                for (int n = 1; n <= 3; n++)
                    Seats.Add(new Seat(r, n));
        }
    }

    public class Ticket
    {
        public int Id { get; set; }
        public Session Session { get; set; }
        public Seat Seat { get; set; }
        public string Status { get; set; }
    }

    public class TicketExporter
    {
        public bool SaveTicketToFile(Ticket ticket, string filePath)
        {
            if (ticket == null || string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Некоректні дані для збереження.");
            }

            File.WriteAllText(filePath, $"Квиток #{ticket.Id} - Оплачено");
            return true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Автоматизована система кінотеатру (LR3) ===");

            Movie dune = new Movie { Id = 1, Title = "Дюна: Частина друга", Genre = "Фантастика", DurationMinutes = 166 };
            Session eveningSession = new Session(dune, new DateTime(2026, 3, 10, 19, 0, 0), 200.00m);
            
            Customer customer = new Customer { Id = 101, Name = "Вячеслав", Email = "vyacheslav@example.com", LoyaltyPoints = 50 };

            customer.Login();
            dune.GetDetails();

            Console.WriteLine($"\nСпроба бронювання місця на сеанс {eveningSession.StartTime:g}...");
            Seat selectedSeat = eveningSession.Seats.Find(s => s.Row == 1 && s.Number == 2);
            
            try
            {
                Ticket myTicket = customer.BookTicket(eveningSession, selectedSeat);
                
                TicketExporter exporter = new TicketExporter();
                exporter.SaveTicketToFile(myTicket, "ticket_Vyacheslav.txt");
                Console.WriteLine($"[Система] Дані квитка збережено у файл ticket_Vyacheslav.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Помилка] {ex.Message}");
            }

            Console.WriteLine($"\nСпроба іншого клієнта забронювати те саме місце...");
            Customer customer2 = new Customer { Id = 102, Name = "Марія" };
            try
            {
                customer2.BookTicket(eveningSession, selectedSeat);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Помилка] {ex.Message}");
            }

            Console.WriteLine($"\nПоточні бонусні бали клієнта {customer.Name}: {customer.LoyaltyPoints}");
        }
    }
}