using Microsoft.Extensions.Caching.Distributed;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quizzy.Backend.Infrastructure.Persistence.Repositories;

public class QuestionLessonRepository(QuizzyDbContext quizzyDbContext, IDistributedCache cache) : Repository<QuestionLesson>(quizzyDbContext, cache), IQuestionLessonRepository
{
}
