using System;

namespace Otus.Task1.Models
{
    [Serializable]
    public class Item
    {
        public string Name { get; set; }

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value < 0)
                    throw new Exception("Quantity cannot be negative");
                _quantity = value;
            }
        }
    }
}
