using System.Drawing;

namespace ProyectoLeonida.Modelos
{
    public class Pagina
    {
        public int Numero { get; set; }
        public Image Imagen { get; set; }
        public string Descripcion { get; set; }

        public Pagina() { }

        public Pagina(int numero, Image imagen, string descripcion)
        {
            Numero = numero;
            Imagen = imagen;
            Descripcion = descripcion;
        }

        public override string ToString()
        {
            string tieneImg = Imagen != null ? "Si" : "No";
            string descCorta = Descripcion ?? "";
            if (descCorta.Length > 60)
                descCorta = descCorta.Substring(0, 60) + "...";
            return $"Pag {Numero} | Imagen: {tieneImg} | {descCorta}";
        }
    }
}
