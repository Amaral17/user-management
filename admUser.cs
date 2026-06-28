public class AdmUser: Usuario
{
   public AdmUser(string nome, string email, string senha): base(nome, email, senha)
    {
        public override void ExibirInformacao()
        {
            Console.WriteLine("Usuário Administrador");
        }

        public void RedefinirSenha(Usuario usuario)
        {
            Console.WriteLine($"Senha do usuário: {usuario.Nome}, redefinida pelo admin: {Nome}");
        }
    }
}