using MediatR;
using StudentCleanArchApp.core.Entities;
using StudentCleanArchApp.core.Interfaces;

namespace StudentCleanArchApp.Application.Commands
{
    public record UpdateStudentCommand(int Id, StudentEntity Student) : IRequest<StudentEntity?>;

    public class UpdateStudentCommandHandler(IStudentRepository studentRepository)
        : IRequestHandler<UpdateStudentCommand, StudentEntity?>
    {
        public async Task<StudentEntity?> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            return await studentRepository.UpdateStudents(request.Id, request.Student);
        }
    }
}
