namespace PracticaGit_Sara_Alonso
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona("Sara", 30);
            Salutador salutador = new Salutador();

            salutador.Saluda(persona);

        }
    }
}
