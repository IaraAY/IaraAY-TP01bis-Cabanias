using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace TP01bis.Models{
    public class Complejo
    {
        Dictionary<Cabania, int> ListaCabanias = new Dictionary<string, int>();
        int id = 067;
    int capacidad = 5;
    string nombre = "LA cabaña";
    string descripcion = "muy muy linda y acojedora. 10/10, super recomendada.";
    List<string>Fotitos = new List<string>();
    Fotitos.Add(Cabania67FotoA);
    Fotitos.Add(Cabania67FotoB);
    List<string>AmbientesCabania = new List<string>();
    AmbientesCabania.Add(Living);
    AmbientesCabania.Add(Cocina);
    AmbientesCabania.Add(Habitación);
    Cabania Cabania1 = new Cabania(id, capacidad, nombre, descripción, Fotitos, AmbientesCabania);
    ListaCabanias.Add(id, Cabania1); 
    }
}
