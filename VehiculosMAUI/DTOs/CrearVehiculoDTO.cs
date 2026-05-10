using System;
using System.Collections.Generic;
using System.Text;

namespace VehiculosMAUI.DTOs
{
    public class CrearVehiculoDTO
    {
        public string Placas { get; set; }
        public int MarcaId { get; set; }
        public string Modelo { get; set; }
        public string Year { get; set; }
    }
}
