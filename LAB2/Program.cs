using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Xml.Serialization;
using Otus.Task1.Models;

namespace Otus.Task1
{
    class Program
    {
        static void SerializeBinary(SaveFile sf)
        {
            using var fs = new FileStream("save.bin", FileMode.Create);

#pragma warning disable SYSLIB0011
            var formatter = new BinaryFormatter();
            formatter.Serialize(fs, sf);
#pragma warning restore SYSLIB0011
        }

        static void SerializeJson(SaveFile sf)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            var json = JsonSerializer.Serialize(sf, options);
            File.WriteAllText("save.json", json, Encoding.UTF8);
        }

        static void SerializeXml(SaveFile sf)
        {
            var serializer = new XmlSerializer(typeof(SaveFile));
            using var fs = new FileStream("save.xml", FileMode.Create);
            serializer.Serialize(fs, sf);
        }

        static SaveFile GenerateValid()
        {
            return new SaveFile
            {
                CurrentLocation = "Dungeon",
                User = new User
                {
                    Level = 10,
                    Name = "Пушкин",
                    Gender = Gender.Male
                },
                Items = new[]
                {
                    new Item { Name = "Sword", Quantity = 2 }
                },
                Coords = (123.4, 567.8),
                CreatedDate = DateTime.Now,
                FileName = "save_valid"
            };
        }

        static SaveFile GenerateInvalid()
        {
            return new SaveFile
            {
                CurrentLocation = "Forest",
                User = new User
                {
                    Level = 3,
                    Name = "Ivan",
                    Gender = Gender.Female
                },
                Items = new[]
                {
                    new Item { Name = "Stick", Quantity = -1 }
                },
                Coords = (11.1, 22.2),
                CreatedDate = DateTime.Now,
                FileName = "save_invalid"
            };
        }

        static void Main(string[] args)
        {
            try
            {
                var valid = GenerateValid();
                SerializeBinary(valid);
                SerializeJson(valid);
                SerializeXml(valid);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            try
            {
                var invalid = GenerateInvalid();
                SerializeBinary(invalid);
                SerializeJson(invalid);
                SerializeXml(invalid);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            Console.ReadLine();
        }
    }
}
