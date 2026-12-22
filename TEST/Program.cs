using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;
using System.Text;

namespace TEST
{
    internal class Program
    {
        const string ResultsFile = "results.txt";
        const string QuestionsFile = "questions.txt";
 
        static readonly string[] DefaultQuestions =
        {
            "Сколько будет 2 + 2 * 2?",
            "Бревно нужно распелить на 10 частей. Сколько надо сделать распилов?",
            "На двух руках 10 пальцев. Сколько пальцев на 5 руках?",
            "Укол делают каждые полчаса. Сколько нужно минут для трех уколов?",
            "5 свечей горело, 2 потухли. Сколько свечей осталось?",
        };

        static readonly double[] DefaultAnswers = { 6, 9, 25, 60, 2 };

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<string> questionsTexts;
            List<double> answers;
            LoadQuestions(out questionsTexts, out answers);

            if (questionsTexts.Count == 0)
            {
                Console.WriteLine($"\nФайл {QuestionsFile} пустой. Вопросы отсутствуют.");
                Console.WriteLine("Для прохождения теста необходимо добавить хотя бы один вопрос.");
                AddQuestion(questionsTexts, answers);
            }

            Console.WriteLine("===============================================");
            Console.WriteLine("          ТЕСТ: ГЕНИЙ ИЛИ ИДИОТ?");
            Console.WriteLine("===============================================");
            Console.WriteLine($"Загружено вопросов: {questionsTexts.Count} (файл {QuestionsFile})");

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine(" 1 - Пройти тест");
                Console.WriteLine(" 2 - Показать таблицу результатов");
                Console.WriteLine(" 3 - Добавить вопрос");
                Console.WriteLine(" 4 - Удалить вопрос");
                Console.WriteLine(" 5 - Выход");
                Console.WriteLine(" Ваш выбор: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {

                    if (questionsTexts.Count == 0)
                    {
                        Console.WriteLine("В файле нет вопросов! Сначала добавьте хотя бы один вопрос, а после сможете пройти тест.");
                        Console.WriteLine("Для добавления вопросов нужно в главном меню выбрать пункт 3.");
                        continue;
                    }

                    Console.Write("\nКак вас зовут? ");
                    string name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name)) name = "Неизвестный пользователь";

                    Console.WriteLine($"\n{name}, отвечая на вопрос, вводите только числа.");
                    Console.WriteLine("Вопросы задаются в случайном порядке и не повторяються. \n");

