using System;
using System.Collections.Generic;
using System.Text;

namespace sistema_Escolar
{
    internal class Producto
    {

        private string _nombre;
        private double _precio;
        private int _existencia;
        private int _codigo;


        public string Nombre
        {
            get
            {
                return _nombre;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("El nombre no puede ser nulo o vacío.");
                    return;
                }

                _nombre = value;
            }
        }

        public double Precio
        {
            get { return _precio; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("El precio debe ser mayor que cero.");
                    return;
                }

                _precio = value;
            }
        }

        public int Existencia
        {
            get { return _existencia; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("La existencia no puede ser negativa.");
                    return;
                }

                _existencia = value;
            }
        }

        public int Codigo
        {
            get 
            { 
                
                return _codigo;
            
            }

            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("El código debe ser mayor que cero.");
                    return;
                }
                _codigo = value;
            }
        }

        public Producto()
        {

        }

        public Producto(string nombre, double precio, int existencia, int codigo)
        {
            this.Nombre = nombre;
            this.Precio = precio;
            this.Existencia = existencia;
            this.Codigo = codigo;
        }


        public void MostrarInformacion()
        {
            Console.WriteLine("======Información del Producto======\n");
            Console.WriteLine("Código: " + Codigo);
            Console.WriteLine("Nombre: " + Nombre);
            Console.WriteLine("Precio: " + Precio);
            Console.WriteLine("Existencia: " + Existencia);
          
        }


        public void Vender(int cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("La cantidad a vender debe ser mayor que cero.");
                return;
            }
            if (cantidad > Existencia)
            {
                Console.WriteLine("No hay suficiente existencia para vender la cantidad solicitada.");
                return;
            }
            Existencia -= cantidad;
            Console.WriteLine($"Se han vendido {cantidad} unidades del producto {Nombre}. Nueva existencia: {Existencia}");
        }

        public void reabastecer(int cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("La cantidad a reabastecer debe ser mayor que cero.");
                return;
            }
            Existencia += cantidad;
            Console.WriteLine($"Se han reabastecido {cantidad} unidades del producto {Nombre}. Nueva existencia: {Existencia}");
        }


    }
}
