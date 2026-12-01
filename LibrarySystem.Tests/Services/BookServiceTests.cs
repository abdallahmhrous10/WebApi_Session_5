using AutoMapper;
using LibrarySystem.Api.Common;
using LibrarySystem.Api.Data;
using LibrarySystem.Api.Data.Repositories;
using LibrarySystem.Api.Data.Services;
using LibrarySystem.Api.Dtos.Books;
using LibrarySystem.Api.Models;
using Microsoft.Extensions.Logging;
using Moq;

namespace LibrarySystem.Tests.Services;

public class BookServiceTests
{
    private readonly Mock<IBookRepository> _bookRepository;
    private readonly Mock<IAuthorRepository> _authorRepository;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IMapper> _mapper;

    private readonly BookService _bookService;

    public BookServiceTests()
    {
        _bookRepository = new Mock<IBookRepository>();
        _authorRepository = new Mock<IAuthorRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _mapper = new Mock<IMapper>();

        var logger = Mock.Of<ILogger<BookService>>();

        _bookService = new BookService(
            _bookRepository.Object,
            _authorRepository.Object,
            _unitOfWork.Object,
            _mapper.Object,
            logger);
    }

    [Fact]
    public async Task CreateAsync_WhenAuthorDoesNotExist_ReturnsFailure()
    {
        // Arrange
        var dto = new CreateBookDto
        {
            Title = "Learning C#",
            ISBN = "9781234567890",
            AuthorId = 99
        };

        _authorRepository
            .Setup(repo => repo.GetByIdAsync(
                99,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Author?)null);

        // Act
        var result = await _bookService.CreateAsync(dto);

        // Assert
        Assert.False(result.IsSuccess);

        Assert.Equal(400, result.StatusCode);

        Assert.Contains(
            "does not exist",
            result.Message);

        _bookRepository.Verify(
            repo => repo.AddAsync(
                It.IsAny<Book>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _unitOfWork.Verify(
            unit => unit.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenIsbnAlreadyExists_ReturnsConflict()
    {
        // Arrange
        var dto = new CreateBookDto
        {
            Title = "Learning C#",
            ISBN = "9781234567890",
            AuthorId = 1
        };

        var author = new Author
        {
            Id = 1,
            Name = "Ahmed Mohamed",
            BirthDate = new DateTime(1985, 5, 15)
        };

        _authorRepository
            .Setup(repo => repo.GetByIdAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(author);

        _bookRepository
            .Setup(repo => repo.IsbnExistsAsync(
                dto.ISBN,
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _bookService.CreateAsync(dto);

        // Assert
        Assert.False(result.IsSuccess);

        Assert.Equal(409, result.StatusCode);

        Assert.Contains(
            "ISBN already exists",
            result.Message);

        _bookRepository.Verify(
            repo => repo.AddAsync(
                It.IsAny<Book>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _unitOfWork.Verify(
            unit => unit.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}