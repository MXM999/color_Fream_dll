using System;
using System.Threading;
namespace MXM_COLOR_FREAMWORK
{
    public class MXM_color_CLASS
    {
        public static void WriteColor(object text)
        {
            Random mxm = new Random();
            string word_want_color = text.ToString();

            for (int i = 0; i < word_want_color.Length; i++)
            {
                int loop = mxm.Next(0, 5);
                if (loop == 0)
                {
                    color_bule();
                }
                else if (loop == 1)
                {
                    color_red();
                }
                else if (loop == 2)
                {
                    color_green();
                }
                else if (loop == 3)
                {
                    color_light_blue();
                }
                else if (loop == 4)
                {
                    color_mxm();
                }
                Thread.Sleep(100);
                Console.Write(word_want_color[i]);
            }
            Console.ResetColor();
            Console.WriteLine();
        }
        static void color_bule()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
        }
        static void color_red()
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        static void color_green()
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        static void color_mxm()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
        }
        static void color_light_blue()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
        }
    }
}
