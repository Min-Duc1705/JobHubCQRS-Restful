using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

namespace JobHubCQRS.Common.Logging;

public static class Serilogger
{
    public static Action<HostBuilderContext, LoggerConfiguration> Configure =>
        (context, configuration) =>
        {
            var applicationName = context.HostingEnvironment.ApplicationName?
                .ToLower().Replace(".", "-");
            var environmentName = context.HostingEnvironment.EnvironmentName
                ?? "Development";

            configuration
                // Ghi ra Visual Studio Debug Output
                .WriteTo.Debug()
                // Ghi ra Console với format dễ đọc
                .WriteTo.Console(outputTemplate:
                    "[{Timestamp:HH:mm:ss} {Level:u3}] [{Application}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
                // Ghi ra file, cuộn (roll) theo ngày, giữ tối đa 30 file
                .WriteTo.File(
                    path: $"logs/{applicationName}-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{Application}] {SourceContext} {Message:lj}{NewLine}{Exception}")
                // Gắn thêm thông tin vào mỗi log entry
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithProperty("Environment", environmentName)
                .Enrich.WithProperty("Application", applicationName)
                // Đọc thêm cấu hình từ appsettings.json (có thể override ở đây)
                .ReadFrom.Configuration(context.Configuration);
        };
}
