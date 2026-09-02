// ==========================================
// APUNTES DE C# - CONCEPTOS BÁSICOS
// ==========================================

// 1. SALIDA EN CONSOLA (Console)
Console.WriteLine("Hello, World!"); // Imprime texto y hace un salto de línea al final
Console.Write("Hola Mundo!");      // Imprime texto en la misma línea (sin salto)
Console.Write("Hola Mundo 2!");    // Continúa en la misma línea
Console.WriteLine();               // Imprime una línea totalmente vacía

/*
   Bloque de comentario:
   Sirve para escribir notas 
   de varias líneas.
*/


// 2. LECTURA DE DATOS Y CONCATENACIÓN
Console.WriteLine("Ingrese su nombre: ");
string? nombre = Console.ReadLine(); // string? permite valores nulos (nullable)

// Concatenación básica con '+'
Console.WriteLine("Su nombre es: " + nombre);

// Interpolación de strings (recomendado): usando el símbolo '$' y llaves '{}'
Console.WriteLine($"Su nombre es: {nombre}");


// 3. TIPOS DE DATOS PRIMITIVOS
int edad = 19, peso = 60;   // Números enteros
float estatura = 1.70f;     // Decimales (requiere sufijo 'f')
double promedio = 1.70;     // Decimales de mayor precisión
bool estaVivo = true;       // Booleanos (true / false)
char letra = 'c';           // Caracteres individuales (comillas simples)

Console.WriteLine("Ingrese su edad: ");
edad = int.Parse(Console.ReadLine()!); // int.Parse convierte texto a número. El '!' evita advertencias de nulabilidad.
Console.WriteLine($"El proximo año tendra: {edad + 1} años");


// 4. CONVERSIONES DE TIPOS (CASTING Y FORMATO)
int a = 23;
double b = a;       // Conversión implícita (de entero a double de forma automática)

double aa = 2.3;
int bb = (int)aa;   // Casting explícito (forzar conversión, se pierden decimales -> bb vale 2)

string h = aa.ToString("f3"); // Convierte un número a string formateado (ej. "2,300")
Console.WriteLine($"h = {h}");


// 5. PARSEO SEGURO (TryParse)
// Evita que el programa colapse (crash) si el texto no tiene el formato correcto.
// "3.4" no es un número entero válido, por lo que devuelve false y 'zz' toma su valor por defecto (0).
bool estarVivo = int.TryParse("3.4", out int zz);
Console.WriteLine(estarVivo);   // Output: False
Console.WriteLine($"zz = {zz}"); // Output: zz = 0


// 6. OPERADORES ARITMÉTICOS Y DE ASIGNACIÓN
// +, -, /, *, %, ++, --, +=, -=, *=, /=, %=
edad = edad + 1; // Incrementa edad en 1
edad += 1;       // Forma abreviada
edad++;          // Operador de incremento unitario


// 7. OPERADORES LÓGICOS Y DE COMPARACIÓN
// >, <, >=, <=, ==, !=, && (AND), || (OR), ! (NOT), &, |, ^
if (edad >= 18 && peso < 100)
{
    Console.WriteLine("Puede Jugar");
}
else if (estatura < 2)
{
    Console.WriteLine("Pedir Autorización");
}
else
{
    Console.WriteLine("No puede Jugar");
}


// 8. ESTRUCTURA SWITCH TRADICIONAL
int op = 2;
switch (op)
{
    case 1:
        Console.WriteLine("Selección Opción 1");
        Console.WriteLine("Felicidades, ha seleccionado la opción 1");
        break;
    case 2:
        Console.WriteLine("Selección Opción 2");
        Console.WriteLine("Felicidades, ha seleccionado la opción 2");
        break;
    default:
        Console.WriteLine("Opción no válida");
        Console.WriteLine("Adiós");
        break;
}


// 9. SWITCH EXPRESSION (Moderna y resumida)
op = 2;
int rarezaItem = 2;
float velocidad = rarezaItem switch {
    1 => 1.0f,
    2 => 2.5f,
    _ => 1.0f // El guion bajo (_) actúa como el 'default'
};


// 10. BUCLES (FOR)
for (int i = 0; i <= 10; i++)
{
    Console.WriteLine(i);
}

//CLASE 2

int suma(int a, int b)
{
    Console.Write($"{a}+{b}=");
    return a+b;
}
Console.Write($"{suma(3,4)}");
Console.WriteLine("");



Console.WriteLine(Ataque(1000,200));

string Ataque(int daño, int vida)
{
    if (vida - daño > 0)
    {
        return $"Luego del ataque su vida es {vida - daño}";
    }
    else
    {
        return $"¡You Died!";
    }
}



void Saludo(string nombre)
{
    Console.WriteLine($"¡¡Bienvenido {nombre}!!");
}
Saludo("Belén Soto");