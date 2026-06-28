internal class Program
    {
        static void Main(string[] args)
        {
            Sistema sistema = new Sistema();

            UsuarioAdmin usuarioAdmin = new UsuarioAdmin(
                "Willian",
                "will@email.com",
                "123456"
            );

            UsuarioComum usuarioComum = new UsuarioComum(
                "Ana",
                "ana@gmail.com",
                "teste123456"
            );

            sistema.AdicionarUsuario(usuarioComum);
            sistema.AdicionarUsuario(usuarioAdmin);

            sistema.ListarUsuario();
        }
    }