using ic_tienda_business.Dtos.Responses.ModelAi;

namespace ic_tienda_business.IServices.ModelAi
{
    public interface IQuestionService
    {
        AnalyzingQuestionResponse AnalyzingQuestionAI(string question);
    }
}