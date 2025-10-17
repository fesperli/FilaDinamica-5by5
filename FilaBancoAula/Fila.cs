using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilaBancoAula
{
    internal class Fila
    {
        private Cliente Head { get; set; }
        private Cliente Tail { get; set; }

        public Fila() //metodo construtor cria o objeto
        {
            Head = null;
            Tail = null;
        }

        public bool Vazia()
        {
           if(this.Tail == null && this.Head == null)
               return true;
           else
               return false;
        }
        public void Enfileirar(Cliente c) 
        {
            if (Vazia())
            {
                this.Head = c;
                this.Tail = c;
            }
            else 
            {
                this.Tail.Proximo = c;
                this.Tail = c;
            }
        }
        public Cliente Desenfileirar()
        {
            if (Vazia())
                return null;
            else
            {
                Cliente aux = this.Head;
                this.Head = this.Head.Proximo;
                if (this.Head == null)
                    this.Tail = null;
                return aux;
            }

        } 
         public void ExibirFila()
        {
            if (Vazia())
                Console.WriteLine("Fila Vazia");
            else
            {
                Cliente aux = this.Head;
                while(aux != null)
                {
                    Console.WriteLine(aux.Nome);
                    Console.WriteLine(aux.ToString());
                    aux = aux.Proximo;
                }
            } 
        }
    }
}

