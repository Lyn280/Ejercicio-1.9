using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_1._9
{
    internal class ListaGenerica<T>
    {
        private T[] elementos;
        private int contador;

        public ListaGenerica(int tamaño)
        {
            elementos = new T[tamaño];
            contador = 0;
        }

        public void Agregar(T item)
        {
            if (contador < elementos.Length)
            {
                elementos[contador] = item;
                contador++;
            }
        }

        public void Eliminar(int indice)
        {
            if (indice >= 0 && indice < contador)
            {
                for (int i = indice; i < contador - 1; i++)
                    elementos[i] = elementos[i + 1];

                elementos[contador - 1] = default(T);
                contador--;
            }
        }

        public T[] ObtenerElementos()
        {
            T[] actual = new T[contador];
            Array.Copy(elementos, actual, contador);
            return actual;
        }

        public static int Buscar<U>(U[] arreglo, U valor)
        {
            for (int i = 0; i < arreglo.Length; i++)
                if (arreglo[i].Equals(valor))
                    return i;
            return -1;
        }

    }

}