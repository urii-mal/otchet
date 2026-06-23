using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otchet
{
        public static class MathModule
        {
            //  индекс эмоционального истощения
            public static double CalculateExhaustionIndex(int[] questions)
            {
                return questions.Average();
            }

            // частота пропусков 
            public static double CalculateAbsenteeismRate(int missed, int norm)
            {
                double rate = (double)missed / norm;
                return rate > 1.0 ? 1.0 : rate; 
            }

            //индекс продуктивности
            public static double CalculateProductivityIndex(int completed, int plan)
            {
                return ((double)completed / plan) * 100;
            }

            // оценка риска
            public static string DetermineRiskLevel(double exhaustion, double absenteeism, double productivity)
            {
                if (exhaustion >= 4.0 && absenteeism >= 0.15 && productivity < 70)
                {
                    return "ВЫСОКИЙ РИСК (Критическое выгорание. Требуется вмешательство HR)";
                }
                else if (exhaustion >= 3.0 || absenteeism >= 0.10 || productivity < 85)
                {
                    return "СРЕДНИЙ РИСК (Сотрудник в зоне риска. Рекомендуется беседа)";
                }
                else
                {
                    return "НИЗКИЙ РИСК (Показатели в норме)";
                }
            }
        }
}
