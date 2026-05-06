using Microsoft.AspNetCore.Identity;
using SEM2WebAPI.Dtos.Request;
using SEM2WebAPI.Services.Interfaces;
//using Microsoft.AspNetCore.Identity;
using SEM2WebAPI.Data.Entities;
using SEM2WebAPI.Dtos.Response;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.Internal;
using Microsoft.EntityFrameworkCore;

namespace SEM2WebAPI.Services.Implementations
{
    public class AuthService(SignInManager<User> signInManager, 
        UserManager<User> userManager, JwtService jwtService) : IAuthService
    {
        public async Task <RegisterResponse>RegisterStudent(RegisterStudentDto registerDto)
        {
            var transaction = await dbContext.Database.BeginTransactionAsync();
            var user = new User
            {
                UserName = registerDto.Email.Split("@").First(), // Extract username from email first value dincha @ agadi
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                PhoneNumber = registerDto.PhoneNumber,
            };
            var registerResult = await userManager.CreateAsync(user, registerDto.Password);
            if (!registerResult.Succeeded)
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = registerResult.ToString()
                };
            }
            var roleResult = await userManager.AddToRoleAsync(user, "Student");
            if (!roleResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return new RegisterResponse
                {
                    Success = false,
                    Message = roleResult.ToString()
                };
            }
            await transaction.CommitAsync();
            return new RegisterResponse {
                Success = true,
                Message = "Registration successful."
            };
        }
        public async Task<Loginresponse> LoginAsync(LoginDto loginDto) //signin manager ko object bana ke uske methods ko call karna hai
        {
            User? user = await userManager.FindByEmailAsync(loginDto.Email); //checks if user exists with the provided email 
            if (user == null)
            {
                return new Loginresponse
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }
            var signInResult = await signInManager.CheckPasswordSignInAsync(user, loginDto.Password, lockoutOnFailure:false); // checks if the the password is correct or not and if tried multiple times then locksout on failure
            if (!signInResult.Succeeded)
            {
                return new Loginresponse
                {
                    Success = false,
                    Message = "Incorrect password."
                };

            }
            return new Loginresponse
            {
                Success = true,
                Message = "Login successful.",
                Token = jwtService.GenerateToken()
            };
        }

    }
}
