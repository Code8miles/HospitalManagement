using FluentValidation;
using HospitalManagement.DTOs;

namespace HospitalManagement.Validations {
    public class ShiftDtoValidator : AbstractValidator<ShiftDto> {
        public ShiftDtoValidator() {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(50).WithMessage("Name cannot exceed 50 characters");

            RuleFor(x => x.Department)
                .NotEmpty().WithMessage("Department is required")
                .MaximumLength(50).WithMessage("Department cannot exceed 50 characters");

            RuleFor(x => x.ShiftType)
                .NotEmpty().WithMessage("Shift type is required")
                .MaximumLength(50).WithMessage("Shift type cannot exceed 50 characters");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Phone number is required")
                .MaximumLength(20).WithMessage("Phone cannot exceed 20 characters");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Date is required")
                .LessThanOrEqualTo(DateTime.Today)
                .WithMessage("Date cannot be in the future");
            }
        }
    }