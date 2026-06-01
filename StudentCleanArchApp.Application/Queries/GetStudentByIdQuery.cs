using MediatR;
using StudentCleanArchApp.core.Entities;
using StudentCleanArchApp.core.Interfaces;

namespace StudentCleanArchApp.Application.Queries
{
    public record GetStudentByIdQuery(int Id) : IRequest<StudentEntity?>;

    public class GetStudentByIdQueryHandler(IStudentRepository studentRepository)
        : IRequestHandler<GetStudentByIdQuery, StudentEntity?>
    {
        public async Task<StudentEntity?> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            return await studentRepository.GetStudentsById(request.Id);
        }
    }
}
