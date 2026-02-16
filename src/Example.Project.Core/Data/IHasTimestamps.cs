using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example.Project.Core.Data
{
    internal interface IHasTimestamp
    {
        DateTime CreatedAt { get; set; }
    }
}
