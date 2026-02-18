using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Archivos_secuenciales_indexados
{
    internal class ManejadorIndexado
    {
        private string archivoDatos = "inventario.dat";
        private string archivoIndice = "indices.txt";
        private Dictionary<string, long> indices = new Dictionary<string, long>();

        public ManejadorIndexado()
        {
            CargarIndices();
        }

        private void CargarIndices()
        {
            indices.Clear();
            if (File.Exists(archivoIndice))
            {
                using (StreamReader sr = new StreamReader(archivoIndice))
                {
                    string linea;
                    while ((linea = sr.ReadLine()) != null)
                    {
                        string[] partes = linea.Split('|');
                        indices[partes[0]] = long.Parse(partes[1]);
                    }
                }
            }
        }
        public void AgregarProducto(string codigo, string nombre, string precio)
        {
            if (indices.ContainsKey(codigo))
            {
                MessageBox.Show("Error: Ya existe un producto con ese Código.");
                return;
            }
            using (FileStream fs = new FileStream(archivoDatos, FileMode.Append, FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                long posicionActual = fs.Position;
                sw.WriteLine($"{codigo}|{nombre}|{precio}");
                indices.Add(codigo, posicionActual);
                File.AppendAllText(archivoIndice, $"{codigo}|{posicionActual}{Environment.NewLine}");
            }
        }
        public string BuscarProducto(string codigo)
        {
            if (!indices.ContainsKey(codigo)) return null;

            long posicion = indices[codigo];
            using (FileStream fs = new FileStream(archivoDatos, FileMode.Open, FileAccess.Read))
            using (StreamReader sr = new StreamReader(fs))
            {
                fs.Seek(posicion, SeekOrigin.Begin);
                return sr.ReadLine();
            }
        }
        public void EliminarProducto(string codigo)
        {
            if (indices.ContainsKey(codigo))
            {
                indices.Remove(codigo);
                ReescribirIndices();
                MessageBox.Show("Producto eliminado (Índice actualizado).");
            }
            else
            {
                MessageBox.Show("Código no encontrado.");
            }
        }

        private void ReescribirIndices()
        {
            using (StreamWriter sw = new StreamWriter(archivoIndice))
            {
                foreach (var item in indices)
                {
                    sw.WriteLine($"{item.Key}|{item.Value}");
                }
            }
        }
        public void LlenarLista(ListBox lista)
        {
            lista.Items.Clear();
            foreach (var codigo in indices.Keys)
            {
                string datos = BuscarProducto(codigo);
                if (datos != null) lista.Items.Add(datos);
            }
        }
    }
}

