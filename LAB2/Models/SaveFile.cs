using System;

namespace Otus.Task1.Models
{
    [Serializable]
    public class SaveFile : GameStatus
    {
        public DateTime CreatedDate { get; set; }
        public DateTime? SaveDate { get; set; }
        public string FileName { get; set; }
    }
}
