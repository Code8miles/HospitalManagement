// EmployeeDtoValidator.cs
using FluentValidation;
using HospitalManagement.DTOs;

namespace HospitalManagement.Validations {
    public class EmployeeDtoValidator : AbstractValidator<EmployeeDto> {
        public EmployeeDtoValidator() {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full Name is required")
                .MaximumLength(100).WithMessage("Full Name cannot exceed 100 characters");

            RuleFor(x => x.Position)
                .NotEmpty().WithMessage("Position is required")
                .MaximumLength(100).WithMessage("Position cannot exceed 100 characters");

            RuleFor(x => x.Department)
                .NotEmpty().WithMessage("Department is required")
                .MaximumLength(100).WithMessage("Department cannot exceed 100 characters");

            RuleFor(x => x.HireDate)
                .NotEqual(DateTime.MinValue).WithMessage("Hire date is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Hire date cannot be in the future");

            RuleFor(x => x.Salary)
                .GreaterThan(0).WithMessage("Salary must be greater than zero")
                .LessThanOrEqualTo(10_000_000).WithMessage("Salary value is unrealistically high");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Please enter a valid email address")
                .MaximumLength(150).WithMessage("Email cannot exceed 150 characters");

            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("Phone cannot exceed 20 characters")
                .Matches(@"^\+?[0-9\s\-\(\)]+$").WithMessage("Please enter a valid phone number")
                .When(x => !string.IsNullOrEmpty(x.Phone));
            }
        }
    }