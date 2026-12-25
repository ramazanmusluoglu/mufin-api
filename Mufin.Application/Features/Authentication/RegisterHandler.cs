using FluentValidation;
using Mufin.Application.Abstractions.Authentication;
using Mufin.Application.Abstractions.Persistence;
using Mufin.Domain.Entities;

namespace Mufin.Application.Features.Authentication
{
    public sealed class RegisterHandler
    {
        private readonly IUserRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IValidator<RegisterCommand> _validator;

        public RegisterHandler(
            IUserRepository repository,
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IValidator<RegisterCommand> validator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _validator = validator;
        }

        public async Task<int> HandleAsync(RegisterCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            string passwordHash = _passwordHasher.Hash(command.Password);

            var user = new User(
                command.FirstName,
                command.LastName,
                command.Email,
                passwordHash);

            _repository.Create(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return user.Id;

        }

    }
}
