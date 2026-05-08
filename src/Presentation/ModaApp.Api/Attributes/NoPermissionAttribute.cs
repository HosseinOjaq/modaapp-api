namespace ModaApp.Api.Attributes;

/// <summary>
/// برای متد یا کلاس کنترلری که نباید در لیست مجوزهای پویا بیاید (مثلاً ویترین عمومی).
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class NoPermissionAttribute : Attribute { }