using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otchet
{
    public class IntegrationFacade
    {
        public string ProcessData(int missed, int norm, int completed, int plan, int[] qs)
        {
            try
            {
                // модуль валидации
                ValidationModule.ValidateInput(missed, norm, completed, plan, qs);

               
                double exhaustion = MathModule.CalculateExhaustionIndex(qs);
                double absenteeism = MathModule.CalculateAbsenteeismRate(missed, norm);
                double productivity = MathModule.CalculateProductivityIndex(completed, plan);

                string riskStatus = MathModule.DetermineRiskLevel(exhaustion, absenteeism, productivity);

                // формирование текста отчета
                string reportText = $"Индекс истощения: {MathRound(exhaustion)} из 5\r\n" +
                                     $"Частота пропусков: {MathRound(absenteeism * 100)}%\r\n" +
                                     $"Продуктивность: {MathRound(productivity)}%\r\n\r\n" +
                                     $"СТАТУС: {riskStatus}";

                //модуль логгирования 
                StorageModule.SaveResultToLog(reportText);

                return $"--- РЕЗУЛЬТАТЫ АНАЛИЗА ---\r\n" +
                       reportText +
                       $"\r\n\r\n[Данные успешно сохранены]";
            }
            catch (ArgumentException ex)
            {
                return $"ОШИБКА ВВОДА: {ex.Message}";
            }
            catch (IOException ex)
            {
                return $"ОШИБКА ИНТЕГРАЦИИ (Диск): {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"СИСТЕМНАЯ ОШИБКА: {ex.Message}";
            }
        }

        private double MathRound(double value)
        {
            return Math.Round(value, 2);
        }
    }
}
