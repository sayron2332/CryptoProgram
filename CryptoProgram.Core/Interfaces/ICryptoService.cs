using CryptoProgram.Core.Dtos;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoProgram.Core.Interfaces
{
    public interface ICryptoService
    {
        public Task<IEnumerable<CoinDto>> GetTopCoinsAsync(int count);
        public Task<DetailedCoinDto> GetCoinByIdAsync(string Id);

    }
}
