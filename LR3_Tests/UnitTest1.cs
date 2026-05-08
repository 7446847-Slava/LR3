using System;
using System.IO;
using Xunit;
using LR3; 

namespace LR3_Tests
{
    public class CinemaUnitTests
    {
        [Fact]
        public void BookTicket_FreeSeat_ShouldReturnTicketAndAddPoints()
        {
            var customer = new Customer { Name = "Вячеслав", LoyaltyPoints = 0 };
            var seat = new Seat(1, 1);
            var session = new Session(new Movie { Title = "Тестовий фільм" }, DateTime.Now, 100);

            var ticket = customer.BookTicket(session, seat);

            Assert.NotNull(ticket);
            Assert.True(seat.IsBooked);
            Assert.Equal(10, customer.LoyaltyPoints);
        }

        [Fact]
        public void BookTicket_AlreadyBookedSeat_ShouldThrowException()
        {
            var customer = new Customer { Name = "Олена", LoyaltyPoints = 0 };
            var seat = new Seat(1, 1);
            seat.Reserve(); 
            var session = new Session(new Movie { Title = "Тестовий фільм" }, DateTime.Now, 100);

            Assert.Throws<InvalidOperationException>(() => customer.BookTicket(session, seat));
            Assert.Equal(0, customer.LoyaltyPoints); 
        }

        [Fact]
        public void SaveTicketToFile_ValidData_ShouldCreateFile()
        {
            var exporter = new TicketExporter();
            var ticket = new Ticket { Id = 9999 };
            string filePath = "test_ticket.txt";

            bool result = exporter.SaveTicketToFile(ticket, filePath);

            Assert.True(result);
            Assert.True(File.Exists(filePath));

            if (File.Exists(filePath)) File.Delete(filePath);
        }

        [Fact]
        public void SaveTicketToFile_EmptyPath_ShouldThrowException()
        {
            var exporter = new TicketExporter();
            var ticket = new Ticket { Id = 8888 };
            string emptyPath = "";

            Assert.Throws<ArgumentException>(() => exporter.SaveTicketToFile(ticket, emptyPath));
        }
    }
}