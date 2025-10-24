using System;

namespace BernardBawakA7.Models
{
    /// <summary>
    /// This class represents a single car from our JSON file
    /// It's basically a blue print for creating car objects
    /// </summary>
    public class Car : IComparable<Car>
    {
        // These are all the properties a car has - Make, Model, Year, etc.
        public string Make { get; set; } = string.Empty;           // Like "Ford" or "Honda"
        public string Model { get; set; } = string.Empty;          // Like "Focus" or "Accord"
        public int Year { get; set; }                              // The year the car was made
        public decimal Price { get; set; }                          // How much the car costs
        public string Color { get; set; } = string.Empty;          // The color of the car
        public int Cylinders { get; set; }                         // Engine cylinder count
        public int Mileage { get; set; }                           // How many miles on the car

        // This method tells the program how to display a car in the list
        public override string ToString()
        {
            return $"Make: {Make}, Model: {Model}, Price: {Price}, Mileage: {Mileage}, Color: {Color}";
        }

        /// <summary>
        /// This method lets the car sort itself by Make automatically
        /// When we call _cars.Sort(), it uses this to figure out which car comes first
        /// </summary>
        public int CompareTo(Car? other)
        {
            // Safety check - if we're comparing to nothing, just say we're bigger
            if (other == null) return 1;
            
            // Compare the Make alphabetically (A comes before Z)
            // OrdinalIgnoreCase means "A" and "a" are treated the same
            return string.Compare(Make, other.Make, StringComparison.OrdinalIgnoreCase);
        }
    }
}

