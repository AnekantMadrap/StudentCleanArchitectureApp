using MediatR;
using StudentCleanArchApp.core.Interfaces;

namespace StudentCleanArchApp.Application.Commands
{
    public record DeleteStudentCommand(int Id) : IRequest<bool>;

    public class DeleteStudentCommandHandler(IStudentRepository studentRepository)
        : IRequestHandler<DeleteStudentCommand, bool>
    {
        public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            return await studentRepository.DeleteStudentById(request.Id);
        }
    }
}
