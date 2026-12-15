using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using RSA = WolfSodium.RSA;
using Random = WolfSodium.Random;

namespace WSSimplifiedArweaveSDK.RSAPSSHelper
{
    public static class CurrentRSAOpsHelper
    {
        public static Byte[] SignData(Byte[] Data, IntPtr RSAStruct) 
        {
            IntPtr RNGStruct = Random.InitRandom();
            Byte[] Signature = RSA.SignPSS(Data, RSA.GetHashType(), RSA.GetMGFType(), RSAStruct, RNGStruct);

            Random.FreeRNG(RNGStruct);

            return Signature;
        }

        
    }
}
