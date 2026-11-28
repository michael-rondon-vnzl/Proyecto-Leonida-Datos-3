using System;
using System.Collections;
using System.Collections.Generic;

namespace ProyectoLeonida.TDAs
{
    public class PilaConBicola<T> : IEnumerable<T>
    {
        private readonly Bicola<T> _bicola;

        public int Cantidad => _bicola.Cantidad;
        public bool EstaVacia => _bicola.EstaVacia;

        public PilaConBicola()
        {
            _bicola = new Bicola<T>();
        }

        public void Apilar(T dato)
        {
            _bicola.InsertarAlFrente(dato);
        }

        public T Desapilar()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La Pila está vacía.");
            return _bicola.EliminarFrente();
        }

        public T Tope()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La Pila está vacía.");
            return _bicola.VerFrente();
        }

        public void Vaciar() => _bicola.Vaciar();

        public string[] Recorrer() => _bicola.Recorrer();

        public override string ToString() => $"Pila({Cantidad}) -> {_bicola}";

        public IEnumerator<T> GetEnumerator() => _bicola.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
