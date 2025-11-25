using exccc.Entites.Enums;

namespace exccc.Entites
{
     abstract class Shape
    {
        public Color Color { get; set; }

    

        public Shape(Color color)
        {
            Color = color;
        }

        public abstract double Area(); /*para declarar que essa classe é abstrata e que o método Area tbm é abstrato */
    }
}
