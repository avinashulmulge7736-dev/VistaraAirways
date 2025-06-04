using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace VistaraAirways.Models
{
    public class Flight
    {
        [Key]
        public int FCode { get; set; }

        [Required(ErrorMessage = "Flight name is required")]
        [Display(Name = "Flight Name")]
        public string FName { get; set; }

        [Required(ErrorMessage = "Source is required")]
        public string Source { get; set; }

        [Required(ErrorMessage = "Destination is required")]
        public string Destination { get; set; }

        [Required(ErrorMessage = "Arrival time is required")]
        [Display(Name = "Arrival Time")]
        public string Arrival { get; set; }

        [Required(ErrorMessage = "Departure time is required")]
        [Display(Name = "Departure Time")]
        public string Depature { get; set; }
    }

    public class Booking
    {
        [Required(ErrorMessage = "Flight date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Flight Date")]
        public DateTime FlyDate { get; set; }

        [Required(ErrorMessage = "Passenger name is required")]
        [StringLength(50)]
        [Display(Name = "Passenger Name")]
        public string Pass_Name { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(100)]
        [Display(Name = "Address")]
        public string Addr { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Enter a valid 10-digit phone number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Class is required")]
        [Display(Name = "Travel Class")]
        public string Class { get; set; }

        [Required(ErrorMessage = "Seat number is required")]
        [Display(Name = "Seat Number")]
        public string SeatNo { get; set; }

        [Required(ErrorMessage = "Credit card number is required")]
        [Display(Name = "Credit Card Number")]
        [DataType(DataType.CreditCard)]
        public string CrdtNo { get; set; }

        [Required(ErrorMessage = "Fare amount is required")]
        [Range(0.01, 100000, ErrorMessage = "Fare must be greater than 0")]
        public decimal Fare { get; set; }

        [Required]
        public int FCode { get; set; }
    }
}
