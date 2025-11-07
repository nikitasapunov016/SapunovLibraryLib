using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryLib
{
    public class LibraryFunctions
    {
        // данные о библиотеке
        private string libraryName = "Городская библиотека г. Чита";
        private string chiefLibrarian = "Иванова Мария Петровна";

        // список сотрудников
        private readonly List<string> staff = new List<string>
        {
            "Петров П.С.",
            "Сидорова А.В.",
            "Козлов И.Д.",
            "Иванова М.П."
        };

        private readonly Random random = new Random();
        
        /// возвращает ФИО главного библиотекаря
        public string GetChiefLibrarian()
        {
            return chiefLibrarian;
        }
        
        /// возвращает название библиотеки
        public string GetLibraryName()
        {
            return libraryName;
        }
        
        /// Изменяет ФИО главного библиотекаря
        public bool SetChiefLibrarian(string fullname)
        {
            if (string.IsNullOrWhiteSpace(fullname))
                return false;

            // Сравнение по точному совпадению строки с требованием "есть в списке"
            if (staff.Contains(fullname))
            {
                chiefLibrarian = fullname;
                return true;
            }

            return false;
        }
        
        /// формирует код книги вида CAT_number где:
        /// category: строка категории (например FIC, SCI или любое другое)
        /// number: если > 0, используется как номер; если <= 0, генерируется случайный номер
        /// возвращает строку вида CAT_0001
        public string GenerateBookCode(string category, int number)
        {
            if (string.IsNullOrWhiteSpace(category))
                category = "CAT";

            int codeNumber = number > 0 ? number : random.Next(1, 10000);
            return $"{category}_{codeNumber:D4}";
        }
        
        /// возвращает список сотрудников
        public List<string> GetStaff()
        {
            return new List<string>(staff);
        }

        /// добавляет нового сотрудника в список если такого ещё нет
        public bool AddStaff(string fullname)
        {
            if (string.IsNullOrWhiteSpace(fullname))
                return false;

            if (staff.Contains(fullname))
                return false;

            staff.Add(fullname);
            return true;
        }
    }
}

