using LangTutor.Data.Persistence.Entities;
using LangTutor.Data.Persistence.Repositories;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace LangTutor.Api.Features.Homework
{
    public class CreateHomework
    {
        public class Command : IRequest
        {
            public Guid TeacherId { get; set; }
            public Guid AssignedStudentId { get; set; }
            public string Title { get; set; }
            public DateTime DueUtc { get; set; }
        }

        public class Handler : IRequestHandler<Command>
        {
            private readonly IHomeworkRepository _homeworkRepository;

            public Handler(IHomeworkRepository homeworkRepository)
            {
                _homeworkRepository = homeworkRepository;
            }

            public async Task<Unit> Handle(Command request, CancellationToken cancellationToken)
            {
                var homework = new Homeworks
                {
                    Id = Guid.NewGuid(),
                    TeacherId = request.TeacherId,
                    AssignedStudentId = request.AssignedStudentId,
                    Title = request.Title,
                    DueUtc = request.DueUtc
                };

                await _homeworkRepository.AddHomeworkAsync(homework);

                return Unit.Value;
            }
        }
    }
}
