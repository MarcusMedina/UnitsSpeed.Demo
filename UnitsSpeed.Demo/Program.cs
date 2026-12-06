using MarcusMedina.Units.Speed.Metric;
using MarcusMedina.Units.Speed.US;
using MarcusMedina.Units.Speed.Nautical;
using MarcusMedina.Units.Speed.Scientific;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("MarcusMedina.Units.Speed: strongly typed speed unit conversion for .NET.");
Console.WriteLine("This demo shows conversion across metric, US customary, nautical and scientific units.");
Console.WriteLine();
Divider("Units.Speed Demo – Speed conversion, made fluent");

Divider("Metric & US");
var car = 120.KilometersPerHour();
Console.WriteLine($"120 km/h                : {car}");
Console.WriteLine($"-> mph                  : {car.ToMilesPerHour():F1}");

Divider("Nautical");
var ship = 15.Knots();
Console.WriteLine($"15 knots                : {ship}");
Console.WriteLine($"-> km/h                 : {ship.ToKilometersPerHour():F1}");

Divider("Scientific — no truck should ever hit this by accident");
var jet = 1.2.Mach();
Console.WriteLine($"1.2 Mach                : {jet}");
Console.WriteLine($"1 speed of light -> m/s : {1.SpeedOfLight().ToMetersPerSecond():N0}");

Divider("Arithmetic & comparisons");
var total = car + 10.KilometersPerHour();
Console.WriteLine($"120 km/h + 10 km/h      : {total}");
Console.WriteLine($"jet > car               : {jet > car}");

Divider("DEMO COMPLETE – Speed math has never been this fluent (and no trucks broke causality)!");

void Divider(string title)
{
    Console.WriteLine("\n=============================================");
    Console.WriteLine(" " + title);
    Console.WriteLine("=============================================\n");
}
