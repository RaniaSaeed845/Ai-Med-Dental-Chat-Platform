using EduBot.Application.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.Interfaces
{
    public interface IQuizGeneratorService
    {
        Task<List<MultipleChoiceQuestion>> GenerateMcqAsync(int topicId, int numberOfQuestions);
    }
}
