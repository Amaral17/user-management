public class regularuser : Usuario
    {
        public RegularUses(string nome, string email, string senha): base(nome, email, senha)
        {
        }

        public override void ExibirInformacao()
        {
            Console.WriteLine($"Usuário {Nome} e Email {Email}");
        }
    }