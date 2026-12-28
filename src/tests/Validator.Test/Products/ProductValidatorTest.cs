using CommonTestUtilities.Requests;
using MaisSabor.Application.UseCases.Products;
using MaisSabor.Domain.Enums;
using MaisSabor.Domain.ValueObjects;
using MaisSabor.Exception;
using Shouldly;

namespace Validator.Test.Products;

public class ProductValidatorTest
{
    [Fact]
    public void Success()
    {
        // Arrange
        var validator = new ProductValidator();
        var request = RequestProductBuilder.Build();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(ProductCategory.Protein)]
    [InlineData(ProductCategory.SideDish)]
    public void SuccessWithoutPrice(ProductCategory category)
    {
        // Arrange
        var validator = new ProductValidator();
        var request = RequestProductBuilder.Build(category);

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void SuccessPriceIgnoredForProtein()
    {
        // Arrange
        var validator = new ProductValidator();
        var request = RequestProductBuilder.Build(ProductCategory.Protein);
        request.Price = -10;

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void SuccessPriceIgnoredForSideDish()
    {
        // Arrange
        var validator = new ProductValidator();
        var request = RequestProductBuilder.Build(ProductCategory.SideDish);
        request.Price = -10;

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ErrorNameEmpty(string name)
    {
        // Arrange
        var validator = new ProductValidator();
        var request = RequestProductBuilder.Build();
        request.Name = name;

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem();
        result.Errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessageException.PRODUCT_NAME_EMPTY));
    }

    [Fact]
    public void ErrorNameTooLong()
    {
        // Arrange
        var validator = new ProductValidator();
        var request = RequestProductBuilder.Build();
        request.Name = new string('a', MaisSaborRuleConstants.PRODUCT_NAME_MAX_LENGTH + 1);

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem();
        result.Errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessageException.PRODUCT_NAME_TOO_LONG));
    }

    [Fact]
    public void ErrorCategoryInvalid()
    {
        // Arrange
        var validator = new ProductValidator();
        var request = RequestProductBuilder.Build();
        request.Category = (ProductCategory)99;

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem();
        result.Errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessageException.PRODUCT_CATEGORY_INVALID));
    }

    [Theory]
    [InlineData(ProductCategory.Drink)]
    [InlineData(ProductCategory.Dessert)]
    public void ErrorPriceRequired(ProductCategory category)
    {
        // Arrange
        var validator = new ProductValidator();
        var request = RequestProductBuilder.Build(category);
        request.Price = null;

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem();
        result.Errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessageException.PRODUCT_PRICE_REQUIRED));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ErrorPriceInvalid(int price)
    {
        // Arrange
        var validator = new ProductValidator();
        var request = RequestProductBuilder.Build();
        request.Price = price;

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem();
        result.Errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessageException.PRODUCT_PRICE_INVALID));
    }
}
