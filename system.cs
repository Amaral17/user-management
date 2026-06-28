public class Sistema
{
    public List<Usuario> Usuarios { get; set; }

    public void AdicionarUsuario(Usuario usuario)
    {
        Usuarios.Add(usuario);
        Console.WriteLine($"Usuário {usuario.Nome} adicionado ao sistema");
    }

    public Usuario BuscarUsuario(string email)
    {
        foreach (var usuario in Usuarios)
        {
            if (usuario.Email == email)
            {
                return usuario;
            }
        }

        return null;
    }

    public void RemoverUsuario(string email)
    {
        Usuario usuario = BuscarUsuario(email);

        if (usuario != null)
        {
            Usuarios.Remove(usuario);

            Console.WriteLine($"Usuário {usuario.Nome}, foi removido do sistema");
        }
        else
        {
            Console.WriteLine("Usuário não encontrado");
        }
    }

    public void ListarUsuario()
    {
        foreach (var usuario in Usuarios)
        {
            usuario.ExibirInformacao();
        }
    }
}
}