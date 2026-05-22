using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToolBoxV2.Application.LocalMessages
{
    // Factory for creating a clean LocalMessage builder for each import run
    public class LocalMessageIncrementalBuilderFactory : ILocalMessageIncrementalBuilderFactory
    {        
        public ILocalMessageIncrementalBuilder Create()
        {
            //Keep imports isolated from previous builder state. — ensures no shared state between imports
            return new LocalMessageIncrementalBuilder();
        }
    }
}
