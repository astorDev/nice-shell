- [ ] Implement functionality described in the [README](README.md) using [Code Reference](#code-reference)
  
## Code Reference

```csharp
class ShimGenerator(IEnumerable<ISingleShimGenerator> generators);

interface ISingleShimGenerator
{
    Copaster.File Generate(); // see README
}

class BashShimGenerator : ISingleShimGenerator {}
class CmdShimGenerator : ISingleShimGenerator {}
```