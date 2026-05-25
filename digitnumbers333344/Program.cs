using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace digitnumbers333344
{
   

    
    
        internal class Program
        {
            static void Main()
            {
                Console.WriteLine("Insert size (odd number recommended: 5, 7, 9):");
                int size = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter the number you want to draw:");
                string input = Console.ReadLine();

                Console.Clear();

                int currentX = 2;
                int y = 5;
                int spacing = 2;

                foreach (char c in input)
                {
                    int digit = int.Parse(c.ToString());

                    switch (digit)
                    {
                        case 0: Draw0(currentX, y, size); break;
                        case 1: Draw1(currentX, y, size); break;
                        case 2: Draw2(currentX, y, size); break;
                        case 3: Draw3(currentX, y, size); break;
                        case 4: Draw4(currentX, y, size); break;
                        case 5: Draw5(currentX, y, size); break;
                        case 6: Draw6(currentX, y, size); break;
                        case 7: Draw7(currentX, y, size); break;
                        case 8: Draw8(currentX, y, size); break;
                        case 9: Draw9(currentX, y, size); break;
                    }

                    currentX += size + spacing;
                }

                Console.SetCursorPosition(0, y + size + 2);
            }

            static void DrawRectangle(int x, int y, int width, int height)
            {
                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        if (x + i >= 0 && y + j >= 0 && x + i < Console.WindowWidth && y + j < Console.WindowHeight)
                        {
                            Console.SetCursorPosition(x + i, y + j);
                            Console.Write("█");
                        }
                    }
                }
            }

            static void Draw0(int x, int y, int size)
            {
                DrawRectangle(x, y, 1, size);
                DrawRectangle(x + size - 1, y, 1, size);
                DrawRectangle(x, y, size, 1);
                DrawRectangle(x, y + size - 1, size, 1);
            }

            static void Draw1(int x, int y, int size)
            {
                DrawRectangle(x + size - 1, y, 1, size);
            }

            static void Draw2(int x, int y, int size)
            {
                int half = size / 2;
                DrawRectangle(x, y, size, 1);
                DrawRectangle(x + size - 1, y, 1, half);
                DrawRectangle(x, y + half, size, 1);
                DrawRectangle(x, y + half, 1, half);
                DrawRectangle(x, y + size - 1, size, 1);
            }

            static void Draw3(int x, int y, int size)
            {
                int half = size / 2;
                DrawRectangle(x, y, size, 1);
                DrawRectangle(x, y + half, size, 1);
                DrawRectangle(x, y + size - 1, size, 1);
                DrawRectangle(x + size - 1, y, 1, size);
            }

            static void Draw4(int x, int y, int size)
            {
                int half = size / 2;
                DrawRectangle(x, y, 1, half);
                DrawRectangle(x + size - 1, y, 1, size);
                DrawRectangle(x, y + half, size, 1);
            }

            static void Draw5(int x, int y, int size)
            {
                int half = size / 2;
                DrawRectangle(x, y, size, 1);
                DrawRectangle(x, y, 1, half);
                DrawRectangle(x, y + half, size, 1);
                DrawRectangle(x + size - 1, y + half, 1, half + 1);
                DrawRectangle(x, y + size - 1, size, 1);
            }

            static void Draw6(int x, int y, int size)
            {
                int half = size / 2;
                DrawRectangle(x, y, 1, size);
                DrawRectangle(x, y, size, 1);
                DrawRectangle(x, y + half, size, 1);
                DrawRectangle(x + size - 1, y + half, 1, half);
                DrawRectangle(x, y + size - 1, size, 1);
            }

            static void Draw7(int x, int y, int size)
            {
                DrawRectangle(x, y, size, 1);
                DrawRectangle(x + size - 1, y, 1, size);
            }

            static void Draw8(int x, int y, int size)
            {
                int half = size / 2;
                DrawRectangle(x, y, 1, size);
                DrawRectangle(x + size - 1, y, 1, size);
                DrawRectangle(x, y, size, 1);
                DrawRectangle(x, y + half, size, 1);
                DrawRectangle(x, y + size - 1, size, 1);
            }

            static void Draw9(int x, int y, int size)
            {
                int half = size / 2;
                DrawRectangle(x, y, 1, half);
                DrawRectangle(x + size - 1, y, 1, size);
                DrawRectangle(x, y, size, 1);
                DrawRectangle(x, y + half, size, 1);
                DrawRectangle(x, y + size - 1, size, 1);
            }
        }
    }

