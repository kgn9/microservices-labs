using NSubstitute;
using TaskTwo;
using Xunit;

namespace Lab1.Tests;

public class LibraryAsyncWrapperTests
{
    private readonly ILibraryOperationService _libraryOperationService;
    private readonly LibraryAsyncWrapper _wrapper;

    public LibraryAsyncWrapperTests()
    {
        _libraryOperationService = Substitute.For<ILibraryOperationService>();
        _wrapper = new LibraryAsyncWrapper(_libraryOperationService);
    }

    [Fact]
    public async Task SendAsyncHandleOperationResultTest()
    {
        // Arrange
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        byte[] expectedData = new byte[] { 4, 5, 6 };
        var cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;

        Guid capturedRequestId = Guid.Empty;
        _libraryOperationService
            .When(x => x.BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>()))
            .Do(x => capturedRequestId = x.Arg<Guid>());

        // Act
        Task<ResponseModel> task = _wrapper.SendAsync(request, cancellationToken);
        _wrapper.HandleOperationResult(capturedRequestId, expectedData);
        ResponseModel result = await task;

        // Assert
        Assert.Equal(expectedData, result.Data);
    }

    [Fact]
    public async Task SendAsyncHandleOperationErrorCalledTest()
    {
        // Arrange
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        var expectedException = new InvalidOperationException("Test error");
        var cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;

        Guid capturedRequestId = Guid.Empty;
        _libraryOperationService
            .When(x => x.BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>()))
            .Do(x => capturedRequestId = x.Arg<Guid>());

        // Act
        Task<ResponseModel> task = _wrapper.SendAsync(request, cancellationToken);
        _wrapper.HandleOperationError(capturedRequestId, expectedException);

        // Assert
        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(() => task);
        Assert.Equal(expectedException.Message, exception.Message);
    }

    [Fact]
    public async Task SendAsyncCancelledTokenTest()
    {
        // Arrange
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act
        Task<ResponseModel> task = _wrapper.SendAsync(request, cts.Token);

        // Assert
        await Assert.ThrowsAsync<TaskCanceledException>(() => task);
        _libraryOperationService.DidNotReceive().BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsyncTokenCancelledAfterCallTest()
    {
        // Arrange
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        var cts = new CancellationTokenSource();

        Guid capturedRequestId = Guid.Empty;
        _libraryOperationService
            .When(x => x.BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>()))
            .Do(x => capturedRequestId = x.Arg<Guid>());

        // Act
        Task<ResponseModel> task = _wrapper.SendAsync(request, cts.Token);
        cts.Cancel();

        // Assert
        await Assert.ThrowsAsync<TaskCanceledException>(() => task);
    }

    [Fact]
    public async Task SendAsyncBeginOperationCallsHandleOperationResultTest()
    {
        // Arrange
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        byte[] expectedData = new byte[] { 4, 5, 6 };
        var cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;

        _libraryOperationService
            .When(x => x.BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>()))
            .Do(x =>
            {
                Guid requestId = x.Arg<Guid>();
                _wrapper.HandleOperationResult(requestId, expectedData);
            });

        // Act
        ResponseModel result = await _wrapper.SendAsync(request, cancellationToken);

        // Assert
        Assert.Equal(expectedData, result.Data);
    }

    [Fact]
    public async Task SendAsyncBeginOperationCallsHandleOperationErrorTest()
    {
        // Arrange
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        var expectedException = new InvalidOperationException("Immediate error");
        var cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;

        _libraryOperationService
            .When(x => x.BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>()))
            .Do(x =>
            {
                Guid requestId = x.Arg<Guid>();
                _wrapper.HandleOperationError(requestId, expectedException);
            });

        // Act
        Task<ResponseModel> task = _wrapper.SendAsync(request, cancellationToken);

        // Assert
        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(() => task);
        Assert.Equal(expectedException.Message, exception.Message);
    }

    [Fact]
    public async Task SendAsyncBeginOperationCancelsTokenTest()
    {
        // Arrange
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        var cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;

        _libraryOperationService
            .When(x => x.BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>()))
            .Do(x =>
            {
                cancellationTokenSource.Cancel();
            });

        // Act
        Task<ResponseModel> task = _wrapper.SendAsync(request, cancellationToken);

        // Assert
        await Assert.ThrowsAsync<TaskCanceledException>(() => task);
    }
}