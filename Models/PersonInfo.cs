using System.ComponentModel.DataAnnotations;

namespace AWS_Testing.Models
{
    public class PersonInfo
    {
        [Required]
        [Display(Name = "Name in Full")]
        public string FullName { get; set; }

        [Required]
        [Display(Name = "ID No")]
        public string IdNo { get; set; }

        [Required]
        [Display(Name = "Current Working Place")]
        public string CurrentWorkingPlace { get; set; }

        [Required]
        [Display(Name = "Last School Attended")]
        public string LastSchoolAttended { get; set; }
    }
}