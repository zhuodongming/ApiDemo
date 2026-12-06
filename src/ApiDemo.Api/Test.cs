using Mapster;

namespace ApiDemo.Api
{
    public class Test
    {
        public void Test1()
        {
            var userDto = new UserDto
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@email.com",
                DateOfBirth = new DateTime(1990, 5, 15)
            };


            var userDto1 = userDto;
            var userDto2 = userDto;


            // 零配置映射（仅映射 Id 和 Email）
            var userModel = userDto.Adapt<UserModel>();
            // 结果: Id=1, FullName=null, EmailAddress=null, Age=0

            var userDtos = new List<UserDto> { userDto1, userDto2 };
            var userModelList = userDtos.Adapt<List<UserModel>>();
            // 或者
            var userModelArray = userDtos.Adapt<UserModel[]>();

            return;
        }
    }

    // 源对象
    public class UserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        public DateTime DateOfBirth { get; set; }
    }

    // 目标对象
    public class UserModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public int Age { get; set; }
    }
}
