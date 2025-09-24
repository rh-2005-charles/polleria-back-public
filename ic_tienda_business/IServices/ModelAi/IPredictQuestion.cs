using ic_tienda_business.Dtos.Responses.ModelAi;

namespace ic_tienda_business.IServices.ModelAi
{
    public interface IPredictQuestion
    {
        Task<object> ProcessQuestionAIAsync(string question);
    }
}