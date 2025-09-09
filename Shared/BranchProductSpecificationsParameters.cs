using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class BranchProductSpecificationsParameters
    {
        public Guid? BranchId { get; set; }
        public Guid? ProductId { get; set; }

        private int _pageIndex = 1;
        private int _pageSize = 100;

        public int PageIndex
        {
            get => _pageIndex;
            set => _pageIndex = (value <= 0) ? 1 : value;
        }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > 50) ? 50 : value;
        }
    }
}

