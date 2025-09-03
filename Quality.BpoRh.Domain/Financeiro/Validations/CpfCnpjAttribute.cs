using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Quality.BpoRh.Domain.Financeiro.Validations
{
    [AttributeUsage(AttributeTargets.Property)]
    public class CpfCnpjAttribute : ValidationAttribute
    {
        public bool AllowEmpty { get; set; } = false;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var s = (value as string)?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(s)) return AllowEmpty ? ValidationResult.Success : new ValidationResult("Documento é obrigatório.");

            var digits = new string(s.Where(char.IsDigit).ToArray());
            if (digits.Length == 11 && ValidaCPF(digits)) return ValidationResult.Success;
            if (digits.Length == 14 && ValidaCNPJ(digits)) return ValidationResult.Success;
            return new ValidationResult("CPF/CNPJ inválido.");
        }

        private bool ValidaCPF(string cpf)
        {
            if (cpf.Distinct().Count() == 1) return false;
            int[] mult1 = {10,9,8,7,6,5,4,3,2}, mult2 = {11,10,9,8,7,6,5,4,3,2};
            string temp = cpf[..9];
            int soma = 0;
            for (int i=0; i<9; i++) soma += int.Parse(temp[i].ToString()) * mult1[i];
            int resto = soma % 11; int dig1 = resto < 2 ? 0 : 11 - resto;
            temp += dig1.ToString(); soma = 0;
            for (int i=0;i<10;i++) soma += int.Parse(temp[i].ToString()) * mult2[i];
            resto = soma % 11; int dig2 = resto < 2 ? 0 : 11 - resto;
            return cpf.EndsWith($"{dig1}{dig2}");
        }

        private bool ValidaCNPJ(string cnpj)
        {
            if (cnpj.Distinct().Count() == 1) return false;
            int[] mult1 = {5,4,3,2,9,8,7,6,5,4,3,2}, mult2 = {6,5,4,3,2,9,8,7,6,5,4,3,2};
            string temp = cnpj[..12];
            int soma = 0;
            for (int i=0; i<12; i++) soma += int.Parse(temp[i].ToString()) * mult1[i];
            int resto = soma % 11; int dig1 = resto < 2 ? 0 : 11 - resto;
            temp += dig1.ToString(); soma = 0;
            for (int i=0;i<13;i++) soma += int.Parse(temp[i].ToString()) * mult2[i];
            resto = soma % 11; int dig2 = resto < 2 ? 0 : 11 - resto;
            return cnpj.EndsWith($"{dig1}{dig2}");
        }
    }
}
