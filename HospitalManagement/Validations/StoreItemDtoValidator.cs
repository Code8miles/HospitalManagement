using FluentValidation;
using HospitalManagement.DTOs;

namespace HospitalManagement.Validations {
    public class StoreItemDtoValidator: AbstractValidator<StoreItemDto> {

        public StoreItemDtoValidator() { 
            
            RuleFor(x  => x.Name).NotEmpty()
                .WithMessage("Item name is required").MaximumLength(100);

            RuleFor(x => x.TotalQuantity).NotEmpty()
                .WithMessage("Toatl quantity must be greater than zero");

            RuleFor(x => x.DateAdded)
                .NotEqual(DateTime.MinValue).WithMessage("Date is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Date can not be in the future");
            }

        
        }
    }
