using EcoRAEE.Web.Models;

namespace EcoRAEE.Web.Data;

/// <summary>
/// Carga datos de ejemplo iniciales para la demostración del sistema EcoRAEE UAC.
/// </summary>
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Campanias.Any()) return;

        var c1 = new Campania
        {
            Nombre = "Reciclatón RAEE UAC 2026-I",
            Fecha = new DateTime(2026, 4, 22),
            Lugar = "Campus Universitario - Explanada central",
            Responsable = "Comisión de Responsabilidad Social Universitaria",
            Descripcion = "Jornada de recolección de residuos electrónicos abierta a estudiantes, docentes y comunidad."
        };
        var c2 = new Campania
        {
            Nombre = "Sensibilización e-waste - Facultad de Ingeniería",
            Fecha = new DateTime(2026, 5, 15),
            Lugar = "Pabellón de Ingeniería de Sistemas",
            Responsable = "Mtro. Ing. Luis Alvaro Monzón Condori",
            Descripcion = "Charlas y talleres sobre el manejo adecuado de aparatos eléctricos y electrónicos en desuso."
        };
        db.Campanias.AddRange(c1, c2);
        db.SaveChanges();

        db.Participantes.AddRange(
            new Participante { NombreCompleto = "Paolo Acurio", Tipo = TipoParticipante.Estudiante, Documento = "022100127", Correo = "022100127h@uandina.edu.pe", CampaniaId = c1.Id },
            new Participante { NombreCompleto = "Luis Alvaro Monzón Condori", Tipo = TipoParticipante.Docente, Documento = "DOC-1021", CampaniaId = c1.Id },
            new Participante { NombreCompleto = "María Quispe Huamán", Tipo = TipoParticipante.Ciudadano, Documento = "44556677", CampaniaId = c1.Id },
            new Participante { NombreCompleto = "Carlos Mamani Ríos", Tipo = TipoParticipante.Estudiante, Documento = "022100201", CampaniaId = c2.Id }
        );

        db.Materiales.AddRange(
            new MaterialEducativo { Titulo = "¿Qué son los RAEE?", Tipo = TipoMaterial.Infografia, Autor = "RSU UAC", Descripcion = "Infografía introductoria sobre residuos de aparatos eléctricos y electrónicos.", FechaPublicacion = new DateTime(2026, 4, 1) },
            new MaterialEducativo { Titulo = "Manejo responsable de e-waste", Tipo = TipoMaterial.Video, Autor = "Escuela de Ing. de Sistemas", Url = "https://www.youtube.com/", FechaPublicacion = new DateTime(2026, 4, 10) },
            new MaterialEducativo { Titulo = "Guía de clasificación de RAEE", Tipo = TipoMaterial.DocumentoPdf, Autor = "RSU UAC", FechaPublicacion = new DateTime(2026, 4, 12) }
        );

        db.Recolecciones.AddRange(
            new RecoleccionRAEE { Tipo = TipoResiduo.Computo, CantidadKg = 45.5m, Lugar = "Explanada central", Fecha = new DateTime(2026, 4, 22), CampaniaId = c1.Id },
            new RecoleccionRAEE { Tipo = TipoResiduo.Moviles, CantidadKg = 8.25m, Lugar = "Explanada central", Fecha = new DateTime(2026, 4, 22), CampaniaId = c1.Id },
            new RecoleccionRAEE { Tipo = TipoResiduo.Baterias, CantidadKg = 12.0m, Lugar = "Pabellón de Ingeniería", Fecha = new DateTime(2026, 5, 15), CampaniaId = c2.Id }
        );

        db.SaveChanges();
    }
}
