using AutoMapper;
using SafeText.Data.Model;
using SafeText.DTO.DTO;

namespace SafeText_WebAPI.Mapper
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            // Define your mappings inside the constructor
            CreateMap<UserAuth, LoginDTO>().ReverseMap();
            CreateMap<UserAuth, RegisterDTO>().ReverseMap();
            CreateMap<AddNotes, AddNotesDTO>().ReverseMap();
            CreateMap<UpdateNotes, UpdateNotesDTO>().ReverseMap();
        }
    }
}
