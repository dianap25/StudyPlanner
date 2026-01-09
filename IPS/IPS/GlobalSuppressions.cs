using System.Diagnostics.CodeAnalysis;

[assembly: SuppressMessage(
    "Design",
    "CA1515:Consider making public types internal",
    Justification = "ASP.NET Core public API"
)]

[assembly: SuppressMessage(
    "Design",
    "CA1852:Consider add to internal types sealed",
    Justification = "ASP.NET Core Identity scaffolded code"
)]

