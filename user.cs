public abstract class User
{
    public strinng Nome {get; set;}
    public string Email {get; set;}
    public string Senha {get; set;}

    public user(string nome, string emai, string senha)
    {
        Nome = nome;
        Email = Email;
        Senha = senha;
    }

    private void DefinirSenha(string senha)
    {
        if(senha.lenght >= 6)
        {
            Senha = senha;
        }
        else
        {
            console.WriteLine("a senha deve ter ao menos 6 caracteres")
        }
    }
    public abstract void ExibirInformação();
}