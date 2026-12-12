namespace HemolinkWeb.Services;

public class ElegibilidadService
{
    public (bool elegible, string motivo) Calcular(DateTime? fechaUltima, decimal? peso, int? edad)
    {
        if (peso is null || peso < 50) return (false, "Peso menor a 50 kg");
        if (edad is null || edad < 18 || edad > 65) return (false, "Edad fuera de rango");
        if (fechaUltima is null) return (true, "Primera donación");

        var dias = (DateTime.UtcNow - fechaUltima.Value).Days;
        const int minimo = 120;

        return dias >= minimo
            ? (true, $"Última donación hace {dias} días")
            : (false, $"Debe esperar {minimo - dias} días más");
    }
}