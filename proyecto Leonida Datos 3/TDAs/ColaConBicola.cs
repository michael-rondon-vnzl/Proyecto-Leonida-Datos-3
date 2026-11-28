using System;
using System.Collections;
using System.Collections.Generic;

namespace ProyectoLeonida.TDAs
{
    public class ColaConBicola<T> : IEnumerable<T>
    {
        private readonly Bicola<T> _bicola;

        public int Cantidad => _bicola.Cantidad;
        public bool EstaVacia => _bicola.EstaVacia;

        public ColaConBicola()
        {
            _bicola = new Bicola<T>();
        }

        public void Encolar(T dato)
        {
            _bicola.InsertarAlFinal(dato);
        }

        public T Desencolar()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La Cola está vacía.");
            return _bicola.EliminarFrente();
        }

        public T Frente()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La Cola está vacía.");
            return _bicola.VerFrente();
        }

        public void Vaciar() => _bicola.Vaciar();

        public string[] Recorrer() => _bicola.Recorrer();

        public override string ToString() => $"Cola({Cantidad}) -> {_bicola}";

        public IEnumerator<T> GetEnumerator() => _bicola.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
