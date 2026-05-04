using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace TP01bis.Models{
    public class Complejo
    {
        private Dictionary<int, Cabania> ListaCabanias;
        public Complejo(){
            ListaCabanias  = new Dictionary<int, Cabania>();
            List<string> fotos1 = new List<string> {"Cabania1.png", "PiezaNoEmbrujada1.png", "Baño1.png", "Parrilla1.png"};
            List<string> ambientes1 = new List<string> {"Habitación acogedora matrimonial.", "Baño (sin separación de la habitación)", "Parrilla exterior (Timmy viene incluido)"};
            Cabania cabania1 = new Cabania(1, 5, "El Nido del Águila", "El Nido de Águila combina la calidez rústica con un diseño minimalista, natural y sumamente fotogénico, enfocado en el descanso y la conexión con el entorno.", fotos1, ambientes1);
            ListaCabanias.Add(1, cabania1);
            List<string> fotos2 = new List<string> {"Cabania2.png", "PiezaAstetik2.png", "Banio2.png", "Cocina2(noPrendeLuz).png"};
            List<string> ambientes2 = new List<string> {"Habitación romántica matrimonial (Barbie no incluida)", "Baño (el grifo no funciona; inodoro se desborda)", "Cocina (no prende la luz; ignore los gritos, es el gato)"};
            Cabania cabania2 = new Cabania(2, 2, "La Casa del Oso", "La Casa del Oso es una versión acogedora pero intensamente glamorosa y rosa del diseño de interiores, enfocándose en tonos pasteles, vibrantes y detalles lujosos.", fotos2, ambientes2);
            ListaCabanias.Add(2, cabania2);
            List<string> fotos3 = new List<string> {"Cabania3.png", "PiezaVonita3.png", "Banio3.png", "Sotane3.png"};
            List<string> ambientes3 = new List<string> {"Habitación única (Ignore gritos por auxilio, es Roberto)", "Baño (utilice únicamente el 3er inodoro si no quiere enfrentar la furia de Roberto)", "Sotano (Roberto hace pilates los sábados, no molestar)"};
            Cabania cabania3 = new Cabania(3, -1, "El recinto de la alegría", "El Recinto de la Alegría es un refugio acogedor inmerso en la naturaleza, diseñado para el descanso absoluto y la desconexión. Ofrece ambientes cálidos, equipamiento completo y vistas reparadoras, creando el entorno ideal para disfrutar en pareja o familia, donde cada detalle está pensado para renovar energías y vivir momentos inolvidables.", fotos3, ambientes3);
            ListaCabanias.Add(3, cabania3);
        }
        public Dictionary<int, Cabania> ListaCabaniass(){
            return ListaCabanias;
        }
    }
}
