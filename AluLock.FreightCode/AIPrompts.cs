using Promentum.AI.Attributes;
using Promentum.AIAgents.Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnicontaIntegration.Labels;

namespace AluLock.FreightCode
{
    internal class AIPrompts
    {
        internal static string FreightCodeDetermineFormat(IEnumerable<ItemDimension> itemDimensions)
            => PromptProvider.From(() => FreightCodePrompt).SafeFormat(Newtonsoft.Json.JsonConvert.SerializeObject(itemDimensions));

        [IsPromptText]
        public static string FreightCodePrompt
            => "You are a logistics assistant determining the best pallet to use, " + Environment.NewLine +
            "the item can be turned any way if needed" + Environment.NewLine +
            "Taken this list of freight codes: " + Environment.NewLine +
            "PLL4 - Quarter EUR Pallet, 60x40x115" + Environment.NewLine +
            "PLL2 - Half EUR Pallet 60x80x230" + Environment.NewLine + 
            "And this list of items with corresponding dimensions, pick the largest one: " + Environment.NewLine +
            "{0}" + Environment.NewLine +
            "What freight code fits best, take into account that the items need to fit the pallets" +
            "Answer only with a JSON response, no adornments markup or whatsover." +
            "The JSON MUST look like this:" + Environment.NewLine +
@"{
  'Percentage': <integer from 0 to 100 representing probability>,
  'Reason':  <max 200 characters describing why this code was chosen>,
  'FreightCode': <the detected freight code or empty string if none found>
}";

    }
}
