using System.Globalization;
using System;

public class Matematica
{
    public static int MMC(int n1, int n2)
    {
        int num = 1;
        while (n1 != 1 || n2 != 1)
        {
            while (n1 % 2 == 0 && n2 % 2 == 0)
            {
                n1 = n1 / 2;
                n2 = n2 / 2;
                num *= 2;
            }

            int i = 2;
            while (n1 % 2 != 0 && n2 % 2 != 0 && (n1 != 1 || n2 != 1))
            {
                i++;
                if (n1 % i == 0 && n2 % i == 0)
                {
                    n1 = n1 / i;
                    n2 = n2 / i;
                    num *= i;
                }
                else if (n1 % i == 0 || n2 % i == 0)
                {
                    if (n1 % i == 0)
                    {
                        n1 = n1 / i;
                    }
                    else
                    {
                        n2 = n2 / i;
                    }
                    num *= i;
                }

            }

            while (n1 % 2 == 0 || n2 % 2 == 0)
            {
                if (n1 % 2 == 0)
                {
                    n1 = n1 / 2;
                    num *= 2;
                }

                if (n2 % 2 == 0)
                {
                    n2 = n2 / 2;
                    num *= 2;
                }
            }
        }
        return num;

    }

    public static int MDC(int n1, int n2)
    {
        while (n2 != 0)
        {
            int temp = n2;
            n2 = n1 % n2;
            n1 = temp;
        }
        return n1;
    }
}