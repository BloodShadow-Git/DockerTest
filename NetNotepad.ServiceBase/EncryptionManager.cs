using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace NetNotepad.ServiceBase
{
    public static class EncryptionManager
    {
        public const string Algorithm = SecurityAlgorithms.MlDsa65;

        public static (AsymmetricSecurityKey, IDisposable?) CreateKey(byte[] pem)
        {
#pragma warning disable
            MLDsa mLDsa = MLDsa.ImportFromPem(Encoding.ASCII.GetString(pem));
#pragma warning restore
            return (new MlDsaSecurityKey(mLDsa), mLDsa);
        }
    }
}