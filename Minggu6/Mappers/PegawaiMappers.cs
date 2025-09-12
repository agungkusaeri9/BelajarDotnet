using Minggu6.Dtos.Pegawai;
using Minggu6.Models;

namespace Minggu6.Mappers
{
    public static class PegawaiMappers
    {
        public static PegawaiDto ToPegawaiDto(this Pegawai pegawai)
        {
            return new PegawaiDto
            {
                Id = pegawai.Id,
                Name = pegawai.Name,
                Address = pegawai.Address
            };
        }


        public static Pegawai ToPegawaiFromCreateDto (this PegawaiCreateDto pegawai)
        {
            return new Pegawai
            {
                Name = pegawai.Name,
                Address = pegawai.Address,
                PhoneNumber = pegawai.PhoneNumber,
            };
        }
    }
}
