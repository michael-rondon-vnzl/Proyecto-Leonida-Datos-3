using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ProyectoLeonida.TDAs
{
    public class Bicola<T> : IEnumerable<T>
    {
        private Nodo<T> _frente;
        private Nodo<T> _final;
        private int _cantidad;

        public int Cantidad => _cantidad;
        public bool EstaVacia => _cantidad == 0;

        public Nodo<T> Frente => _frente;
        public Nodo<T> Final => _final;

        public Bicola()
        {
            _frente = null;
            _final = null;
            _cantidad = 0;
        }

        public void InsertarAlFrente(T dato)
        {
            var nuevo = new Nodo<T>(dato);
            if (EstaVacia)
            {
                _frente = nuevo;
                _final = nuevo;
            }
            else
            {
                nuevo.Siguiente = _frente;
                _frente.Anterior = nuevo;
                _frente = nuevo;
            }
            _cantidad++;
        }

        public void InsertarAlFinal(T dato)
        {
            var nuevo = new Nodo<T>(dato);
            if (EstaVacia)
            {
                _frente = nuevo;
                _final = nuevo;
            }
            else
            {
                nuevo.Anterior = _final;
                _final.Siguiente = nuevo;
                _final = nuevo;
            }
            _cantidad++;
        }

        public T EliminarFrente()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La Bicola está vacía.");

            T dato = _frente.Dato;
            _frente = _frente.Siguiente;
            if (_frente != null)
                _frente.Anterior = null;
            else
                _final = null;

            _cantidad--;
            return dato;
        }

        public T EliminarFinal()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La Bicola está vacía.");

            T dato = _final.Dato;
            _final = _final.Anterior;
            if (_final != null)
                _final.Siguiente = null;
            else
                _frente = null;

            _cantidad--;
            return dato;
        }

        public T VerFrente()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La Bicola está vacía.");
            return _frente.Dato;
        }

        public T VerFinal()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La Bicola está vacía.");
            return _final.Dato;
        }

        public void Vaciar()
        {
            _frente = null;
            _final = null;
            _cantidad = 0;
        }

        public string[] Recorrer()
        {
            var resultado = new string[_cantidad];
            var actual = _frente;
            int i = 0;
            while (actual != null)
            {
                resultado[i++] = actual.Dato?.ToString() ?? "(null)";
                actual = actual.Siguiente;
            }
            return resultado;
        }

        public override string ToString()
        {
            if (EstaVacia) return "[Bicola vacía]";
            var sb = new StringBuilder();
            sb.Append("[Frente] ");
            var actual = _frente;
            while (actual != null)
            {
                sb.Append(actual.Dato);
                if (actual.Siguiente != null) sb.Append(" <-> ");
                actual = actual.Siguiente;
            }
            sb.Append(" [Final]");
            return sb.ToString();
        }

        public IEnumerator<T> GetEnumerator()
        {
            var actual = _frente;
            while (actual != null)
            {
                yield return actual.Dato;
                actual = actual.Siguiente;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
