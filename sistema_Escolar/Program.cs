namespace sistema_Escolar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Producto obj = new Producto("aceite", 500.00, 50, 001);
            Producto obj1 = new Producto("arroz", 200.00, 100, 002);
            Producto obj2 = new Producto("frijoles", -75.00, -50, 003);

            obj.MostrarInformacion();
            Console.Write("\n");
            obj1.MostrarInformacion();
            Console.Write("\n");
            obj2.MostrarInformacion();
            Console.Write("\n");

            Console.Write("Ingrese la cantidad que desea vender para el producto 1:");
            int cantidad = Convert.ToInt32(Console.ReadLine());
            Console.Write("\n");
            obj.Vender(cantidad);
            Console.Write("\n");


            Console.Write("Ingrese la cantidad que desea vender para el producto 2:");
            int cantidad1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("\n");
            obj1.Vender(cantidad1);
            Console.Write("\n");

            Console.Write("Ingrese la cantidad que desea vender para el producto 3:");
            int cantidad2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("\n");
            obj2.Vender(cantidad2);
            Console.Write("\n");
            Console.Write("Ingrese la cantidad que desea reabastecer del producto 1:");
            int reabastecer = Convert.ToInt32(Console.ReadLine());
            Console.Write("\n");
            obj.reabastecer(reabastecer);
            Console.Write("\n");

            Console.Write("Ingrese la cantidad que desea reabastecer del producto 2:");
            int reabastecer1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("\n");
            obj1.reabastecer(reabastecer1);
            Console.Write("\n");

            Console.Write("Ingrese la cantidad que desea reabastecer del producto 3:");
            int reabastecer2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("\n");
            obj2.reabastecer(reabastecer2);
        }
    }
}
