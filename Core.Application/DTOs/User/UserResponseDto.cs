using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.DTOs.User
{
    public class UserResponseDto
    {
        public bool HasError { get; set; }
        public required List<string> Errors { get; set; }
    }
}
