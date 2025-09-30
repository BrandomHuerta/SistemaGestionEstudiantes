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

        public Estudiante BuscarRecursivo(int id)
        {
            return BuscarRecursivoInterno(ListarTodos() as Estudiante[], id, 0);
        }

        private Estudiante BuscarRecursivoInterno(Estudiante[] lista, int id, int index)
        {
            if (lista == null || index >= lista.Length)
                return null;

            if (lista[index].Id == id)
                return lista[index];

            return BuscarRecursivoInterno(lista, id, index + 1);
        }

        public double CalcularPromedio()
        {
            Estudiante[] lista = ListarTodos() as Estudiante[];
            if (lista == null || lista.Length == 0)
            {
                throw new InvalidOperationException("No hay estudiantes registrados.");
            }

            double suma = 0;
            for (int i = 0; i < lista.Length; i++)
            {
                suma += lista[i].Calificacion;
            }
            return suma / lista.Length;
        }
    }
}
