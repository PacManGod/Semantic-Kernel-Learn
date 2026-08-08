namespace ClaseSK_4.Models;

public sealed record MenuItem(
    string Nombre,
    decimal Precio,
    bool Disponible
    );

public sealed record MenuBuscarResultado(
    decimal Presupuesto,
    IReadOnlyList<MenuItem> Opciones
    );
