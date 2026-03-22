using AutoMapper;
using CrudApi.Application.DTOs;
using CrudApi.Domain.Entities;

namespace CrudApi.Application.Mappings;

/// <summary>
/// AutoMapper profile for mapping between <see cref="StockAsset"/> and DTOs.
/// </summary>
public class AssetMappingProfile : Profile
{
    public AssetMappingProfile()
    {
        CreateMap<StockAsset, AssetResponse>();
    }
}
