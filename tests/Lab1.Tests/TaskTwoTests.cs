using Lab1.TaskTwo;
using NSubstitute;
using Xunit;

namespace Lab1.Tests;

public class TaskTwoTests
{
    private readonly ILibraryOperationService _libraryOperationService;
    private readonly LibraryAsyncWrapper _wrapper;

    public TaskTwoTests()
    {
        _libraryOperationService = Substitute.For<ILibraryOperationService>();
        _wrapper = new LibraryAsyncWrapper(_libraryOperationService);
    }

    [Fact]
    public async Task SendAsyncHandleOperationResultTest()
    {
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        byte[] expectedData = new byte[] { 4, 5, 6 };
        var cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;

        Guid capturedRequestId = Guid.Empty;
        _libraryOperationService
            .When(x => x.BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>()))
            .Do(x => capturedRequestId = x.Arg<Guid>());

        Task<ResponseModel> task = _wrapper.SendAsync(request, cancellationToken);
        _wrapper.HandleOperationResult(capturedRequestId, expectedData);
        ResponseModel result = await task;

        Assert.Equal(expectedData, result.Data);
    }

    [Fact]
    public async Task SendAsyncHandleOperationErrorCalledTest()
    {
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        var expectedException = new InvalidOperationException("Test error");
        var cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;

        Guid capturedRequestId = Guid.Empty;
        _libraryOperationService
            .When(x => x.BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>()))
            .Do(x => capturedRequestId = x.Arg<Guid>());

        Task<ResponseModel> task = _wrapper.SendAsync(request, cancellationToken);
        _wrapper.HandleOperationError(capturedRequestId, expectedException);

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(() => task);
        Assert.Equal(expectedException.Message, exception.Message);
    }

    [Fact]
    public async Task SendAsyncCancelledTokenTokenTest()
    {
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        var cts = new CancellationTokenSource();
        cts.Cancel();

        Task<ResponseModel> task = _wrapper.SendAsync(request, cts.Token);

        await Assert.ThrowsAsync<TaskCanceledException>(() => task);
        _libraryOperationService.DidNotReceive().BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsyncTokenCancelledAfterCallTest()
    {
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        var cts = new CancellationTokenSource();

        Guid capturedRequestId = Guid.Empty;
        _libraryOperationService
            .When(x => x.BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>()))
            .Do(x => capturedRequestId = x.Arg<Guid>());

        Task<ResponseModel> task = _wrapper.SendAsync(request, cts.Token);
        cts.Cancel();

        await Assert.ThrowsAsync<TaskCanceledException>(() => task);
    }

    [Fact]
    public async Task SendAsyncBeginOperationCallsHandleOperationResultTest()
    {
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

        ResponseModel result = await _wrapper.SendAsync(request, cancellationToken);

        Assert.Equal(expectedData, result.Data);
    }

    [Fact]
    public async Task SendAsyncBeginOperationCallsHandleOperationErrorTest()
    {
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

        Task<ResponseModel> task = _wrapper.SendAsync(request, cancellationToken);

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(() => task);
        Assert.Equal(expectedException.Message, exception.Message);
    }

    [Fact]
    public async Task SendAsyncBeginOperationCancelsTokenTest()
    {
        var request = new RequestModel("Method", new byte[] { 1, 2, 3 });
        var cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;

        _libraryOperationService
            .When(x => x.BeginOperation(Arg.Any<Guid>(), Arg.Any<RequestModel>(), Arg.Any<CancellationToken>()))
            .Do(x =>
            {
                CancellationToken token = x.Arg<CancellationToken>();
                if (!token.IsCancellationRequested)
                {
                    var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
                    cts.Cancel();
                }
            });

        Task<ResponseModel> task = _wrapper.SendAsync(request, cancellationToken);

        await Assert.ThrowsAsync<TaskCanceledException>(() => task);
    }
}