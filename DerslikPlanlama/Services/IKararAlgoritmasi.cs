
using System.Collections.Generic;
using DerslikPlanlama.Models;

namespace DerslikPlanlama.Services
{
    public interface IKararAlgoritmasi
    {
       
        List<DersProgrami> OtomatikAtamaYap(int donemId);
    }
}