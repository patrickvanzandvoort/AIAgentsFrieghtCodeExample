using Promentum.AIAgents.Processes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniconta.API.Plugin;
using Uniconta.API.System;
using Uniconta.Common;
using UnicontaIntegration;
using static System.Net.Mime.MediaTypeNames;

namespace AluLock.FreightCode
{
    public class FreightCodeSearcher : PageEventsBase
    {
        public override void Init(object page, CrudAPI api, UnicontaBaseEntity master)
        {
            Task.Delay(2000)
            .ContinueWith(t =>
            {
                System.Windows.Application.Current.Dispatcher.BeginInvoke(
                    new Action(() =>
                    {
                        ServiceHost.Get("AI").Subscribe("OnMessageProcessStepExecuting",
                        (Func<CrudAPI, object, Task>)(async (crudApi, e) =>
                        {
                            if (e is ProcessStepExecutingParms executingParms)
                                await AIStepsHelper.CheckSearch(crudApi, executingParms);
                        }));
                    }));

                base.Init(page, api, master);
            });
        }

    }
}
