using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NODO
{
    public class Program
    {
        static void Main(string[] args)
        {
            Nodo n14 = new Nodo(14);
            Nodo n10 = new Nodo(10);
            Nodo n15 = new Nodo(15);

            n14.Adyacente.Add(new Arista(n10, 65));
            n14.Adyacente.Add(new Arista(n15, 69));
        }
    }
}

class Nodo {
    public int ID { get; set; }
    public List<Arista> Adyacente { get; set; }
    public Nodo()
    {
        
    }
    public Nodo(int id)
    {
        ID = id;
        Adyacente = new List<Arista>();
    }
}
class Arista {

    public double Peso { get; set; }
    public Nodo Destino { get; set; }
    public Arista()
    {
        
    }
    public Arista(Nodo destino, double peso)
    {
        Destino = destino;
        Peso = peso;
    }
}
