using AutoMapper;
using _04_WebArayuzu.Models;
using _04_WebArayuzu.ViewModels;

namespace _04_WebArayuzu.Mapping;

// ============================================================
//  AUTOMAPPER PROFİLİ (hocanın Mapping/MapProfile.cs düzeni)
//  Entity <-> ViewModel dönüşümleri tek yerde tanımlanır.
//  ReverseMap(): iki yönlü eşleme (entity -> model ve model -> entity).
// ============================================================

public class MapProfile : Profile
{
    public MapProfile()
    {
        CreateMap<TahminKaydi, TahminKaydiModel>().ReverseMap();
    }
}
