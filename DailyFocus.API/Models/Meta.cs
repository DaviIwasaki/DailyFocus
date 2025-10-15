using System;

namespace DailyFocus.API.Models
{
    public class Meta
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public DateTime Data { get; set; }
        public bool Concluida { get; set; }
    }
}
