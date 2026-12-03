using System;

    namespace CS8
{
    class Program
    {
        static void Main(string[]args)
        {
            //Sesion 25: Introduccion a la recursividad 
            //Inicializacion 
            int producto = 1;  
            int i = 4;
            while(i>= 1)
            {
                producto *= i;
                i -= 1; 
            }
            Console.WriteLine($"Factorial: {producto}"); 
            //Recursividad: cualidad de recursivo.
            //Recursivo: [Algo] que se contiene a si mismo un numero indefinido de veces.
            //Funcion recursiva: funcion que se contiene a si misma. 
            //Sintaxis: Funcion recursiva: 
            /* 
            tipo_de_dato_devuelto identificador_funcion(parametros)
            
                {
                    
                    Caso base 
                    Caso recursivo
                    
                }
            */
            //Ejemplo 1: Funcion recursiva 
            int Factorial(int n) /// n=4
            {
                if(n == 0)  //caso base 
                {
                    return 1; 
                }
                else //caso recursivo 
                {
                    return n * Factorial(n - 1); 
                }  
            }
        Console.WriteLine($"Factorial: {Factorial(5)}");

        /* 
        Invocaciones                       Devoluciones         Evaluaciones 
        Factorial(5) = 5 * Factorial(4)     5 * Factorial(3) = 5 * 24 = 120  
        Factorial(4) = 4 * Factorial(3)     4 * Factorial(2) = 4 * 6 = 24  
        Factorial(3) = 3 * Factorial(2)     3 * Factorial(1) = 3 * 2 = 6
        Factorial(2) = 2 * Factorial(1)     2 * Factorial(0) = 2 * 1 = 2
        Factorial(1) = 1 * Factorial(0)     1 * Factorial(0) = 1 * 1 = 1 
        Factorial(0) = 1
        */ 

        // Sesion 27: Funciones recursivas
        int m = 8; 
        //Definicion 
        int FuncionR(int m, int i)
            {
                if (i == 1)//Caso base 
                {
                    return 1;
                }
                else // Caso recursivo 
                {
                    if (m % i == 0)
                    {
                        return 1 + FuncionR(m, i - 1); 
                    }
                    else
                    {
                        return 0 + FuncionR(m, i - 1);
                    }
                }
            }
            //Invocacion e impresion 
            Console.WriteLine($"Devolucion: {FuncionR(m, m)}");
        }
    }
}

