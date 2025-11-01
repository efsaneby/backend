namespace backend.Utils
{
    public static class SalaryLevelParser
    {
        public static (string scaleCode, int step) Parse(string salaryLevel)
        {
            if (string.IsNullOrWhiteSpace(salaryLevel) || salaryLevel.Length < 2)
                throw new ArgumentException("Geçersiz skala kodu");

            var scaleCode = salaryLevel.Substring(0, 1).ToUpper();
            var step = int.Parse(salaryLevel.Substring(1));

            return (scaleCode, step);
        }
    }
}

