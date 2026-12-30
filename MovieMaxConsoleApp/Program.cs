
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace MovieMaxConsoleApp
{
    internal class Program
    {
        static IMongoCollection<MovieShow> collection = null!;

        static void Main(string[] args)
        {
            try
            {
                string connectionString =
                    "mongodb://localhost:27017/?serverSelectionTimeoutMS=5000";

                using var client = new MongoClient(connectionString);

                IMongoDatabase database =
                    client.GetDatabase("moviemax_db");

                collection =
                    database.GetCollection<MovieShow>("showtimes");

                database.RunCommand<BsonDocument>(
                    new BsonDocument("ping", 1));

                Console.WriteLine("Connected successfully!");

                long count = collection.CountDocuments(
                    Builders<MovieShow>.Filter.Empty);

                Console.WriteLine("Total movie shows: " + count);

                int choice;

                do
                {
                    DisplayMenu();

                    choice = ReadInt("Enter your choice: ");

                    switch (choice)
                    {
                        case 1:
                            AddMovieShow();
                            break;

                        case 2:
                            DisplayAllMovieShows();
                            break;

                        case 3:
                            SearchShowById();
                            break;

                        case 4:
                            SearchMoviesByGenre();
                            break;

                        case 5:
                            SearchMoviesByLanguage();
                            break;

                        case 6:
                            SearchMoviesByPriceRange();
                            break;

                        case 7:
                            DisplayAvailableMovieShows();
                            break;

                        case 8:
                            UpdateTicketPrice();
                            break;

                        case 9:
                            BookMovieTickets();
                            break;

                        case 10:
                            CancelBookedTickets();
                            break;

                        case 11:
                            DeleteMovieShow();
                            break;

                        case 12:
                            SortMoviesByTicketPrice();
                            break;

                        case 13:
                            DisplayUniqueGenres();
                            break;

                        case 0:
                            Console.WriteLine(
                                "Thank you for using MovieMax!");
                            break;

                        default:
                            Console.WriteLine(
                                "Invalid choice. Please try again.");
                            break;
                    }

                    if (choice != 0)
                    {
                        Console.WriteLine(
                            "\nPress Enter to continue...");
                        Console.ReadLine();
                    }

                } while (choice != 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // Display menu
        static void DisplayMenu()
        {
            Console.WriteLine("\n===========================================");
            Console.WriteLine("   MOVIEMAX - CINEMA MANAGEMENT SYSTEM");
            Console.WriteLine("===========================================");
            Console.WriteLine("1. Add a new movie show");
            Console.WriteLine("2. Display all movie shows");
            Console.WriteLine("3. Search show by Show ID");
            Console.WriteLine("4. Search movies by genre");
            Console.WriteLine("5. Search movies by language");
            Console.WriteLine("6. Search movies by ticket price range");
            Console.WriteLine("7. Display available movie shows");
            Console.WriteLine("8. Update ticket price");
            Console.WriteLine("9. Book movie tickets");
            Console.WriteLine("10. Cancel booked tickets");
            Console.WriteLine("11. Delete a movie show");
            Console.WriteLine("12. Sort movies by ticket price");
            Console.WriteLine("13. Display unique movie genres");
            Console.WriteLine("0. Exit");
            Console.WriteLine("===========================================");
        }

        // Read integer
        static int ReadInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }

                Console.WriteLine("Please enter a valid number.");
            }
        }

        // Read positive decimal number
        static double ReadDouble(string message)
        {
            double value;

            while (true)
            {
                Console.Write(message);

                if (double.TryParse(Console.ReadLine(), out value)
                    && value > 0)
                {
                    return value;
                }

                Console.WriteLine(
                    "Please enter a number greater than zero.");
            }
        }

        // Read non-empty text
        static string ReadText(string message)
        {
            while (true)
            {
                Console.Write(message);

                string? value = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }

                Console.WriteLine("This field cannot be empty.");
            }
        }

        // Find movie show by ID
        static MovieShow? FindShowById(string showId)
        {
            var filter = Builders<MovieShow>.Filter.Regex(
                x => x.ShowId,
                new BsonRegularExpression(
                    "^" + Regex.Escape(showId) + "$", "i"));

            return collection.Find(filter).FirstOrDefault();
        }

        // Display movie details
        static void DisplayMovieShow(MovieShow show)
        {
            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine("Show ID        : " + show.ShowId);
            Console.WriteLine("Movie Name     : " + show.MovieName);
            Console.WriteLine("Genre          : " + show.Genre);
            Console.WriteLine("Language       : " + show.Language);
            Console.WriteLine("Ticket Price   : Rs. " + show.TicketPrice);
            Console.WriteLine("Total Seats    : " + show.TotalSeats);
            Console.WriteLine("Available Seats: " + show.AvailableSeats);
            Console.WriteLine("Show Time      : " + show.ShowTime);
            Console.WriteLine("Active         : " + show.Active);
            Console.WriteLine("Theatre        : " + show.Theatre.Name);
            Console.WriteLine("Screen Number  : " + show.Theatre.ScreenNumber);
            Console.WriteLine("Facilities     : " +
                string.Join(", ", show.Facilities));
            Console.WriteLine("-------------------------------------------");
        }

        // 1. Add movie show
        static void AddMovieShow()
        {
            Console.WriteLine("\n--- ADD NEW MOVIE SHOW ---");

            string showId = ReadText("Enter Show ID: ");

            if (FindShowById(showId) != null)
            {
                Console.WriteLine("Show ID already exists.");
                return;
            }

            string movieName = ReadText("Enter movie name: ");
            string genre = ReadText("Enter genre: ");
            string language = ReadText("Enter language: ");

            double ticketPrice =
                ReadDouble("Enter ticket price: ");

            int totalSeats;

            do
            {
                totalSeats = ReadInt("Enter total seats: ");

                if (totalSeats <= 0)
                {
                    Console.WriteLine(
                        "Total seats must be greater than zero.");
                }

            } while (totalSeats <= 0);

            int availableSeats;

            do
            {
                availableSeats =
                    ReadInt("Enter available seats: ");

                if (availableSeats < 0 ||
                    availableSeats > totalSeats)
                {
                    Console.WriteLine(
                        "Available seats must be between 0 and total seats.");
                }

            } while (availableSeats < 0 ||
                     availableSeats > totalSeats);

            string showTime = ReadText("Enter show time: ");
            string theatreName = ReadText("Enter theatre name: ");

            int screenNumber;

            do
            {
                screenNumber = ReadInt("Enter screen number: ");

                if (screenNumber <= 0)
                {
                    Console.WriteLine(
                        "Screen number must be greater than zero.");
                }

            } while (screenNumber <= 0);

            string facilitiesInput =
                ReadText("Enter facilities separated by commas: ");

            List<string> facilities = facilitiesInput
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToList();

            Console.Write("Is this show active? (Y/N): ");

            string? activeInput = Console.ReadLine();

            bool active =
                activeInput != null &&
                activeInput.Trim().Equals(
                    "Y", StringComparison.OrdinalIgnoreCase);

            MovieShow newShow = new MovieShow
            {
                ShowId = showId,
                MovieName = movieName,
                Genre = genre,
                Language = language,
                TicketPrice = ticketPrice,
                TotalSeats = totalSeats,
                AvailableSeats = availableSeats,
                ShowTime = showTime,
                Active = active,
                Theatre = new Theatre
                {
                    Name = theatreName,
                    ScreenNumber = screenNumber
                },
                Facilities = facilities
            };

            collection.InsertOne(newShow);

            Console.WriteLine(
                "Movie show added successfully!");
        }

        // 2. Display all movie shows
        static void DisplayAllMovieShows()
        {
            Console.WriteLine("\n--- ALL MOVIE SHOWS ---");

            List<MovieShow> shows =
                collection.Find(
                    Builders<MovieShow>.Filter.Empty).ToList();

            if (shows.Count == 0)
            {
                Console.WriteLine("No movie shows found.");
                return;
            }

            foreach (MovieShow show in shows)
            {
                DisplayMovieShow(show);
            }

            Console.WriteLine("Total shows: " + shows.Count);
        }

        // 3. Search show by ID
        static void SearchShowById()
        {
            Console.WriteLine("\n--- SEARCH SHOW BY ID ---");

            string showId = ReadText("Enter Show ID: ");

            MovieShow? show = FindShowById(showId);

            if (show == null)
            {
                Console.WriteLine("Movie show not found.");
                return;
            }

            DisplayMovieShow(show);
        }

        // 4. Search movies by genre
        static void SearchMoviesByGenre()
        {
            Console.WriteLine("\n--- SEARCH MOVIES BY GENRE ---");

            string genre = ReadText("Enter genre: ");

            var filter = Builders<MovieShow>.Filter.Regex(
                x => x.Genre,
                new BsonRegularExpression(
                    "^" + Regex.Escape(genre) + "$", "i"));

            List<MovieShow> shows =
                collection.Find(filter).ToList();

            if (shows.Count == 0)
            {
                Console.WriteLine("No movies found for this genre.");
                return;
            }

            foreach (MovieShow show in shows)
            {
                DisplayMovieShow(show);
            }
        }

        // 5. Search movies by language
        static void SearchMoviesByLanguage()
        {
            Console.WriteLine("\n--- SEARCH MOVIES BY LANGUAGE ---");

            string language = ReadText("Enter language: ");

            var filter = Builders<MovieShow>.Filter.Regex(
                x => x.Language,
                new BsonRegularExpression(
                    "^" + Regex.Escape(language) + "$", "i"));

            List<MovieShow> shows =
                collection.Find(filter).ToList();

            if (shows.Count == 0)
            {
                Console.WriteLine(
                    "No movies found for this language.");
                return;
            }

            foreach (MovieShow show in shows)
            {
                DisplayMovieShow(show);
            }
        }

        // 6. Search by ticket price range
        static void SearchMoviesByPriceRange()
        {
            Console.WriteLine(
                "\n--- SEARCH MOVIES BY TICKET PRICE RANGE ---");

            double minimumPrice =
                ReadDouble("Enter minimum ticket price: ");

            double maximumPrice =
                ReadDouble("Enter maximum ticket price: ");

            if (minimumPrice > maximumPrice)
            {
                Console.WriteLine(
                    "Minimum price cannot be greater than maximum price.");
                return;
            }

            var filter =
                Builders<MovieShow>.Filter.Gte(
                    x => x.TicketPrice, minimumPrice)
                &
                Builders<MovieShow>.Filter.Lte(
                    x => x.TicketPrice, maximumPrice);

            List<MovieShow> shows =
                collection.Find(filter).ToList();

            if (shows.Count == 0)
            {
                Console.WriteLine(
                    "No movies found in this price range.");
                return;
            }

            foreach (MovieShow show in shows)
            {
                DisplayMovieShow(show);
            }
        }

        // 7. Display available shows
        static void DisplayAvailableMovieShows()
        {
            Console.WriteLine(
                "\n--- AVAILABLE MOVIE SHOWS ---");

            var filter =
                Builders<MovieShow>.Filter.Eq(
                    x => x.Active, true)
                &
                Builders<MovieShow>.Filter.Gt(
                    x => x.AvailableSeats, 0);

            List<MovieShow> shows =
                collection.Find(filter).ToList();

            if (shows.Count == 0)
            {
                Console.WriteLine(
                    "No available movie shows found.");
                return;
            }

            foreach (MovieShow show in shows)
            {
                DisplayMovieShow(show);
            }
        }

        // 8. Update ticket price
        static void UpdateTicketPrice()
        {
            Console.WriteLine("\n--- UPDATE TICKET PRICE ---");

            string showId = ReadText("Enter Show ID: ");

            MovieShow? show = FindShowById(showId);

            if (show == null)
            {
                Console.WriteLine("Movie show not found.");
                return;
            }

            Console.WriteLine(
                "Current ticket price: Rs. " + show.TicketPrice);

            double newPrice =
                ReadDouble("Enter new ticket price: ");

            var filter =
                Builders<MovieShow>.Filter.Eq(
                    x => x.Id, show.Id);

            var update =
                Builders<MovieShow>.Update.Set(
                    x => x.TicketPrice, newPrice);

            UpdateResult result =
                collection.UpdateOne(filter, update);

            if (result.ModifiedCount > 0)
            {
                Console.WriteLine(
                    "Ticket price updated successfully.");
            }
            else
            {
                Console.WriteLine(
                    "Ticket price was not changed.");
            }
        }

        // 9. Book movie tickets
        static void BookMovieTickets()
        {
            Console.WriteLine("\n--- BOOK MOVIE TICKETS ---");

            string showId = ReadText("Enter Show ID: ");

            MovieShow? show = FindShowById(showId);

            if (show == null)
            {
                Console.WriteLine("Movie show not found.");
                return;
            }

            if (!show.Active)
            {
                Console.WriteLine(
                    "This movie show is inactive. Booking is not allowed.");
                return;
            }

            int quantity =
                ReadInt("Enter number of tickets to book: ");

            if (quantity <= 0)
            {
                Console.WriteLine(
                    "Ticket quantity must be greater than zero.");
                return;
            }

            if (show.AvailableSeats < quantity)
            {
                Console.WriteLine("Not enough seats available.");
                Console.WriteLine(
                    "Available seats: " + show.AvailableSeats);
                return;
            }

            double totalAmount =
                show.TicketPrice * quantity;

            var filter =
                Builders<MovieShow>.Filter.Eq(
                    x => x.Id, show.Id)
                &
                Builders<MovieShow>.Filter.Eq(
                    x => x.Active, true)
                &
                Builders<MovieShow>.Filter.Gte(
                    x => x.AvailableSeats, quantity);

            var update =
                Builders<MovieShow>.Update.Inc(
                    x => x.AvailableSeats, -quantity);

            UpdateResult result =
                collection.UpdateOne(filter, update);

            if (result.ModifiedCount > 0)
            {
                Console.WriteLine(
                    "\nTickets booked successfully!");

                Console.WriteLine(
                    "Movie Name      : " + show.MovieName);

                Console.WriteLine(
                    "Tickets Booked  : " + quantity);

                Console.WriteLine(
                    "Ticket Price    : Rs. " + show.TicketPrice);

                Console.WriteLine(
                    "Total Amount    : Rs. " + totalAmount);

                Console.WriteLine(
                    "Remaining Seats : " +
                    (show.AvailableSeats - quantity));
            }
            else
            {
                Console.WriteLine(
                    "Booking failed. Please check seat availability.");
            }
        }

        // 10. Cancel booked tickets
        static void CancelBookedTickets()
        {
            Console.WriteLine(
                "\n--- CANCEL BOOKED TICKETS ---");

            string showId = ReadText("Enter Show ID: ");

            MovieShow? show = FindShowById(showId);

            if (show == null)
            {
                Console.WriteLine("Movie show not found.");
                return;
            }

            int quantity =
                ReadInt("Enter number of tickets to cancel: ");

            if (quantity <= 0)
            {
                Console.WriteLine(
                    "Ticket quantity must be greater than zero.");
                return;
            }

            if (quantity > show.TotalSeats - show.AvailableSeats)
            {
                Console.WriteLine(
                    "Cancellation exceeds the number of seats currently booked.");
                return;
            }

            var filter =
                Builders<MovieShow>.Filter.Eq(
                    x => x.Id, show.Id)
                &
                Builders<MovieShow>.Filter.Lte(
                    x => x.AvailableSeats,
                    show.TotalSeats - quantity);

            var update =
                Builders<MovieShow>.Update.Inc(
                    x => x.AvailableSeats, quantity);

            UpdateResult result =
                collection.UpdateOne(filter, update);

            if (result.ModifiedCount > 0)
            {
                Console.WriteLine(
                    "Tickets cancelled successfully!");

                Console.WriteLine(
                    "Cancelled Tickets: " + quantity);

                Console.WriteLine(
                    "Available Seats: " +
                    (show.AvailableSeats + quantity));
            }
            else
            {
                Console.WriteLine(
                    "Cancellation could not be completed.");
            }
        }

        // 11. Delete movie show
        static void DeleteMovieShow()
        {
            Console.WriteLine("\n--- DELETE MOVIE SHOW ---");

            string showId = ReadText("Enter Show ID: ");

            MovieShow? show = FindShowById(showId);

            if (show == null)
            {
                Console.WriteLine("Movie show not found.");
                return;
            }

            DisplayMovieShow(show);

            Console.Write(
                "Are you sure you want to delete this show? (Y/N): ");

            string? confirmation = Console.ReadLine();

            if (confirmation == null ||
                !confirmation.Trim().Equals(
                    "Y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Deletion cancelled.");
                return;
            }

            var filter =
                Builders<MovieShow>.Filter.Eq(
                    x => x.Id, show.Id);

            DeleteResult result =
                collection.DeleteOne(filter);

            if (result.DeletedCount > 0)
            {
                Console.WriteLine(
                    "Movie show deleted successfully.");
            }
            else
            {
                Console.WriteLine(
                    "Movie show could not be deleted.");
            }
        }

        // 12. Sort movies by ticket price
        static void SortMoviesByTicketPrice()
        {
            Console.WriteLine(
                "\n--- SORT MOVIES BY TICKET PRICE ---");

            Console.WriteLine("1. Low to High");
            Console.WriteLine("2. High to Low");

            int choice = ReadInt("Enter your choice: ");

            List<MovieShow> shows;

            if (choice == 1)
            {
                shows = collection.Find(
                        Builders<MovieShow>.Filter.Empty)
                    .SortBy(x => x.TicketPrice)
                    .ToList();
            }
            else if (choice == 2)
            {
                shows = collection.Find(
                        Builders<MovieShow>.Filter.Empty)
                    .SortByDescending(x => x.TicketPrice)
                    .ToList();
            }
            else
            {
                Console.WriteLine("Invalid sorting choice.");
                return;
            }

            if (shows.Count == 0)
            {
                Console.WriteLine("No movie shows found.");
                return;
            }

            foreach (MovieShow show in shows)
            {
                DisplayMovieShow(show);
            }
        }

        // 13. Display unique movie genres
        static void DisplayUniqueGenres()
        {
            Console.WriteLine(
                "\n--- UNIQUE MOVIE GENRES ---");

            List<string> genres =
                collection.Distinct<string>(
                    "genre",
                    Builders<MovieShow>.Filter.Empty)
                .ToList();

            if (genres.Count == 0)
            {
                Console.WriteLine("No genres found.");
                return;
            }

            int count = 1;

            foreach (string genre in genres)
            {
                Console.WriteLine(count + ". " + genre);
                count++;
            }

            Console.WriteLine(
                "Total unique genres: " + genres.Count);
        }
    }
}
