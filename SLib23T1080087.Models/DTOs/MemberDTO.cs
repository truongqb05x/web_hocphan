using SLib23T1080087.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLib23T1080087.Models.DTOs
{
    public class MemberDTO : Member
    {
        public string MemberTypeName { get; set; } = string.Empty;
    }
}
