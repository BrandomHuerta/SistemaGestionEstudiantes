using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionEstudiantes
{
    // Clase genérica Repositorio<T>
    public class Repositorio<T>
    {
        private T[] elementos;
        private int contador;

        public Repositorio(int capacidad)
        {
            elementos = new T[capacidad];
            contador = 0;
        }

        // Agregar un elemento
        public void Agregar(T item)
        {
            if (contador < elementos.Length)
            {
                elementos[contador] = item;
                contador++;
            }
            else
            {
                MessageBox.Show("El repositorio está lleno.");
            }
        }

        // Eliminar por índice
        public void Eliminar(int indice)
        {
            if (indice >= 0 && indice < contador)
            {
                for (int i = indice; i < contador - 1; i++)
                {
                    elementos[i] = elementos[i + 1];
                }
                contador--;
            }
            else
            {
                MessageBox.Show("Índice inválido.");
            }
        }

        // Listar todos los elementos
        public T[] ListarTodos()
        {
            T[] lista = new T[contador];
            for (int i = 0; i < contador; i++)
            {
                lista[i] = elementos[i];
            }
            return lista;
        }

        public int Count => contador;
    }
}
