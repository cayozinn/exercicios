using System;

using ProgramacaoDoZero.Results;
{

}
public class UsuarioService
{
	public LoginResult Login(string email, string senha)
	{
		var result = new LoginResult();

		var usuarioRepository = new UsuarioRepository();
		var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

		if (usuario != null)
		{
			//usuário existe
		}
		else
		{
            //usuário não existe
			result.sucesso = false;
			result.mensagem = "Usuário ou senha inválidos";
        }

		return result;
    }

	public CadastroResult Cadastro(string nome, string sobrenome, string telefone, string email, string genero, string senha)
	{
		var result = new CadastroResult();

		return result;
    }

	public EsqueceuSenhaResult EsqueceuSenha(string email)
	{
		var result = new EsqueceuSenhaResult();

        return result;
    }
}
