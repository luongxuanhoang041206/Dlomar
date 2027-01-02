// ChoDoCu.Application/Features/Users/Commands/RegisterUser/RegisterUserHandler.cs
using ChoDoCu.Application.Features.Users.DTOs;
using ChoDoCu.Application.Interfaces.Repositories;
using ChoDoCu.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChoDoCu.Application.Features.Users.Commands.RegisterUser;

public class RegisterUserHandler
{
    private readonly IUserRepository _userRepo;
    private readonly IValidator<RegisterUserRequest> _validator;

    public RegisterUserHandler(IUserRepository userRepo, IValidator<RegisterUserRequest> validator)
    {
        _userRepo = userRepo;
        _validator = validator;
    }

    public async Task<UserDto> HandleAsync(RegisterUserRequest request, CancellationToken ct = default)
    {
        // Validate
        var validation = await _validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        // Check email tồn tại
        var existing = await _userRepo.GetByEmailAsync(request.Email, ct);
        if (existing is not null)
            throw new InvalidOperationException("Email đã được sử dụng.");

        // Hash password
        var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        // Tạo entity
        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            PasswordHash = hash,
            Role = "member",
            Status = "active",
            CreatedAt = DateTime.UtcNow
        };

        await _userRepo.AddAsync(user, ct);
        await _userRepo.SaveChangesAsync(ct);

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }
}

