using System;
using System.Collections.Generic;
using System.Text;

namespace FourStore.Ul.Handlers
{
    public class LoginHandler
    {
        private readonly UsuarioService _service;

        public LoginHandler()
        {
            _service = new UsuarioService();
        }

        public bool Executar(string usuario, string senha)
        {
            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(senha))
            {
                throw new Exception("Preencha todos os campos.");
            }

            var resultado = _service.Login(usuario, senha);

            return resultado != null;
        }

        internal bool Executar(object text1, string text2)
        {
            throw new NotImplementedException();
        }
    }

}
