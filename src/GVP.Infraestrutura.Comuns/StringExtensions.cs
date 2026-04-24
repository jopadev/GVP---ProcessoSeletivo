using System.Text.RegularExpressions;

namespace GVP.Infraestrutura.Comuns
{
    public static class StringExtensions
    {
        public static string LimparString(this string input)
        {
            input = Regex.Replace(input, @"[^a-zA-Z0-9áéíóúÁÉÍÓÚçÇ ]", "");
            return Regex.Replace(input, @"[^a-zA-Z0-9]", "");
        }

        public static string FormatarPlacaPadraoAntigo(this string placa)
        {
            if (string.IsNullOrEmpty(placa)) return string.Empty;

            placa = placa.LimparString().ToUpper();

            if (placa.Length != 7)
                throw new ArgumentException("A placa deve conter exatamente 7 caracteres.");

            return Regex.Replace(placa, @"^([A-Z]{3})(\d{4})$", "$1-$2");
        }

        public static string FormatarCPF(this string cpf)
        {
            if (string.IsNullOrEmpty(cpf))
                return string.Empty;

            cpf = cpf.LimparString();

            if (cpf.Length != 11 || !cpf.All(char.IsDigit))
                throw new ArgumentException("O CPF deve conter 11 dígitos.");

            return Convert.ToUInt64(cpf).ToString(@"000\.000\.000\-00");
        }
    }
}
