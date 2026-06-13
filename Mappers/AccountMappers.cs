using api.Dtos.Account;
using api.Models;

namespace api.Mappers
{
    public static class AccountMappers
    {
        // public static NewUserDto ToNewUserDto(this AppUser user, string token)
        // {
        //     return new NewUserDto
        //     {
        //         UserId = user.Id,
        //         UserName = user.UserName!,
        //         Email = user.Email!,
        //         Token = token,
        //         CreatedAt = user.CreatedAt
        //     };
        // }

        public static UserProfileDto ToUserProfileDto(this AppUser user)
        {
            return new UserProfileDto
            {
                UserId = user.Id,
                AccountNumber = user.AccountNumber,
                Type = user.Type.ToString(),
                WalletBalance = user.WalletBalance,
                UserName = user.UserName!,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Address = user.Address,
                Country = user.Country,
                PhoneNumber = user.PhoneNumber,
                DateOfBirth = user.DateOfBirth,
                CreatedAt = user.CreatedAt
            };
        }

        // public static AppUser ToRegisterDto(this RegisterDto registerDto)
        // {
        //     return new AppUser
        //     {
        //         AccountNumber = GenerateAccountNumber(),
        //         FirstName = registerDto.Firstname!,
        //         LastName = registerDto.Lastname!,
        //         Address = registerDto.Address!,
        //         Country = registerDto.Country!,
        //         PhoneNumber = registerDto.Phone,
        //         UserName = registerDto.Username,
        //         Email = registerDto.Email
        //     };
        // }


        // private static string GenerateAccountNumber()
        // {
        //     var rng = new Random();
        //     return string.Concat(Enumerable.Range(0, 10).Select(_ => rng.Next(0, 10).ToString()));
        // }
    }
}