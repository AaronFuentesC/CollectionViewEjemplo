using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using SQLite;

namespace CollectionViewEjemplo
{
    public class ServicioBDLocal
    {
        private const string NOMBRE_DB = "mibase"; 
        private readonly SQLite.SQLiteAsyncConnection _conexion;

        public ServicioBDLocal()
        {
            /*
#if DEBUG
            BorrarBaseDatos();
#endif*/

            var ruta = Path.Combine(
                FileSystem.AppDataDirectory, NOMBRE_DB);

            _conexion = new SQLiteAsyncConnection(ruta);

            _conexion.CreateTableAsync<Models.Equipo>().Wait();
            _conexion.CreateTableAsync<Models.Jugador>().Wait();



        }
        public async Task<List<Models.Equipo>> ObtenerEquipos()
        {
            return await _conexion.Table<Models.Equipo>().ToListAsync();
        }

        public async Task<List<Models.Jugador>> ObtenerJugadoresPorEquipo(int equipoId)
        {
            return await _conexion.Table<Models.Jugador>()
                .Where(j => j.EquipoId == equipoId)
                .ToListAsync();
        }
        public async Task<Models.Equipo> ObtenerEquipoCompleto(int id)
        {
            var equipo = await ObtenerPorId(id);
            equipo.Jugadores = await ObtenerJugadoresPorEquipo(id);
            return equipo;
        }

        public async Task<Models.Equipo> ObtenerPorId(int id)
        {
            return await _conexion.Table<Models.Equipo>()
                .Where(e => e.id == id)
                .FirstOrDefaultAsync();
        }


        public async Task InicializarDatosAsync()
        {
            var equiposEnBd = await ObtenerEquipos();
            if (equiposEnBd.Any())
                return;

            using var stream = await FileSystem.OpenAppPackageFileAsync("data.json");
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            var equipos = JsonSerializer.Deserialize<List<Models.Equipo>>(json);

            foreach (var equipo in equipos)
            {
                await _conexion.InsertAsync(equipo);

                if (equipo.Jugadores != null)
                {
                    foreach (var jugador in equipo.Jugadores)
                    {
                        jugador.EquipoId = equipo.id;
                        await _conexion.InsertAsync(jugador);
                    }
                }
            }
        }




        public async Task CrearEquipo(Models.Equipo equipo)
        {
            await _conexion.InsertAsync(equipo);
        }
        public async Task ActualizarEquipo(Models.Equipo equipo)
        {
            await _conexion.UpdateAsync(equipo);
        }
        public async Task EliminarEquipo(Models.Equipo equipo)
        {
            await _conexion.DeleteAsync(equipo);
        }
        public static void BorrarBaseDatos()
        {
            var path = Path.Combine(
                FileSystem.AppDataDirectory, "mibase");

            if (File.Exists(path))
                File.Delete(path);
        }


    }
}
