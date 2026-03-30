using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace TP._2._1.Models
{
    public class Game
    {
        public int Id { get; set; }

        [DisplayName("Название игры")]
        public string Title { get; set; }

        [DisplayName("Жанр")]
        public string Genre { get; set; }

        [DisplayName("Цена (руб.)")]
        public decimal Price { get; set; }

        [DisplayName("Количество копий")]
        public int Copies { get; set; }

        [DisplayName("Дата выхода")]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }
    }
}
