using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendimentoBancoFila
{
    public class Fila
    {
        private Cliente Head { get; set; }

        private Cliente Tail { get; set; }

        public Fila()
        {
            Head = null;
            Tail = null;
        }

        public bool Vazia()
        {
            if (this.Head == null && this.Tail == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void Enfileirar(Cliente cliente) 
        {
            if (Vazia())
            {
                this.Head = cliente;
                this.Tail = cliente;
            }
            else
            {
                this.Head.Proximo = cliente;
                this.Tail.Proximo = cliente;
            }
        }

        public Cliente Desenfileirar()
        {
            if (Vazia())
            {
                return null;
            } else
            {
                Cliente aux = this.Head;
                this.Head = this.Head.Proximo;
                if (this.Head == null)
                {
                    this.Tail = null;
                }
                return aux;
            }
        }
        public void ExibirFila()
        {
            if (Vazia())
            {
                Console.WriteLine("Fila vazia!");
            } else
            {
                Cliente aux = this.Head;
                while (aux != null)
                {
                    Console.WriteLine(aux.ToString());
                    aux = aux.Proximo;
                }
            }
        }
    }
}