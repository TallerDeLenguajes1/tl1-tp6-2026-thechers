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

int sumar,restar,multiplicar, dividir; 

//Calculadora V1
Console.WriteLine("Ingrese el primer numero: ");
num1 = Console.ReadLine();
Console.WriteLine("Ingrese el segundo numero: ");
num2 = Console.ReadLine();



bool conversion = int.TryParse(num1, out j);
bool conversion2 = int.TryParse(num2, out k);
Console.WriteLine("Que operacion desea realizar: ");
    Console.WriteLine("1. Suma");
    Console.WriteLine("2. Resta");
    Console.WriteLine("3. Multiplicacion");
    Console.WriteLine("4. Division");
    Console.WriteLine("0. Salir");
    string num3 = Console.ReadLine();
    bool conversion3 = int.TryParse(num3, out opcion);

if (conversion && conversion2 && conversion3){

while (opcion != 0)
{
    switch (opcion)
    {
       case 1:  
       //Sumar
                sumar = j + k;
                Console.WriteLine($"La suma es: {sumar}");
            break;
       case 2: 
       //Restar
            if (j > k)
            {
                restar = j - k;
                
            }
            else
            {
                restar = k - j;
                
            }

            Console.WriteLine($"La resta es: {restar}");
                break;

        case 3: 
        //Multiplicar
             multiplicar = j * k;
            Console.WriteLine($"La multiplicacion es: {multiplicar}");
            break;

        case 4: 
        //Dividir
            dividir = j / k;
            Console.WriteLine($"La division es: {dividir}");
            break;    

            }

        Console.WriteLine("Que operacion desea realizar: ");
        Console.WriteLine("1. Suma");
        Console.WriteLine("2. Resta");
        Console.WriteLine("3. Multiplicacion");
        Console.WriteLine("4. Division");
        Console.WriteLine("0. Salir");
        
        opcion = int.Parse(Console.ReadLine());

}   

}
else
{
    Console.WriteLine("No se ingreso un numero. Reintente");
}
