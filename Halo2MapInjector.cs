using System;
using System.IO;
using System.Security.Cryptography;

// RickRed7 Ghost IP: Halo 2 Map Injection & Signature Rehash
public class MapProcessor 
{
    public void InjectWeaponMeta(string mapPath, byte[] weaponData)
    {
        using (FileStream fs = new FileStream(mapPath, FileMode.Open, FileAccess.ReadWrite))
        {
            // Standard Halo 2 Meta Offset for Weapon Definitions
            fs.Seek(0x44, SeekOrigin.Begin); 
            fs.Write(weaponData, 0, weaponData.Length);
            
            // Re-sign the map to satisfy original Xbox security checks
            byte[] newSignature = GenerateXboxSignature(fs);
            fs.Seek(-20, SeekOrigin.End);
            fs.Write(newSignature, 0, 20);
        }
        Console.WriteLine("Injection Complete. Signature Rehashed.");
    }

    private byte[] GenerateXboxSignature(Stream stream)
    {
        using (SHA1 sha1 = SHA1.Create())
        {
            stream.Position = 0;
            return sha1.ComputeHash(stream);
        }
    }
}
