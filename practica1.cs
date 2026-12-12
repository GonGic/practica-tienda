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
