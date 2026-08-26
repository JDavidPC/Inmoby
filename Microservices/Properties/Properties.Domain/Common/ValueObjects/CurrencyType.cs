using Properties.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Properties.Domain.Common.ValueObjects
{
    public sealed class CurrencyType
    {
        public string Code { get; }

        public static readonly CurrencyType COP = new CurrencyType("COP");
        public static readonly CurrencyType USD = new CurrencyType("USD");
        public static readonly CurrencyType EUR = new CurrencyType("EUR");

        public static IReadOnlyCollection<CurrencyType> _all => new List<CurrencyType> { COP, USD, EUR }.AsReadOnly();

        public static IReadOnlyCollection<CurrencyType> All => _all;

        public CurrencyType(string code)
        {
            Code = code;
        }
        public static CurrencyType FromCode(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                throw new BussinesRuleException("El codigo del tuoo de moneda es requerido");

            }
           string normalized = code.Trim()
                                   .ToUpper();
            
            CurrencyType? currencyType = _all.FirstOrDefault(c => c.Code == normalized);

            if (currencyType == null)
            {
                throw new BussinesRuleException("El tipo de moneda no es válido");
            }
            return currencyType;
        }

        public bool Equals(CurrencyType? other)
        {
            if (other is null)
            { 
                return false;
            }
            return Code == other.Code;
        }
    }
}
