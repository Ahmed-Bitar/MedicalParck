using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MedicalPark.Models
{
    public enum Status
    {
        Waiting = 1,
        Preparing = 2,
        InOperation = 3,
        Recovery = 4,
        Finished = 5,
        Cancelled = 6
    }

    public class SurgicalOperation
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateTime OperationStartTime { get; set; } = DateTime.Now;

        [Required]
        [Range(1, 1440, ErrorMessage = "Duration must be between 1 and 1440 minutes.")]
        public int DurationInMinutes { get; set; }

        public string? CreatedByAdminName { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Cost must be a non-negative number.")]
        public int CostOfOperation { get; set; }

        [Required]
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        [Required]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        [Required]
        public int NurseId { get; set; }
        public Nurse? Nurse { get; set; }

        [Required]
        public int RoomId { get; set; }
        public Room? Room { get; set; }

        public string? PatientName { get; set; }
        public string? DoctorName { get; set; }
        public string? NurseName { get; set; }
        public string? RoomName { get; set; }

        [Required]
        public Status Status { get; set; } = Status.Waiting;

        public bool IsPatientDischarged { get; set; } = false;
        public bool IsDeleted { get; set; } = false;

        public ICollection<PatientConditionAfterSurgery> PatientConditions { get; set; } = new List<PatientConditionAfterSurgery>();
    }
}
