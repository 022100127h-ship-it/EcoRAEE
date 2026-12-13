namespace EcoRAEE.Web.Models.ViewModels;

/// <summary>Indicadores globales de impacto social (Módulo 5 - Reportes).</summary>
public class ReporteViewModel
{
    public int TotalCampanias { get; set; }
    public int TotalParticipantes { get; set; }
    public int TotalEstudiantes { get; set; }
    public int TotalDocentes { get; set; }
    public int TotalCiudadanos { get; set; }
    public int TotalMateriales { get; set; }
    public decimal TotalKgRecolectados { get; set; }

    public List<ParticipantesPorCampania> ParticipantesPorCampania { get; set; } = new();
    public List<RaeePorCampania> RaeePorCampania { get; set; } = new();
    public List<RaeePorTipo> RaeePorTipo { get; set; } = new();
}

public class ParticipantesPorCampania
{
    public string Campania { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}

public class RaeePorCampania
{
    public string Campania { get; set; } = string.Empty;
    public decimal Kg { get; set; }
}

public class RaeePorTipo
{
    public string Tipo { get; set; } = string.Empty;
    public decimal Kg { get; set; }
}
