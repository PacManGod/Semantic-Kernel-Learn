using System.ComponentModel;
using ClaseSK_4.Models;
using Microsoft.SemanticKernel;

namespace ClaseSK_4.Plugins;

public sealed class CafeteriaPlugin
{
    private static readonly IReadOnlyList<MenuItem> Menu =
        [
            new MenuItem("Tinto sumen", 3_000m, true),
            new MenuItem("Agua", 30_000m, true),
            new MenuItem("Sandwich de jamón y queso", 15_000m, true)
        ];

    [KernelFunction("obtenerPosiblesProductos")]
    [Description(
        "Obtiene los productos disponibles en el menú que se pueden comprar con un presupuesto dado."
        )]
    public MenuBuscarResultado obtenerPosiblesProductos(
        [Description("El presupuesto disponible para gastar en productos.")]
        decimal presupuesto)
    {
        if (presupuesto <= 0)
        {
            throw new ArgumentException("El presupuesto debe ser mayor que cero.", nameof(presupuesto));
        }

        var opciones =
            Menu
            .Where(item => item.Disponible && item.Precio <= presupuesto)
            .OrderBy(item => item.Precio)
            .ToArray();

        return new MenuBuscarResultado(presupuesto, opciones);
    }
}
