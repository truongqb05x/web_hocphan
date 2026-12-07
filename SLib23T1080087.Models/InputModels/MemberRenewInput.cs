using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLib23T1080087.Models.InputModels
{
    public class MemberRenewInput
    {
        public int MemberId { get; set; }

        public DateTime NewExpiredAt { get; set; }
    }
}
