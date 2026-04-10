Console.WriteLine("1 Emergencia\n2 Consulta\n3 Pediatría\n4 Traumatología");
int tipo = int.Parse(Console.ReadLine());

int edad = int.Parse(Console.ReadLine());
double temp = double.Parse(Console.ReadLine());
int oxigeno = int.Parse(Console.ReadLine());
int dolor = int.Parse(Console.ReadLine());
int presion = int.Parse(Console.ReadLine());

if (edad < 0 || temp < 30 || temp > 45 || oxigeno < 0 || oxigeno > 100 || dolor < 0 || dolor > 10)
{
    Console.WriteLine("Error");
    return;
}

int prioridad = 3;
string accion = "Consulta normal";

switch (tipo)
{
    case 1:
        if (oxigeno < 90)
        {
            prioridad = 1;
            accion = "Reanimación";
        }
        else if (temp >= 39 && dolor >= 8)
        {
            prioridad = 2;
            accion = "Urgente";
        }
        break;

    case 3:
        if (edad < 12)
        {
            if (temp >= 38)
            {
                prioridad = 2;
                accion = "Observación";
            }
        }
        break;
}

Console.WriteLine(prioridad);
Console.WriteLine(accion);
