using System;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Otus.Task1.Models
{
    [Serializable]
    public class GameStatus
    {
        public string CurrentLocation { get; set; }

        [XmlElement("u")]
        [JsonPropertyName("u")]
        public User User { get; set; }

        public Item[] Items { get; set; }

        [XmlIgnore]
        [JsonIgnore]
        [NonSerialized]
        public (double, double) Coords;
    }
}
