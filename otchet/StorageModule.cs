using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otchet
{
        public static class StorageModule
        {
            private static readonly string LogFilePath = "burnout_history.txt";

            public static void SaveResultToLog(string reportText)
            {
                try
                {
                    // формируем запись с текущей датой и временем
                    string logEntry = $"========================================\r\n" +
                                      $"Дата анализа: {DateTime.Now:dd.MM.yyyy HH:mm:ss}\r\n" +
                                      $"{reportText}\r\n" +
                                      $"========================================\r\n\r\n";

                    // дописываем текст в файл
                    File.AppendAllText(LogFilePath, logEntry);
                }
                catch (Exception ex)
                {
                    // предотвращаем падение программы при ошибках доступа к диску
                    throw new IOException($"Ошибка записи в файл журнала: {ex.Message}");
                }
            }
        }
}
