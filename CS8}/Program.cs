//sesion 25: introduccion a la recursividad
int producto=1;
int i=4;
while (i >= 1)
{
    producto *=i;
    i-=1;
}
Console.WriteLine($"factorial; {producto}");
//factorial
//4!=4*3*2*1=24
//3!=3*2*1=6
//2!=2*1=2
// recursividad: cualidad de recursivo
//recursivo: [Algo] que se contiene a si mismo un numero indefinido de veces
//funcion recursiva: funcion que se contiene a si misma
// sintaxis funcion recursiva
/*
tipo_dato_devuelto identificador_funcion(parametros)
{
    caso base
    caso recursivo
}
*/
//ejemplo 1 funcion recursiva
int Factorial(int z)
{
    if (z==0)
    {
        return 1;
    }
    else
    {
        return z* Factorial(z-1);
    }
}
Console.WriteLine($"Factorial:{Factorial(4)}");

/*
inovaciones   Devoluciones      evaluaciones
Factirual(4)  4*Factorial(3)      4*6=24
Factorial(3)  3*Factorial(2)     3*2=6
Factorial(2)  2*Factorial(1)      2*1=2
Factorial(1)  1*Factorial(0)      1*1=1 
Factorial(0)  1                      1
*/ 
int m=8;  //Ignacio Lastra Aguilar 331-18X
int FuncionR(int c, int d)
{
    if (d==1)
    {
        return 1;
    }
    else
    {
        if(c%d==0)
        {
            return 1 +FuncionR(c,d-1);
        }
        else
        {
            return 0 +FuncionR(c,d-1);
        }
    }
}
Console.WriteLine($"Devolucion:{FuncionR(m, m)}");

namespace CS8_
{

    class Program
    {
        static void ProgramMain(string[] args)
        {
            int FuncionS(int a,int b)
            {
                if (a==0 && b==0) //caso base
                {
                    return 0;
                }
                else //caso recursivo
                {
                    if(a>0)
                    {
                        return a + FuncionS(a-1,b);
                    }
                    else
                    {
                        return b + FuncionS(a,b-1);
                    }
                }
            }
            Console.WriteLine($"Funcion:{FuncionS(4,3)}");
        }
    }
}
//proyecto
//escribir las invocaciones,devoluciones y evaluaciones para obtener la desviacion de numero perfecto(28,28)

int NumeroPerfecto(int n, int p){
    if (n == 2){
        return n-1;
    }
    if(p%(n-1)==0){
        return (n-1) + NumeroPerfecto(n-1,p);
    }
    else {
       return (n-n) + NumeroPerfecto(n-1,p); 
    }
}

invocaciones
devoluciones
evaluaciones
NumeroPerfecto(28,28) (n-n) + NumeroPerfecto(n-1,p) 28-28+28=28
NumeroPerfecto(27,28) (n-n) + NumeroPerfecto(n-1,p) 27-27+28=28
NumeroPerfecto(26,28) (n-n) + NumeroPerfecto(n-1,p) 26-26+28=28
NumeroPerfecto(25,28) (n-n) + NumeroPerfecto(n-1,p) 25-25+28=28
NumeroPerfecto(24,28) (n-n) + NumeroPerfecto(n-1,p) 24-24+28=28
NumeroPerfecto(23,28) (n-n) + NumeroPerfecto(n-1,p) 23-23+28=28
NumeroPerfecto(22,28) (n-n) + NumeroPerfecto(n-1,p) 22-22+28=28
NumeroPerfecto(21,28) (n-n) + NumeroPerfecto(n-1,p) 21-21+28=28
NumeroPerfecto(20,28) (n-n) + NumeroPerfecto(n-1,p) 20-20+28=28
NumeroPerfecto(19,28) (n-n) + NumeroPerfecto(n-1,p) 19-19+28=28
NumeroPerfecto(18,28) (n-n) + NumeroPerfecto(n-1,p) 18-18+28=28
NumeroPerfecto(17,28) (n-n) + NumeroPerfecto(n-1,p) 17-17+28=28
NumeroPerfecto(16,28) (n-n) + NumeroPerfecto(n-1,p) 16-16+28=28
NumeroPerfecto(15,28) (n-1) + NumeroPerfecto(n-1,p) 15-1+14=28
NumeroPerfecto(14,28) (n-n) + NumeroPerfecto(n-1,p) 14-14+14=14
NumeroPerfecto(13,28) (n-n) + NumeroPerfecto(n-1,p) 13-13+14=14
NumeroPerfecto(12,28) (n-n) + NumeroPerfecto(n-1,p) 12-12+14=14
NumeroPerfecto(11,28) (n-n) + NumeroPerfecto(n-1,p) 11-11+14=14
NumeroPerfecto(10,28) (n-n) + NumeroPerfecto(n-1,p) 10-10+14=14
NumeroPerfecto(9,28) (n-n) + NumeroPerfecto(n-1,p) 9-9+14=14
NumeroPerfecto(8,28) (n-1) + NumeroPerfecto(n-1,p) 8-1+7=14
NumeroPerfecto(7,28) (n-n) + NumeroPerfecto(n-1,p) 7-7+7=7
NumeroPerfecto(6,28) (n-n) + NumeroPerfecto(n-1,p) 6-6+7=7
NumeroPerfecto(5,28) (n-1) + NumeroPerfecto(n-1,p) 5-1+3=7
NumeroPerfecto(4,28) (n-n) + NumeroPerfecto(n-1,p) 4-4+3=3
NumeroPerfecto(3,28) (n-1) + NumeroPerfecto(n-1,p) 3-1+1=3
NumeroPerfecto(2,28) (n-1) + NumeroPerfecto(n-1,p) 2-1=1 //es el caso base