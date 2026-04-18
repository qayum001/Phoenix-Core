using Microsoft.AspNetCore.Mvc.Testing;
namespace Phoenix.Core.Api.Test.Setups;

// TODO: можно настроить отдельную бд для интеграционных тестов
public class CustomWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class;