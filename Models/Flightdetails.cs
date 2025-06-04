using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace VistaraAirways.Models
{
    public class Flightdetails
    {
        [Key] // Primary key
        public int FCode { get; set; }

        [Required]
        [StringLength(50)]
        public string FName { get; set; }

        [Required]
        [StringLength(50)]
        public string Source { get; set; }

        [Required]
        [StringLength(50)]
        public string Destination { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Arrival { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Depature { get; set; }


        // FlightStatus table properties
        [Range(0, int.MaxValue)]
        public int Exe_Seats { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Exe_Fare { get; set; }

        [Range(0, int.MaxValue)]
        public int Eco_Seats { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Eco_Fare { get; set; }

        [Range(0, int.MaxValue)]
        public int Bus_Seats { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Bus_Fare { get; set; }
    }
}