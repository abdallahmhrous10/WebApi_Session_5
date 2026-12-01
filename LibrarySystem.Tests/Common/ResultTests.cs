using LibrarySystem.Api.Common;

namespace LibrarySystem.Tests.Common;

public class ResultTests
{
    [Fact]
    public void Success_ShouldReturnCorrectData()
    {
        // Arrange
        var expectedData = "Library System";

        // Act
        var result = Result<string>.Success(
            expectedData,
            "Success");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        Assert.Equal(expectedData, result.Data);
        Assert.Equal("Success", result.Message);
    }

    [Fact]
    public void Failure_ShouldReturnError()
    {
        // Act
        var result = Result<string>.Failure(
            "Operation failed",
            "Something went wrong");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        Assert.Contains(
            "Something went wrong",
            result.Errors);
    }
}