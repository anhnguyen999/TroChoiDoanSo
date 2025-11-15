using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TroChoiDoanSo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // UTF-8 Encoding for Vietnamese characters
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Chào mừng đến với trò chơi đoán số!");
            Console.WriteLine("Máy đã sinh một số 3 chữ số không trùng nhau.");
            Console.WriteLine("Bạn có 7 lượt đoán để tìm ra số đó.");
            Console.WriteLine("Phản hồi: '+' = đúng vị trí, '_' = không có trong số, '?' = có trong số nhưng sai vị trí");
            Console.WriteLine();

            // Tạo số ngẫu nhiên
            Random random = new Random();
            int secretNumber = random.Next(100, 1000);
            Console.WriteLine("Số bí mật đã được tạo ra.");

            // Chơi trò chơi
            for (int i = 0; i < 7; i++)
            {
                Console.Write($"Lượt đoán thứ {i + 1}: ");
                int userGuess = int.Parse(Console.ReadLine());

                // Kiểm tra kết quả
                string result = CheckGuess(secretNumber, userGuess);
                Console.WriteLine($"Kết quả: {result}");

                if (result == "+++") // Nếu đoán đúng
                {
                    Console.WriteLine("Chúc mừng! Bạn đã đoán đúng số.");
                    break;
                }
            }
        }

        static string CheckGuess(int secretNumber, int userGuess)
        {
            string result = "";
            string secretStr = secretNumber.ToString();
            string guessStr = userGuess.ToString();

            for (int i = 0; i < 3; i++)
            {
                if (guessStr[i] == secretStr[i])
                {
                    result += "+";
                }
                else if (secretStr.Contains(guessStr[i]))
                {
                    result += "?";
                }
                else
                {
                    result += "_";
                }
            }

            return result;
        }
    }
}
