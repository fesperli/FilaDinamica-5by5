using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjFilaDinamica
{
    public class Fila
    {
        Pessoa h;
        Pessoa t;
        
        public void CriarFila()
        {

            Pessoa head = null;
            Pessoa tail = head;
        }

        public bool FilaVazia()
        {
            if (h == null)
                return true;
            else
                return false;
        }

        internal void InserirPessoa(Pessoa elemento)
        {
            if (FilaVazia())
            {
                h = elemento;
                t = elemento;
            }
            else
            {
                t.Proximo = elemento;
                t = elemento;
            }
        }

        public void RemoverPessoa()
        {
            if (FilaVazia())
            {
                Console.WriteLine("Fila Vazia\n");
            }
            else
            {
                h = h.Proximo;
                if (h == null)
                {
                    t = null;
                }
            }
        }
        internal int TamanhoFila()
        {
            int contador = 0;

            if (FilaVazia())
            {
                return contador;
            }
            else
            {
                Pessoa aux = h;
                do
                {
                    contador++;
                    aux = aux.Proximo;
                } while (aux != null);
            }

            return contador;
        }

        public void ImprimirFila()
        {
            if (FilaVazia())
            {
                Console.WriteLine("Fila Vazia\n");
            }
            else
            {
                Pessoa aux = h;
                while (aux != null)
                {
                    Console.WriteLine( aux.Nome);
                    

                    aux = aux.Proximo;
                }
            }
        }
    }
}
