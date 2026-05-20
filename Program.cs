Console.WriteLine("Hello, World!"); 
int a; 
int b; 
a=10; 
b=a; 
Console.WriteLine("valor de a:"+a); 
Console.WriteLine("valor de b:"+b); 

//Calculadora V2    
     
Console.WriteLine("Ingrese un numero: ");
string num = Console.ReadLine();
bool verificador = double.TryParse(num, out double NNum);

if (verificador)
{
        Console.WriteLine("Que operacion desea realizar: ");
        Console.WriteLine("1. Valor Absoluto");
        Console.WriteLine("2. Cuadrado");
        Console.WriteLine("3. Raiz Cuadrada");
        Console.WriteLine("4. Seno");
        Console.WriteLine("5. Coseno");
        Console.WriteLine("6. Truncar"); 

        while (opcion != 0)
{
    switch (opcion)
    {
       case 1:  
       
               double vAbs = Math.Abs(NNum);
                Console.WriteLine($"El valor absoluto es: {vAbs}");
            break;
       case 2: 
       
            double cuadrado = Math.Pow(NNum,2);

            Console.WriteLine($"El cuadrado es: {cuadrado}");
                break;

        case 3: 
        
             double rCuad = Math.Sqrt(NNum);
            Console.WriteLine($"La raiz del numero es: {rCuad}");
            break;

        case 4: 
       
            double seno = Math.Sin(NNum);
            Console.WriteLine($"El seno es: {seno}");
            break;    

        case 5: 
            double coseno = Math.Cos(NNum);
            Console.WriteLine($"El coseno es: {coseno}");
            break;

        case 6: 
            double trunca = Math.Truncate(NNum);
            Console.WriteLine($"La parte entera del numero es: {trunca}");
            break;
            }

        Console.WriteLine("Que operacion desea realizar: ");
        Console.WriteLine("1. Valor Absoluto");
        Console.WriteLine("2. Cuadrado");
        Console.WriteLine("3. Raiz Cuadrada");
        Console.WriteLine("4. Seno");
        Console.WriteLine("5. Coseno");
        Console.WriteLine("6. Truncar");
        
        opcion = int.Parse(Console.ReadLine());

}   


         Console.WriteLine("Ingrese el primer numero para rango: ");
         string num1Rang = Console.ReadLine();
         bool control = double.TryParse(num1Rang, out double Num1);
         Console.WriteLine("Ingrese el segundo numero para rango: ");
         string num2Rang = Console.ReadLine();
         bool control2 = double.TryParse(num2Rang, out double Num2);

        if (control1 && control2)
        {
            double maxMin = Math.Max(Num1, Num2);
            double minMax = Math.Min(Num1, Num2);   
        }
    else
    {
        Console.WriteLine("No se ingreso un numero. Reintente");
    }
        

        Console.WriteLine($"El maximo entre los numeros es: {maxMin} ");
        Console.WriteLine($"El minimo entre los numeros es: {minMax} ");
        


}
