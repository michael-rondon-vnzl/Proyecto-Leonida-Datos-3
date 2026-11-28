namespace ProyectoLeonida.TDAs
{
    public class Nodo<T>
    {
        public T Dato { get; set; }

        public Nodo<T> Anterior { get; set; }
        public Nodo<T> Siguiente { get; set; }

        public Nodo(T dato)
        {
            Dato = dato;
            Anterior = null;
            Siguiente = null;
        }

        public Nodo(T dato, Nodo<T> anterior, Nodo<T> siguiente)
        {
            Dato = dato;
            Anterior = anterior;
            Siguiente = siguiente;
        }

        public override string ToString() => Dato?.ToString() ?? "(null)";
    }
}
