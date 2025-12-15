using RemoteManager.Models;
using System.Security.Cryptography;
using System.Text.Json;

namespace RemoteManager.Helpers
{
 
    public interface ISecureDefinitionStore
    {
        string Message { get; }
        List<ServerDefinition> Definitions { get; }

        bool TryLoadFile(string file, string password);
        bool TrySaveFile(string file, string password, List<ServerDefinition> definitions);
    }

    internal class SecureDefinitionStore : ISecureDefinitionStore
    {
        private const int SaltSize = 16;
        private const int KeySize = 32; // 256 bits for AES-256
        private const int Iterations = 100000;

        public string Message { get; private set; }
        public List<ServerDefinition> Definitions { get; private set; } = new List<ServerDefinition>();

        // ===================================================================
        // 📚 LOAD METHOD
        // ===================================================================

        public bool TryLoadFile(string file, string password)
        {
            Definitions = new List<ServerDefinition>(); // Reset data on load attempt

            if (!File.Exists(file))
            {
                Message = $"File not found at: {file}";
                return false;
            }

            try
            {
                // 1. Read the encrypted content from the file
                byte[] fileBytes = File.ReadAllBytes(file);

                // 2. Extract Salt and IV (Initialization Vector) from the start of the file
                if (fileBytes.Length < SaltSize + KeySize) // IV is KeySize for AES
                {
                    Message = "File content is corrupted or invalid.";
                    return false;
                }

                byte[] salt = new byte[SaltSize];
                Array.Copy(fileBytes, 0, salt, 0, SaltSize);

                byte[] iv = new byte[KeySize];
                Array.Copy(fileBytes, SaltSize, iv, 0, KeySize);

                byte[] encryptedData = new byte[fileBytes.Length - SaltSize - KeySize];
                Array.Copy(fileBytes, SaltSize + KeySize, encryptedData, 0, encryptedData.Length);

                // 3. Derive Key from Password using the extracted Salt
                using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                {
                    byte[] key = deriveBytes.GetBytes(KeySize);

                    // 4. Decrypt the data
                    string jsonContent = DecryptAes(encryptedData, key, iv);

                    // 5. Deserialize the JSON content
                    var loadedDefinitions = JsonSerializer.Deserialize<List<ServerDefinition>>(jsonContent);
                    if (loadedDefinitions == null)
                    {
                        Message = "Decryption successful, but JSON data is invalid or empty.";
                        return false;
                    }

                    Definitions = loadedDefinitions;
                    Message = $"Successfully loaded {Definitions.Count} server definitions.";
                    return true;
                }
            }
            catch (CryptographicException)
            {
                // This is the most common error for a wrong password
                Message = "Decryption failed. The password provided is incorrect.";
                return false;
            }
            catch (JsonException)
            {
                Message = "File corrupted: The decrypted data is not valid JSON.";
                return false;
            }
            catch (Exception ex)
            {
                Message = $"An unexpected error occurred during loading: {ex.Message}";
                return false;
            }
        }

        // ===================================================================
        // 💾 SAVE METHOD
        // ===================================================================

        public bool TrySaveFile(string file, string password, List<ServerDefinition> definitions)
        {
            try
            {
                // 1. Serialize the definitions to JSON
                string jsonContent = JsonSerializer.Serialize(definitions, new JsonSerializerOptions { WriteIndented = true });

                // 2. Generate new Salt and Key
                byte[] salt = GenerateRandomBytes(SaltSize);

                // 3. Derive Key from Password using the new Salt
                using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                {
                    byte[] key = deriveBytes.GetBytes(KeySize);

                    // 4. Encrypt the data
                    (byte[] encryptedData, byte[] iv) = EncryptAes(jsonContent, key);

                    // 5. Combine Salt, IV, and Encrypted Data for writing to file
                    // Structure: [Salt (16 bytes)] + [IV (32 bytes)] + [Encrypted Data]
                    byte[] fileContent = new byte[SaltSize + iv.Length + encryptedData.Length];
                    Buffer.BlockCopy(salt, 0, fileContent, 0, SaltSize);
                    Buffer.BlockCopy(iv, 0, fileContent, SaltSize, iv.Length);
                    Buffer.BlockCopy(encryptedData, 0, fileContent, SaltSize + iv.Length, encryptedData.Length);

                    // 6. Write the combined bytes to the file
                    File.WriteAllBytes(file, fileContent);
                }

                Message = $"Successfully saved {definitions.Count} server definitions to '{file}'.";
                return true;
            }
            catch (Exception ex)
            {
                Message = $"Error saving file: {ex.Message}";
                return false;
            }
        }

        // ===================================================================
        // 🔒 PRIVATE SECURITY HELPERS
        // ===================================================================

        private static byte[] GenerateRandomBytes(int length)
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] bytes = new byte[length];
                rng.GetBytes(bytes);
                return bytes;
            }
        }

        private static (byte[] encryptedData, byte[] iv) EncryptAes(string plainText, byte[] key)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                // IV will be generated automatically upon creation
                byte[] iv = aesAlg.IV;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, iv);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                        byte[] encryptedData = msEncrypt.ToArray();
                        return (encryptedData, iv);
                    }
                }
            }
        }

        private static string DecryptAes(byte[] cipherText, byte[] key, byte[] iv)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                aesAlg.IV = iv;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }
    }
}