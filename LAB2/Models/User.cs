using System;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Otus.Task1.Models
{
    [Serializable]
    public class User
    {
        [XmlAttribute("level")]
        public int Level { get; set; }

        public string Name { get; set; }

        [XmlIgnore]
        [JsonIgnore]
        public Gender Gender { get; set; }

        [XmlElement("Gender")]
        [JsonPropertyName("gender")]
        public string GenderValue
        {
            get => Gender == Gender.Male ? "m" : Gender == Gender.Female ? "f" : "";
            set => Gender = value == "m" ? Gender.Male : value == "f" ? Gender.Female : Gender.None;
        }
    }
}
