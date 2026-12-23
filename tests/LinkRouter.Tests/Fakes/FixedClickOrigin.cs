using LinkRouter.Desktop;
using LinkRouter.Routing;

namespace LinkRouter.Tests.Fakes;

sealed class FixedClickOrigin(ClickOrigin origin) : IClickOriginReader
{
    public ClickOrigin Read() => origin;
}
