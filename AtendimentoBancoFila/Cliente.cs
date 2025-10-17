using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace AtendimentoBancoFila
{
    public class Cliente 
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public bool ehPrioritario { get; set; }

        public Cliente Proximo { get; set; }
        

        public Cliente (string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
            this.Proximo = null;

            if (idade > 59)
            {
                ehPrioritario = true;
            } else 
            {
                ehPrioritario = false;
            }
        }

        public override string ToString()
        {
            return $"Nome: {Nome}, Idade: {Idade}, Prioritario: " + (this.ehPrioritario ? "Sim" : "Nao");
        }
       
       
    }
}
