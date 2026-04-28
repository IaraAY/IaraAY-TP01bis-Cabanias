using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace TP01bis.Models{
    public class Cabania{
        public int ID, Capacidad;
        public string Nombre, Descripcion;
        public List<string> ListaFt, ListaAmbientes;
        public Cabania(int id, int capacidad, string nombre, string descripcion, List<string> fotos, List<string> ambientes){
            ID = id;
            Capacidad = capacidad;
            Nombre = nombre;
            Descripcion = descripcion;
            ListFt = fotos;
            ListaAmbientes = ambientes;
        }



    }
}