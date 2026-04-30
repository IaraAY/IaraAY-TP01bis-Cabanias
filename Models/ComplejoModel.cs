using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace TP01bis.Models{
    public class Complejo
    {
        private Dictionary<Cabania, int> ListaCabanias;
        public Complejo(){
            ListaCabanias  = new Dictionary<string, int>();
            List<string> fotos1 = new List<string> {"Cabania1.png", "PiezaNoEmbrujada1.png", "Baño1.png", "Parrilla1"};
            List<string> ambientes1 = new List<string> {"Habitación acogedora matrimonial.", "Baño (sin separación de la habitación)", "Parrilla exterior"};
            Cabania cabania1 = new Cabania(1, 5, "El Nido del Águila", "El Nido de Águila combina la calidez rústica con un diseño minimalista, natural y sumamente fotogénico, enfocado en el descanso y la conexión con el entorno.", fotos1, ambientes1);
            ListaCabanias.Add(1, cabania1);
            List<string> fotos2 = new List<string> {"Cabania2.png", "PiezaAstetik2.png", "Banio2.png", "Cocina2(noPrendeLuz).png"};
            List<string> ambientes2 = new List<string> {"Habitación romántica matrimonial (Barbie no incluida)", "Baño (el grifo no funciona)", "Cocina (no prende la luz)"};
            Cabania cabania2 = new Cabania(2, 2, "La Casa del Oso", "La Casa del Oso es una versión acogedora pero intensamente glamorosa y rosa del diseño de interiores, enfocándose en tonos pasteles, vibrantes y detalles lujosos.", fotos2, ambientes2);
            ListaCabanias.Add(2, cabania2);
        }
        public Dictionary<Cabania, int> ListaCabaniass(){
            return ListaCabanias;
        }
    }
}
