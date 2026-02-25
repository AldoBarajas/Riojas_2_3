using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace Riojas_2_3
{
	public partial class Form1 : Form
	{
		// En lugar de DataTable, usamos una Lista de objetos "Persona"
		private List<Persona> listaPersonas;

		public Form1()
		{
			InitializeComponent();
			listaPersonas = new List<Persona>();

			btnCargar.Click += BtnCargar_Click;
			btnGuardar.Click += BtnGuardar_Click;
		}

		private void BtnCargar_Click(object sender, EventArgs e)
		{
			using (OpenFileDialog openFileDialog = new OpenFileDialog())
			{
				openFileDialog.Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*";
				openFileDialog.Title = "Seleccionar archivo JSON";

				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					CargarJSON(openFileDialog.FileName);
				}
			}
		}

		private void BtnGuardar_Click(object sender, EventArgs e)
		{
			if (listaPersonas == null || listaPersonas.Count == 0)
			{
				MessageBox.Show("No hay datos para guardar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			using (SaveFileDialog saveFileDialog = new SaveFileDialog())
			{
				saveFileDialog.Filter = "Archivos JSON (*.json)|*.json";
				saveFileDialog.Title = "Guardar archivo JSON";

				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					GuardarJSON(saveFileDialog.FileName);
				}
			}
		}

		private void CargarJSON(string rutaArchivo)
		{
			try
			{
				// Leemos todo el texto del archivo
				string jsonString = File.ReadAllText(rutaArchivo);

				// "Deserializamos": Convertimos el texto JSON a una Lista de objetos Persona
				listaPersonas = JsonSerializer.Deserialize<List<Persona>>(jsonString);

				// Enlazamos la lista al DataGridView (mostrará las propiedades como columnas)
				dataGridView1.DataSource = listaPersonas;

				MessageBox.Show("Archivo JSON cargado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error al leer el JSON. Asegúrate de que la estructura coincida con la clase.\nDetalle: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void GuardarJSON(string rutaArchivo)
		{
			try
			{
				// Configuramos las opciones para que el JSON se guarde con sangrías y saltos de línea (fácil de leer)
				var opciones = new JsonSerializerOptions { WriteIndented = true };

				// "Serializamos": Convertimos la Lista de Personas de vuelta a texto JSON
				string jsonString = JsonSerializer.Serialize(listaPersonas, opciones);

				// Guardamos el texto en el archivo
				File.WriteAllText(rutaArchivo, jsonString);

				MessageBox.Show("Archivo JSON guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ocurrió un error al guardar el JSON: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}

	// --- CLASE MODELO ---
	// Esta clase debe coincidir exactamente con la estructura de tu JSON
	public class Persona
	{
		public string Nombre { get; set; }
		public int Edad { get; set; }
		public string Ciudad { get; set; }
		public string Profesion { get; set; }
	}
}
