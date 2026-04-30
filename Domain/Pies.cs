using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace Domain {
        [Table("Psy")]
        public class Pies {
                [Key]
                [XmlAttribute("PiesID")]
                public int PiesID { get; set; }
                [MaxLength(50)]

                [XmlAttribute("Imie")]
                public string Imie { get; set; } = "";
                [XmlAttribute("Waga")]
                public double Waga { get; set; }
                public override string ToString() {
                        return $"Imie: {Imie} | Waga: {Waga} kg";
                }
        }
}
