using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper
{
    public static class CompanyMapper
    {
        public static CompanyResponse MapCompanyTo(this Company company)
        {
            return new CompanyResponse
            {
                Id = company.Id,
                Name = company.Name,
                Email = company.Email,
                Ruc = company.Ruc,
                Location = company.Location,
                PhoneN = company.PhoneN,
                ImgPath = company.LogoUrl,
                BusinessOpeningTimeLab = company.BusinessOpeningTimeLab,
                BusinessClosingTimeLab = company.BusinessClosingTimeLab,
                BusinessOpeningTimeFin = company.BusinessOpeningTimeFin,
                BusinessClosingTimeFin = company.BusinessClosingTimeFin,
                BusinessDays = company.BusinessDays
            };
        }

        public static void MapCompanyUpdateTo(this Company company, CompanyRequest request)
        {
            company.Name = request.Name;
            company.Email = request.Email;
            company.Ruc = request.Ruc;
            company.Location = request.Location;
            company.PhoneN = request.PhoneN;
            company.BusinessOpeningTimeLab = request.BusinessOpeningTimeLab;
            company.BusinessClosingTimeLab = request.BusinessClosingTimeLab;
            company.BusinessOpeningTimeFin = request.BusinessOpeningTimeFin;
            company.BusinessClosingTimeFin = request.BusinessClosingTimeFin;
            company.BusinessDays = request.BusinessDays;
        }

        public static List<CompanyResponse> MapCompaniesTo(this IEnumerable<Company> companies)
        {
            return companies.Select(company => company.MapCompanyTo()).ToList();
        }

    }
}