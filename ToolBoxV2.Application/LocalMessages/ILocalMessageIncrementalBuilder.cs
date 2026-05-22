using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToolBoxV2.Application.Common;
using ToolBoxV2.Domain.LocalMessages;

namespace ToolBoxV2.Application.LocalMessages
{ 
    public interface ILocalMessageIncrementalBuilder
    {

        // Applies one Excel row to the current build state
        LocalMessageUpdate ApplyRow(ExcelRow row);

        // Returns all built local messages
        IReadOnlyCollection<LocalMessage> GetAll();
    }
}
