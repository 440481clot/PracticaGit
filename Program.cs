namespace PracticaGit_Sara_Alonso
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona("Sara");
            Salutador salutador = new Salutador();

            salutador.Saluda(persona);

        }
    }
}
