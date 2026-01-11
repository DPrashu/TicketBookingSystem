namespace TicketBookingSystem
{
    using System.Collections.Generic;
    public class Genre
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int AgeLimit { get; set; }

        public Genre(string name,double price,int ageLimit)
        {
            Name = name;
            Price = price;
            AgeLimit = ageLimit;
        }
    }
    public static class GenreCollection
    {
        private static HashSet<Genre> _collection = new HashSet<Genre>();
        public static bool AddGenre(string name,double price,int ageLimit)
        {
            if(string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name must be provided");
            }

            if(price < 0)
            {
                throw new ArgumentException("Price cannot be negative");
            }

            if(ageLimit < 0)
            {
                throw new ArgumentException("Invalid input for age limit");
            }

            name = name.ToLower();
            Genre genre = new Genre(name, price, ageLimit);
            Genre? temp = _collection.FirstOrDefault(x => x.Name == name);

            if(temp == null)
            {
                _collection.Add(genre);
                return true;
            }

            return false;
        }

        public static bool RemoveGenre(string name)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name must be provided");
            }

            name = name.ToLower();
            Genre? temp = _collection.FirstOrDefault(temp => temp.Name == name);

            if(temp == null)
            {
                return false;
            }

            _collection.Remove(temp);
            return true;
        }

        public static Genre GetGenreObject(string name)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name must be provided");
            }

            name = name.ToLower();
            Genre? temp = _collection.FirstOrDefault(temp => temp.Name == name);
            return temp;
        }

        public static List<Genre> GetGenreList()
        {
            List<Genre> list = new List<Genre>();
            foreach(Genre genre in _collection)
            {
                list.Add(genre);
            }

            return list;
        }
    }
}
