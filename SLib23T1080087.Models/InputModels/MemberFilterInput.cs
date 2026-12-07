using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLib23T1080087.Models.InputModels
{
    public class MemberFilterInput
    {
        public string? Keyword { get; set; }

        public int? MemberTypeId { get; set; }

        public string? MemberStatus { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
