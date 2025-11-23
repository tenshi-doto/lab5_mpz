using System;
using System.Collections.Generic;

namespace StudentRegistration
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            string studentName = "Білоус Назар";
            string studentMajor = "SE"; // спеціальність Програмна інженерія
            
            // у студента вже є заняття в понеділок о 10-00
            List<string> studentSchedule = new List<string> { "Mon 10:00" };

            // курс на який студент хоче записатися
            string courseName = "Основи C#";
            string courseTime = "Mon 10:00"; // час збігається з розкладом студента!
            bool isEnrollmentOpen = true;    // набір відкрито
            List<string> allowedMajors = new List<string> { "SE", "CS" }; // дозволені спеціальності

            // початок процесу реєстрації 
            Console.WriteLine($"Студент: {studentName}");
            Console.WriteLine($"Спроба реєстрації на курс: {courseName}");

            // перевірка чи відкрито набір?
            if (!isEnrollmentOpen)
            {
                Console.WriteLine("Помилка: Набір на курс закритий.");
                return;
            }

            // перевірка чи підходить спеціальність?
            if (!allowedMajors.Contains(studentMajor))
            {
                Console.WriteLine("Помилка: Ваша спеціальність не підходить для цього курсу.");
                return;
            }

            // перевірка чи немає конфлікту в розкладі?
            if (studentSchedule.Contains(courseTime))
            {
                Console.WriteLine($"Помилка: У вас вже є заняття у {courseTime}. Конфлікт розкладу!");
                return;
            }

            // якщо всі умови виконані (тут код не виконається через конфлікткладі) у при
            Console.WriteLine("Успіх! Ви зареєстровані на курс.");
            Console.WriteLine("Запис додано до бази даних.");
            Console.WriteLine("Надіслано підтвердження на пошту.");
        }
    }
}