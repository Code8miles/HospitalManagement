using FluentValidation;
using HospitalManagement.DTOs;
using HospitalManagement.Models;

namespace HospitalManagement.Validations {
    public class CollectionItemDtovalidator : AbstractValidator<StoreCollectionDto> {

        public CollectionItemDtovalidator() {

            RuleFor(x => x.StoreItemId).GreaterThan(0)
                .WithMessage("Please select a valid item name");

            RuleFor(x => x.QuantityCollected).GreaterThan(0)
                .WithMessage("Quantity collected must be greater than zero");

            RuleFor(x => x.DateCollected)
                .NotEqual(DateTime.MinValue).WithMessage("Date is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Date cannot be in the future");
            }
        }
    }
