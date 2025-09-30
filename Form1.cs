using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionEstudiantes
{
    public partial class Form1 : Form
    {
        private Repositorio<Estudiante> repo = new Repositorio<Estudiante>(10);

        public Form1()
        {
            InitializeComponent();
        }
        // Método recursivo para buscar estudiante por Id
        private Estudiante BuscarRecursivo(Estudiante[] lista, int id, int index = 0)
        {
            if (index >= lista.Length) return null; // no encontrado
            if (lista[index].Id == id) return lista[index]; // encontrado
            return BuscarRecursivo(lista, id, index + 1); // llamada recursiva
        }

        // Botón Agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);
            string nombre = txtNombre.Text;
            int edad = int.Parse(txtEdad.Text);
            double cal = double.Parse(txtCalificacion.Text);

            repo.Agregar(new Estudiante(id, nombre, edad, cal));
            MessageBox.Show("Estudiante agregado.");
            RefrescarGrid();
        }

        // Botón Mostrar todos
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            RefrescarGrid();
        }

        // Botón Buscar recursivo
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtBuscarId.Text);
            Estudiante encontrado = BuscarRecursivo(repo.ListarTodos(), id);
            if (encontrado != null)
            {
                MessageBox.Show($"Encontrado: {encontrado.Nombre}, Calificación: {encontrado.Calificacion}");
            }
            else
            {
                MessageBox.Show("Estudiante no encontrado.");
            }
        }

        // Botón Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int indice = int.Parse(txtIndiceEliminar.Text);
            repo.Eliminar(indice);
            RefrescarGrid();
        }

        // Botón Promedio
        private void btnPromedio_Click(object sender, EventArgs e)
        {
            Estudiante[] lista = repo.ListarTodos();
            if (lista.Length == 0)
            {
                MessageBox.Show("No hay estudiantes registrados.");
                return;
            }

            double suma = 0;
            for (int i = 0; i < lista.Length; i++)
            {
                suma += lista[i].Calificacion;
            }
            double promedio = suma / lista.Length;

            MessageBox.Show($"Promedio general: {promedio:F2}");
        }

        // Refrescar DataGridView
        private void RefrescarGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = repo.ListarTodos();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
