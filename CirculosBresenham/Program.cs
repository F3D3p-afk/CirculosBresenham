using System;
using System.Numerics;
using Raylib_cs;

const int ancho = 900;
const int alto = 650;

Vector2 centro = Vector2.Zero;
bool esperandoRadio = false;
bool circuloListo = false;
bool mostrarCuadricula = true;
int radio = 0;

Raylib.InitWindow(ancho, alto, "Circulos con Bresenham");
Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    Vector2 mouse = Raylib.GetMousePosition();

    if (Raylib.IsKeyPressed(KeyboardKey.C))
    {
        esperandoRadio = false;
        circuloListo = false;
        radio = 0;
    }

    if (Raylib.IsKeyPressed(KeyboardKey.G))
    {
        mostrarCuadricula = !mostrarCuadricula;
    }

    if (Raylib.IsMouseButtonPressed(MouseButton.Left))
    {
        if (esperandoRadio)
        {
            radio = CalcularRadio(centro, mouse);
            circuloListo = true;
            esperandoRadio = false;
        }
        else
        {
            centro = mouse;
            radio = 0;
            circuloListo = false;
            esperandoRadio = true;
        }
    }

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.RayWhite);

    if (mostrarCuadricula)
    {
        for (int x = 0; x < ancho; x += 25)
            Raylib.DrawLine(x, 0, x, alto, Color.LightGray);

        for (int y = 0; y < alto; y += 25)
            Raylib.DrawLine(0, y, ancho, y, Color.LightGray);
    }

    int xc = (int)centro.X;
    int yc = (int)centro.Y;

    if (esperandoRadio || circuloListo)
    {
        Raylib.DrawPixel(xc, yc, Color.Orange);
        Raylib.DrawText($"Centro: ({xc}, {yc})", 20, 106, 18, Color.DarkGray);
    }

    if (esperandoRadio)
    {
        int radioTemporal = CalcularRadio(centro, mouse);
        Raylib.DrawCircleLines(xc, yc, radioTemporal, Color.Gray);
        Raylib.DrawText($"Vista previa: r = {radioTemporal} px", 20, 78, 20, Color.Gray);
    }

    if (circuloListo)
    {
        DibujarCirculoBresenham(xc, yc, radio, Color.DarkBlue);
        Raylib.DrawText($"Circulo confirmado: r = {radio} px", 20, 78, 20, Color.DarkBlue);
    }

    Raylib.DrawText("Clic 1: centro | Clic 2: confirmar radio", 20, 18, 22, Color.DarkBlue);
    Raylib.DrawText("C: limpiar | G: cuadricula | ESC: salir", 20, 48, 18, Color.DarkGray);
    Raylib.DrawText($"Mouse: ({(int)mouse.X}, {(int)mouse.Y})", 20, 132, 18, Color.DarkGray);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();

static int CalcularRadio(Vector2 centro, Vector2 borde)
{
    return (int)MathF.Round(Vector2.Distance(centro, borde));
}

static void DibujarCirculoBresenham(int xc, int yc, int radio, Color color)
{
    int x = 0;
    int y = radio;
    int e = 3 - 2 * radio;

    while (x <= y)
    {
        DibujarOchoPuntos(xc, yc, x, y, color);

        if (e < 0)
        {
            e += 4 * x + 6;
        }
        else
        {
            e += 4 * (x - y) + 10;
            y--;
        }

        x++;
    }
}

static void DibujarOchoPuntos(int xc, int yc, int x, int y, Color color)
{
    Raylib.DrawPixel(xc + x, yc + y, color);
    Raylib.DrawPixel(xc - x, yc + y, color);
    Raylib.DrawPixel(xc + x, yc - y, color);
    Raylib.DrawPixel(xc - x, yc - y, color);

    Raylib.DrawPixel(xc + y, yc + x, color);
    Raylib.DrawPixel(xc - y, yc + x, color);
    Raylib.DrawPixel(xc + y, yc - x, color);
    Raylib.DrawPixel(xc - y, yc - x, color);
}
