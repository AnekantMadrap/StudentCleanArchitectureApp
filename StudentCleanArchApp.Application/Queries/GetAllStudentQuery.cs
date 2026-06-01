using MediatR;
using StudentCleanArchApp.core.Entities;
using StudentCleanArchApp.core.Interfaces;

namespace StudentCleanArchApp.Application.Queries
{
    public record GetAllStudentQuery() : IRequest<IEnumerable<StudentEntity>>;

    public class GetAllStudentQueryHandler(IStudentRepository studentRepository)
        : IRequestHandler<GetAllStudentQuery, IEnumerable<StudentEntity>>
    {
        public async Task<IEnumerable<StudentEntity>> Handle(GetAllStudentQuery request, CancellationToken cancellationToken)
        {
            return await studentRepository.GetAllStudents();
        }
    }
}