                    RunTest(questionsTexts, answers, name);
                }
                else if (choice == "2")
                {
                    ShowResultsTable();
                }
                else if (choice == "3")
                {
                    AddQuestion(questionsTexts, answers);
                }
                else if (choice == "4")
                {
                    RemoveQuestion(questionsTexts, answers);
                }
                else if (choice == "5")
                {
                    exit = true;
                }
                else
                {
                    Console.WriteLine("Пожалуйста, введите число от 1 до 5!");
                }
            }
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void LoadQuestions(out List<string> questionTexts, out List<double> answers)
        {
            questionTexts = new List<string>();
            answers = new List<double>();

            if (File.Exists(QuestionsFile))
            {
                string[] lines = File.ReadAllLines(QuestionsFile, Encoding.UTF8);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] parts = line.Split(';');
                    double answer;

                    if (parts.Length == 2 && double.TryParse(parts[1].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture, out answer))
                    {
                        questionTexts.Add(parts[0]);
                        answers.Add(answer);
                    }
                }
            }

            else
            {
                foreach (string q in DefaultQuestions)
                {
                    questionTexts.Add(q);
                }
                foreach (double a in DefaultAnswers)
                {
                    answers.Add(a);
                }
                SaveQuestions(questionTexts, answers);
                Console.WriteLine($"Файл {QuestionsFile} не найден - создан с базовыми вопросами.");
            }
        }

        static void SaveQuestions(List<string> questionTexts, List<double> answers)
        {
            try
            {
                var sb = new StringBuilder();
                for (int i = 0; i < questionTexts.Count; i++)
                {
                    sb.Append(questionTexts[i]);
                    sb.Append(';');
                    sb.Append(answers[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
                    sb.AppendLine();
                }
                File.WriteAllText(QuestionsFile, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не удалось сохранить вопросы: {ex.Message}");
            }
        }

        static void AddQuestion(List<string> questionTexts, List<double> answers)
        {
            Console.WriteLine("\n--- Добавление нового вопроса ---");
            Console.Write("Введите текст вопроса: ");
            string text = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Вопрос не может быть пустым. Добавление отменено.");
                return;
            }

            Console.Write("Введите правильный ответ (число): ");
            double answer = ReadNumber();

            questionTexts.Add(text);
            answers.Add(answer);

            SaveQuestions(questionTexts, answers);
            Console.WriteLine($"Вопрос добавлен! Теперь в тесте {questionTexts.Count} вопросов.");
        }

        static void RemoveQuestion(List<string> questionTexts, List<double> answers)
        {
            Console.WriteLine("\n--- Удаление вопроса ---");

            if (questionTexts.Count == 0)
            {
                Console.WriteLine("Список вопросов пуст - удалять нечего.");
                return;
            }

            if (questionTexts.Count == 1)
            {
                Console.WriteLine("Нельзя удалять последний вопрос!!!");
                return;
            }

            Console.WriteLine("Список вопросов: ");
            for (int i = 0; i < questionTexts.Count; i++)
            {
                Console.WriteLine($" {i + 1}) {questionTexts[i]}");
            }

            Console.Write("Введите номер вопроса для удаления: ");
            int number = ReadInt(1, questionTexts.Count);

            if (questionTexts.Count == 1)
            {
                Console.WriteLine("Нельзя удалять последний вопрос!!!");
                return;
            }

            Console.WriteLine($"Удален вопрос: {questionTexts[number - 1]}");
            questionTexts.RemoveAt(number - 1);
            answers.RemoveAt(number - 1);

            SaveQuestions(questionTexts, answers);
            Console.WriteLine($"Осталось вопросов: {questionTexts.Count}");
        }

        static void RunTest(List<string> questionTexts, List<double> answers, string name)
        {
            int[] order = new int[questionTexts.Count];
            for (int i = 0; i < order.Length;i++)
            {
                order[i] = i;
            }
            Shuffle(order);

            int score = 0;

            for (int i = 0; i < order.Length;i++)
            {
                int q = order[i];
                Console.WriteLine($"Вопрос {i + 1} из {order.Length}: {questionTexts[q]}");
                double userAnswer = ReadNumber();
                if (Math.Abs(userAnswer - answers[q]) < 0.001)
                {
                    score++;
                }
                Console.WriteLine();
            }
            string diagnos = GetDiagnos(score, order.Length, name);

            Console.WriteLine("=============================================");
            Console.WriteLine("РЕЗУЛЬТАТЫ");
            Console.WriteLine("=============================================");
            Console.WriteLine($"Игрок: {name}");
            Console.WriteLine($"Правильных ответов: {score} из {order.Length}");
            Console.WriteLine($"\nДиагноз: {diagnos}");


            try
            {
                string line = name + ";" + score + ";" + order.Length + ";" + diagnos;
                File.AppendAllText(ResultsFile, line + Environment.NewLine, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не удалось сохранить результаты: {ex.Message}");
            }

        }

        static void ShowResultsTable()
        {
            Console.WriteLine("\n=============================================");
            Console.WriteLine("              ТАБЛИЦА РЕЗУЛЬТАТОВ");
            Console.WriteLine("=============================================");

            if (!File.Exists(ResultsFile))
            {
                Console.WriteLine("Результатов пока нет - пройдите тест!");
                return;
            }
            string[] lines = File.ReadAllLines(ResultsFile, Encoding.UTF8);

            List<string> names = new List<string>();
            List<int> scores = new List<int>();
            List<int> totals = new List<int>();
            List<string> diagnos = new List<string>();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(';');
                int score, total;
                if (parts.Length == 4 && int.TryParse(parts[1], out score) && int.TryParse(parts[2], out total))
                {
                    names.Add(parts[0]);
                    scores.Add(score);
                    totals.Add(total);
                    diagnos.Add(parts[3]);
                }
            }

            if (names.Count == 0)
            {
                Console.WriteLine("Результатов пока нет - пройдите тест!");
                return;
            }

            int nameWidth = "ФИО".Length;
            foreach (string n in names)
            {
                if (n.Length >  nameWidth)
                {
                    nameWidth = n.Length;
                }
            }
            if (nameWidth > 30)  nameWidth = 30;

            string headerFormat = "  {0,-" + nameWidth + "} | {1} | Диагноз";
            Console.WriteLine(headerFormat, "ФИО", "кол-во правильных ответов");
            Console.WriteLine("  " + new string ('-', nameWidth) + "-+------------------------+-------");

            for (int i = 0; i < names.Count; i++)
            {
                string diagnosShort = diagnos[i];
                if (diagnosShort.StartsWith(names[i]))
                {
                    diagnosShort = diagnosShort.Substring(names[i].Length).TrimStart(',', ' ');
                }
                Console.WriteLine(" {0,-" + nameWidth + "} | {1, 4} из {2, -4} | {3}", names[i], scores[i], totals[i], diagnosShort);
            }
        }


        static string GetDiagnos(int score, int total, string name)
        {
            int percent = (int)Math.Round((double)score / total * 100);

            if (percent == 100)
            {
                return $"{name}, вы гений";
            }
            if (percent >= 80)
            {
                return $"{name}, вы талант";
            }
            if (percent >= 50)
            {
                return $"{name}, вы нормальный";
            }
            if (percent >= 30)
            {
                return $"{name}, вы дурак";
            }
            return $"{name}, вы идиот!";
        }

        static double ReadNumber()
        {
            while (true)
            {
                Console.WriteLine("Ваш ответ (число): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Вы ничего не введи!");
                    continue;
                }

                input = input.Replace(',', '.');
                double value;
                if (double.TryParse(input, System.Globalization.CultureInfo.InvariantCulture, out value))
                {
                    return value;
                }
                Console.WriteLine("Пожалуйста, введите число!");
            }
        }



        static int ReadInt(int min, int max)
        {
            while (true)
            {
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Вы ничего не введи!");
                    continue;
                }

                int value;
                if (int.TryParse(input, out value))
                {
                    if (value >= min &&  value <= max)
                    {
                        return value;
                    }
                    Console.WriteLine($"Введите число от {min} до {max}!");
                }
                else
                {
                    Console.WriteLine("Пожалуйста, введите число!");
                }
            }
        }

        static void Shuffle(int[] array)
        {
            Random rnd = new Random();
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                int temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
        }
    }
}
