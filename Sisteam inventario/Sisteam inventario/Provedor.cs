using System;
using System.Collections.Generic;
using System.Text;

namespace Sisteam_inventario
{
    public class Provedor
    {
        public int ID { get; set; }
        public string Compañia { get; set; }
        public List <string> Categorias = new List<string>();
        public List<Provedor> Provedores = new List<Provedor>();
        public Provedor(int ID, string compañia, List<string> Categorias) 
        {
            this.ID = ID;
            this.Compañia = compañia;
            this.Categorias = Categorias;
            Provedores.Add(this);
        }
    }
}
