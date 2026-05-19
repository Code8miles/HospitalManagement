// Validations/AttendanceDtoValidator.cs
using FluentValidation;
using HospitalManagement.DTOs;

namespace HospitalManagement.Validations {
    public class AttendanceDtoValidator : AbstractValidator<AttendanceDto> {
        public AttendanceDtoValidator() {

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(50).WithMessage("Name cannot exceed 50 characters");

            RuleFor(x => x.ShiftType)
                .NotEmpty().WithMessage("Shift type is required")
                .MaximumLength(50).WithMessage("Shift type cannot exceed 50 characters");

            RuleFor(x => x.Department)
                .NotEmpty().WithMessage("Department is required")
                .MaximumLength(50).WithMessage("Department cannot exceed 50 characters");

            RuleFor(x => x.Start)
                .NotEmpty().WithMessage("Start time is required");

            RuleFor(x => x.End)
                .NotEmpty().WithMessage("End time is required")
                .GreaterThan(x => x.Start)
                .WithMessage("End time must be after start time");
            }
        }
    }