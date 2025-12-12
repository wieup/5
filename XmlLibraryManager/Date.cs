using System;
using System.Xml.Linq;

namespace XmlDateManager
{
    public class Date
    {
        private int _day;
        private int _month;
        private int _year;

        public int Day
        {
            get => _day;
            set
            {
                if (value < 1 || value > 31)
                    throw new ArgumentException("ƒень должен быть от 1 до 31");
                _day = value;
            }
        }

        public int Month
        {
            get => _month;
            set
            {
                if (value < 1 || value > 12)
                    throw new ArgumentException("ћес€ц должен быть от 1 до 12");
                _month = value;
            }
        }

        public int Year
        {
            get => _year;
            set
            {
                if (value < 1900 || value > 2100)
                    throw new ArgumentException("√од должен быть от 1900 до 2100");
                _year = value;
            }
        }

        public Date()
        {
            // ”станавливаем сегодн€шнюю дату по умолчанию
            var today = DateTime.Now;
            _day = today.Day;
            _month = today.Month;
            _year = today.Year;
        }

        public Date(int day, int month, int year)
        {
            
            Day = day;
            Month = month;
            Year = year;
        }

        public Date(XElement element)
        {
            Day = int.Parse(element.Element("Day")?.Value ?? "1");
            Month = int.Parse(element.Element("Month")?.Value ?? "1");
            Year = int.Parse(element.Element("Year")?.Value ?? DateTime.Now.Year.ToString());
        }

        public XElement ToXElement()
        {
            return new XElement("Date",
                new XElement("Day", Day),
                new XElement("Month", Month),
                new XElement("Year", Year)
            );
        }

        public override string ToString()
        {
            return $"{Day:00}.{Month:00}.{Year}";
        }
    }
}