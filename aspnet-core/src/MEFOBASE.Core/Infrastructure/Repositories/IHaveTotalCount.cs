using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEFOBASE.Infrastructure.Repositories
{
    public class QueryTableResult<T>
    {
        public List<T> Items { get; set; }

        public int TotalCount { get; set; }
    }
}
