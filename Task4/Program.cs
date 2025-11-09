
#region task 1
/*
 
for (int q = 1; q <= 32; q++)
{
    int d = (64 - 2 * q) / 4;

    if (2 * q + 4 * d == 64)
    {
        Console.WriteLine($"Qaz {q}  Dovsan {d}");
    }
}
*/
#endregion

#region task 2
/*
var n = int.Parse(Console.ReadLine());
var t = n;
int h = 1;
while (n > 0)
{
    int has = n % 10;
    h *= has;
    n /= 10;

}
Console.WriteLine($"{t} = {h}");

*/
#endregion

#region task 3
/*
int  n = int.Parse(Console.ReadLine());
int man = n / 100;
int qep = n % 100;
Console.WriteLine($"Manat {man}  Qepik {qep}");
*/
#endregion

#region task 4 

/*
var n = int.Parse(Console.ReadLine());

int s = 0;

while ( n > 0)
{
    if (n % 10 == 0)
    {
        s++;
    }
    n /= 10;
}
Console.WriteLine($"Sifirlarin sayi {s}");

*/
#endregion

#region task 5
/*
int n = int.Parse(Console.ReadLine());

int sum = (n / 1000) * 100 + (n % 100);

Console.WriteLine($"Orta reqemsiz {sum}");
*/
#endregion

#region task 6
/*
var a = int.Parse(Console.ReadLine());

var b = int.Parse(Console.ReadLine());

for ( int i =a; i <= b; i++)
{

    Console.Write($"{i % 10} ");

}
*/
#endregion

#region task 7

/*
int  n = int.Parse(Console.ReadLine());
int min = 9;
int max = 0;

do
{
    int m = n % 10;
    if (m < min)
    {
        min = m;
    }
     if ( m > max)
    {
        max = m;
    }
    n /= 10;
}while (n > 0);
Console.WriteLine($"minumum {min} & maksimum {max}");
*/
#endregion

#region task 8
/*
string b = Console.ReadLine();
int d = 0;
int pow = 1;
for (int i = b.Length - 1; i >= 0; i--)
{
    int s = b[i] - '0';
    d += s * pow;
    pow *= 2;

}
Console.WriteLine(d);
*/
#endregion
