using AutoMapper;

namespace JobHubCQRS.Common.Mappings;

/// <summary>
/// DTO implement interface này để tự khai báo cách map từ Entity.
/// MappingProfile sẽ tự scan và đăng ký toàn bộ qua Reflection.
/// </summary>
public interface IMapFrom<T>
{
    // Default implementation: map thẳng, không tùy chỉnh
    void Mapping(Profile profile) =>
        profile.CreateMap(typeof(T), GetType());
}
