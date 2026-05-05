using AutoMapper;
using System.Reflection;

namespace JobHubCQRS.Common.Mappings;

/// <summary>
/// Tự động scan toàn bộ assembly, tìm các class implement IMapFrom&lt;T&gt;
/// và đăng ký mapping tương ứng. Không cần khai báo thủ công từng map.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        ApplyMappingsFromAssembly(Assembly.GetExecutingAssembly());
    }

    private void ApplyMappingsFromAssembly(Assembly assembly)
    {
        var mapFromType = typeof(IMapFrom<>);
        const string mappingMethodName = nameof(IMapFrom<object>.Mapping);

        bool HasInterface(Type t) =>
            t.IsGenericType && t.GetGenericTypeDefinition() == mapFromType;

        var types = assembly.GetExportedTypes()
            .Where(t => t.GetInterfaces().Any(HasInterface))
            .ToList();

        var argumentTypes = new[] { typeof(Profile) };

        foreach (var type in types)
        {
            var instance = Activator.CreateInstance(type);
            var methodInfo = type.GetMethod(mappingMethodName);

            if (methodInfo != null)
            {
                methodInfo.Invoke(instance, [this]);
            }
            else
            {
                // Dùng default interface implementation
                var interfaces = type.GetInterfaces().Where(HasInterface);
                foreach (var @interface in interfaces)
                {
                    var interfaceMethod = @interface.GetMethod(mappingMethodName, argumentTypes);
                    interfaceMethod?.Invoke(instance, [this]);
                }
            }
        }
    }
}
