using System;
using System.Collections.Generic;
using System.Text;

namespace VehiculosMAUI.DTOs
{
    public class VehiculoDTO
    {
        public int Id { get; set; }
        public int MarcaId { get; set; }
        public MarcaDTO Marca { get; set; }
        public string Modelo { get; set; }
        public string Year { get; set; }
        public string Placas { get; set; }
    }
}
