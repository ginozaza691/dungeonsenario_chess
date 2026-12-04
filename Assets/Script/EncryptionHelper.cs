using System;
using System.Text;
using UnityEngine;

public static class EncryptionHelper
{
    // กุญแจลับสำหรับเข้ารหัส (ห้ามบอกผู้เล่นเด็ดขาด!)
    private static string secretKey = "MySecret@GameKey_2026"; 

    public static string Encrypt(string plainText)
    {
        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        byte[] keyBytes = Encoding.UTF8.GetBytes(secretKey);

        for (int i = 0; i < plainBytes.Length; i++)
        {
            plainBytes[i] = (byte)(plainBytes[i] ^ keyBytes[i % keyBytes.Length]);
        }
        return Convert.ToBase64String(plainBytes);
    }

    public static string Decrypt(string encryptedText)
    {
        byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
        byte[] keyBytes = Encoding.UTF8.GetBytes(secretKey);

        for (int i = 0; i < encryptedBytes.Length; i++)
        {
            encryptedBytes[i] = (byte)(encryptedBytes[i] ^ keyBytes[i % keyBytes.Length]);
        }
        return Encoding.UTF8.GetString(encryptedBytes);
    }
}