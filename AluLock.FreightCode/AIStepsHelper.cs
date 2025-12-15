using Promentum.AI;
using Promentum.AIAgents.Processes;
using Promentum.AIAgents.Processes.Inbox;
using Promentum.AIAgents.Processes.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniconta.API.System;
using Uniconta.ClientTools.DataModel;
using Uniconta.DataModel;

namespace AluLock.FreightCode
{
    internal class AIStepsHelper
    {
        private static bool ShouldDetectCode(RequestForOrdersStepParms headerLines)
        {
            if (headerLines == null || headerLines.Lines == null)
                return false;

            var totalOrderAmount = headerLines.Lines
                .Where(l => l != null)
                .Sum(l => l.Total);

            return totalOrderAmount < 5000;
        }

        public static async Task CheckSearch(CrudAPI api, ProcessStepExecutingParms executingParms)
        {
            if (executingParms.ProcessStepName == StepNames.OnPreInsertingTradeRecords)
            {
                if (executingParms.ProcessParms is ProcessBaseParms processParms)
                {
                    processParms.SetStatus("Lets determine the freight code");

                    if (executingParms.ProcessStepArgs is RequestForOrdersStepParms headerLines)
                    {
                        if (headerLines.Lines?.Count > 0)
                        {
                            if (ShouldDetectCode(headerLines))
                            {

                                var allItems = await api.Query<InvItemClient>();
                                var itemDimensions = new List<ItemDimension>(); //  TODO: to dict;

                                foreach (var orderLine in headerLines.Lines)
                                {
                                    if (allItems.FirstOrDefault(i => i.Item == orderLine.Item) is InvItemClient item)
                                    {
                                        var itemDimension = item.GetUserFieldString("Dimensions");
                                        if (!string.IsNullOrEmpty(itemDimension))
                                        {
                                            itemDimensions.Add(new ItemDimension
                                            {
                                                Item = item.Item,
                                                Quantity = orderLine.Qty,
                                                Dimensions = itemDimension,
                                                Weight = orderLine.Weight,
                                            });
                                        }
                                    }
                                }

                                if (itemDimensions?.Count > 0)
                                {
                                    var prompt = AIPrompts.FreightCodeDetermineFormat(itemDimensions);

                                    var match = await processParms.GPTService.GetResponse<FreightCodeMatch>(prompt, processParms);
                                    if (match != null)
                                    {
                                        if (string.IsNullOrEmpty(match.FreightCode))
                                        {
                                            InfoLogProxy.Warning($"Could not determine freight code: {match.Reason}");
                                            return;
                                        }

                                        if (allItems.FirstOrDefault(i => i.Item == match.FreightCode) is InvItemClient freightItem)
                                        {
                                            var newLine = new DebtorOrderLineClient();
                                            newLine.Item = freightItem._Item;
                                            newLine.Text = freightItem._Name;
                                            newLine.SetMaster(freightItem);
                                            newLine.Qty = 1;
                                            newLine.Price = freightItem._SalesPrice1;
                                            newLine.Date = DateTime.Now.Date;
                                            newLine.Note = $"Probability: {match?.Percentage}"; // not sure if we want this
                                                                                                //newLine.Warehouse = invItem._Warehouse;
                                            newLine._Storage = StorageRegister.None;

                                            headerLines.Lines.Add(newLine);
                                        }
                                        else
                                        {
                                            InfoLogProxy.Warning($"Could not determine freight item based on code: {match.FreightCode}, it does not exist");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        InfoLogProxy.Warning("Could not get a match from AI");
                                    }
                                }
                                else
                                {
                                    InfoLogProxy.Info("No item dimensions found, skipping freight code detection");
                                }
                            }
                        }

                        var reqPrompt = AIPrompts.RequisitionPromptFormat();
                        var reqMatch = await processParms.GPTService.GetResponse<RequisitionMatch>(reqPrompt, processParms);
                        if (reqMatch != null
                        && !string.IsNullOrEmpty(reqMatch.Requisition))
                        {
                            headerLines.Header.Requisition = reqMatch.Requisition;
                        }
                        else
                        {
                            InfoLogProxy.Warning("Could not get a requisition number from AI");
                        }
                    }
                }
            }
        }
    }
}

