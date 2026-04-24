using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.IO.Compression; // Sıkıştırma için
using System.Security.Cryptography; // AES için


public class VeriIsleyici
{
    // AES için 16 karakterlik (128 bit) bir anahtar. 
    // Gerçek projede bu gizli tutulur.
    private static readonly byte[] Anahtar = Encoding.UTF8.GetBytes("1234567890123456");
    private static readonly byte[] IV = Encoding.UTF8.GetBytes("6543210987654321");
    private const byte XOR_Sifresi = 0x42; // XOR işlemi için sabit bit

    // 1. SIKIŞTIRMA: Veriyi GZip ile küçültür
    public byte[] Sikistir(byte[] hamVeri)
    {
        using (var ms = new MemoryStream())
        {
            using (var gZip = new GZipStream(ms, CompressionMode.Compress))
            {
                gZip.Write(hamVeri, 0, hamVeri.Length);
            }
            return ms.ToArray();
        }
    }

    // 2. AES ŞİFRELEME: Veriyi kilitler
    public byte[] AES_Sifrele(byte[] veri)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Anahtar;
            aes.IV = IV;
            using (var sifreleyici = aes.CreateEncryptor())
            {
                return sifreleyici.TransformFinalBlock(veri, 0, veri.Length);
            }
        }
    }

    // 3. XOR ŞİFRELEME: Hızlı bir güvenlik katmanı ekler
    public byte[] XOR_Islemi(byte[] veri)
    {
        byte[] sonuc = new byte[veri.Length];
        for (int i = 0; i < veri.Length; i++)
        {
            sonuc[i] = (byte)(veri[i] ^ XOR_Sifresi);
        }
        return sonuc;
    }

    // 4. XOR ÇÖZME: (XOR'un özelliği; aynı anahtarla tekrar işleme sokarsan orijinal veri çıkar)
    public byte[] XOR_Coz(byte[] sifreliVeri)
    {
        return XOR_Islemi(sifreliVeri);
    }

    // 5. AES ŞİFRE ÇÖZME: Kilidi açar
    public byte[] AES_SifreCoz(byte[] sifreliVeri)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Anahtar;
            aes.IV = IV;
            using (var cozucu = aes.CreateDecryptor())
            {
                return cozucu.TransformFinalBlock(sifreliVeri, 0, sifreliVeri.Length);
            }
        }
    }

    // 6. SIKIŞTIRMAYI AÇMA: GZip poşetinden veriyi çıkarır
    public byte[] SikistirmayiAc(byte[] sikistirilmisVeri)
    {
        using (var msInput = new MemoryStream(sikistirilmisVeri))
        {
            using (var msOutput = new MemoryStream())
            {
                using (var gZip = new GZipStream(msInput, CompressionMode.Decompress))
                {
                    gZip.CopyTo(msOutput);
                }
                return msOutput.ToArray();
            }
        }
    }
}
