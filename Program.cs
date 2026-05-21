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
        Console.WriteLine("0. Salir"); 

        opcion = int.Parse(Console.ReadLine());
        while (opcion != 0){
            switch (opcion){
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
        Console.WriteLine("0. Salir");
        
        opcion = int.Parse(Console.ReadLine());

}   


         Console.WriteLine("Ingrese el primer numero para rango: ");
         string num1Rang = Console.ReadLine();
         bool control1 = double.TryParse(num1Rang, out double Num1);
         Console.WriteLine("Ingrese el segundo numero para rango: ");
         string num2Rang = Console.ReadLine();
         bool control2 = double.TryParse(num2Rang, out double Num2);
        


        if (control1 && control2)
        {
            double maxMin = Math.Max(Num1, Num2);
            double minMax = Math.Min(Num1, Num2); 

            Console.WriteLine($"El maximo entre los numeros es: {maxMin} ");
            Console.WriteLine($"El minimo entre los numeros es: {minMax} ");  
        }
    else
    {
        Console.WriteLine("No se ingreso un numero. Reintente");
    }
        
}

//Ejercicio 4

Console.WriteLine("Ingrese una frase: ");
string frase = Console.ReadLine();

//Longitud de frase
int longFrase = frase.Length;

Console.WriteLine($"La longitud de la frase es: {longFrase}");

//Concatenacion
Console.WriteLine("Ingrese otra frase: ");
string frase2 = Console.ReadLine();
Console.WriteLine($"Frases concatenadas: {frase}{frase2}");

//Subcadena
string subCadena = frase.Substring(0,6);
Console.WriteLine($"La subcadena de frase es: {subCadena}");

//Convertir operacion a cadena
int sumatoria = j + k;

string sumaCadena = sumatoria.ToString();

string numero1 = j.ToString();

string numero2 = k.ToString();

Console.WriteLine($"La suma de {numero1} y {numero2} es {sumaCadena}");

//Ciclo Foreach

Console.WriteLine("Mostrando con Foreach:");

foreach (char letra in frase)
{
    Console.WriteLine(letra);
}

//Buscar ocurrencias
Console.WriteLine("Ingrese una palabra clave para buscar coincidencias: ");
string ocurrencia = Console.ReadLine();

int indice = frase.IndexOf(ocurrencia);

if (indice != -1)
{
    Console.WriteLine("Se encontro coincidencia");
}
else
{
    Console.WriteLine("No se encontro coincidencia"); 
}


//Convertir a mayusculas
string conMayus = frase.ToUpper();

Console.WriteLine($"La frase en mayusculas es: {conMayus}");

//Convertir a minusculas
string conMinus = frase.ToLower();

Console.WriteLine($"La frase en minusculas es: {conMinus}");

//Dividir con split()
Console.WriteLine("Ingrese una cadena con algunos caracteres: ");

string cadenaSimbolos = Console.ReadLine();

string[] cadenaSeparada = cadenaSimbolos.Split(" ");

foreach (string palabra in cadenaSeparada)
{
    Console.WriteLine($"{palabra}");
}

//Ecuacion y resolucion a cadena

Console.WriteLine("Ingrese una ecuacion simple: ");
string ecuacion = Console.ReadLine();
int primerComponente;
int segundoComponente;

foreach (char operador in ecuacion)
{
    switch (operador)
    {
        case '+': 
                string[] elementosSuma = ecuacion.Split('+');
                primerComponente = int.Parse(elementosSuma[0]);
                segundoComponente = int.Parse(elementosSuma[1]);
                sumar = primerComponente + segundoComponente;
                Console.WriteLine($"La suma de {primerComponente} + {segundoComponente} es {sumar}");

            break;

        case '-': 
                string[] elementosResta = ecuacion.Split('-');
                primerComponente = int.Parse(elementosResta[0]);
                segundoComponente = int.Parse(elementosResta[1]);
                restar = primerComponente - segundoComponente;
                Console.WriteLine($"La suma de {primerComponente} + {segundoComponente} es {restar}");
            break;
        
        case '*': 
                string[] elementosProd = ecuacion.Split('*');
                primerComponente = int.Parse(elementosProd[0]);
                segundoComponente = int.Parse(elementosProd[1]);
                multiplicar = primerComponente * segundoComponente;
                Console.WriteLine($"La suma de {primerComponente} + {segundoComponente} es {multiplicar}");
            break;
        
        case '/': 
                string[] elementosDiv = ecuacion.Split('/');
                primerComponente = int.Parse(elementosDiv[0]);
                segundoComponente = int.Parse(elementosDiv[1]);
                dividir = primerComponente / segundoComponente;
                Console.WriteLine($"La suma de {primerComponente} + {segundoComponente} es {dividir}");
            break;
        
    }


}