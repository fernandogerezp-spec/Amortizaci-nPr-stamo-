using Spectre.Console;

// ============================================================
//   TABLA DE AMORTIZACIÓN - Trabajo Práctico C#
// ============================================================

// ── 1. SOLICITUD DE DATOS AL USUARIO ────────────────────────

AnsiConsole.Write(
    new FigletText("Amortización")
        .Centered()
        .Color(Color.Cyan1));

AnsiConsole.MarkupLine("[bold cyan]═══════════════════════════════════════════[/]");
AnsiConsole.MarkupLine("[bold white]   Calculadora de Tabla de Amortización[/]");
AnsiConsole.MarkupLine("[bold cyan]═══════════════════════════════════════════[/]\n");

// Monto del préstamo
decimal montoPrestamo = AnsiConsole.Ask<decimal>("[green]Ingrese el monto del préstamo:[/] $");

// Tasa de interés anual
decimal tasaAnual = AnsiConsole.Ask<decimal>("[green]Ingrese la tasa de interés anual (%):[/] ");

// Plazo en meses
int plazoMeses = AnsiConsole.Ask<int>("[green]Ingrese el plazo del préstamo (en meses):[/] ");

// ── 2. CÁLCULO DE LA TASA MENSUAL ───────────────────────────
// i = (l / 100) / 12
decimal tasaMensual = (tasaAnual / 100m) / 12m;

// ── 3. CÁLCULO DE LA CUOTA FIJA ─────────────────────────────
// C = M * i * (1 + i)^n  /  ((1 + i)^n - 1)
double potencia     = Math.Pow((double)(1 + tasaMensual), plazoMeses);
decimal cuotaFija   = montoPrestamo
                      * tasaMensual
                      * (decimal)potencia
                      / ((decimal)potencia - 1);
cuotaFija = Math.Round(cuotaFija, 2);

// ── 4. CONSTRUCCIÓN DE LA TABLA CON SPECTRE.CONSOLE ─────────
AnsiConsole.WriteLine();
AnsiConsole.MarkupLine($"[bold yellow]Cuota fija mensual:[/] [white]${cuotaFija:N2}[/]\n");

var tabla = new Table();
tabla.Border(TableBorder.Rounded);
tabla.BorderColor(Color.Cyan1);
tabla.Title("[bold cyan]Tabla de Amortización[/]");

// Columnas
tabla.AddColumn(new TableColumn("[bold yellow]No. Cuota[/]").Centered());
tabla.AddColumn(new TableColumn("[bold yellow]Pago de Cuota[/]").RightAligned());
tabla.AddColumn(new TableColumn("[bold yellow]Interés a Pagar[/]").RightAligned());
tabla.AddColumn(new TableColumn("[bold yellow]Abono a Capital[/]").RightAligned());
tabla.AddColumn(new TableColumn("[bold yellow]Saldo[/]").RightAligned());

// ── 5. BUCLE FOR: cálculo período a período ──────────────────
decimal saldo = montoPrestamo;

for (int cuota = 1; cuota <= plazoMeses; cuota++)
{
    // Interés del período = saldo actual * tasa mensual
    decimal interesPeriodo = Math.Round(saldo * tasaMensual, 2);

    // Abono a capital = cuota fija - interés del período
    decimal abonoCapital = Math.Round(cuotaFija - interesPeriodo, 2);

    // Actualizar saldo
    saldo = Math.Round(saldo - abonoCapital, 2);

    // En la última cuota, ajustar saldo a 0 por redondeos
    if (cuota == plazoMeses)
        saldo = 0.00m;

    // Color alternado por fila para mejor lectura
    string colorFila = (cuota % 2 == 0) ? "grey" : "white";

    tabla.AddRow(
        $"[{colorFila}]{cuota}[/]",
        $"[{colorFila}]${cuotaFija:N2}[/]",
        $"[{colorFila}]${interesPeriodo:N2}[/]",
        $"[{colorFila}]${abonoCapital:N2}[/]",
        $"[{colorFila}]${saldo:N2}[/]"
    );
}

// Mostrar tabla
AnsiConsole.Write(tabla);

AnsiConsole.MarkupLine("\n[bold green]✔ Cálculo completado exitosamente.[/]");
