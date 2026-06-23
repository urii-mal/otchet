using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otchet
{
        public static class ValidationModule
        {
            public static void ValidateInput(int missed, int norm, int completed, int plan, int[] questions)
            {
                // проверка анкеты: оценки строго от 1 до 5
                if (questions.Any(q => q < 1 || q > 5))
                {
                    throw new ArgumentException("Оценки в анкете должны быть в диапазоне от 1 до 5.");
                }

                // проверка дней
                if (missed < 0 || norm <= 0)
                {
                    throw new ArgumentException("Некорректно указаны рабочие дни. Норма должна быть больше 0, пропуски не могут быть отрицательными.");
                }

                // проверка задач
                if (completed < 0 || plan <= 0)
                {
                    throw new ArgumentException("Некорректно указаны задачи. План должен быть больше 0.");
                }
            }
        }
}
