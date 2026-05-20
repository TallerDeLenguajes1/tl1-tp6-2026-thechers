Console.WriteLine("Hello, World!"); 
int a; 
int b; 
a=10; 
b=a; 
Console.WriteLine("valor de a:"+a); 
Console.WriteLine("valor de b:"+b); 

//Ejercicio 1
int i,j,k,opcion, resto, nuevoNum = 0;

Console.WriteLine("Ingrese un numero: ");
string numero = Console.ReadLine();
string num1,num2;

bool resultado = int.TryParse(numero, out i);

if (resultado)
{
    while ((i / 10) != 0)
    {
        resto = i % 10;
        nuevoNum = (nuevoNum * 10) + resto;

        i /= 10;
       
    }

        nuevoNum = (nuevoNum * 10) + i;
     Console.WriteLine($"El numero es: {nuevoNum}");
}

