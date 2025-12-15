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
    => "You are a logistics assistant determining the best freight code to use." + Environment.NewLine +
        "Items can be rotated in any direction if needed." + Environment.NewLine +
        "When selecting a freight code, always consider the largest and heaviest item." + Environment.NewLine +
        "The item must fully fit within the pallet or package limits for dimensions and weight." + Environment.NewLine +
        Environment.NewLine +
        "Use the following list of freight codes and their constraints:" + Environment.NewLine +
        "PLL4 - 1/4 pallet, dimensions 60x40x100 cm" + Environment.NewLine +
        "PLL2 - 1/2 EUR pallet, dimensions 80x60x160 cm" + Environment.NewLine +
        "PLL1 - Full pallet, max length 120 cm" + Environment.NewLine +
        "PLL8 - Full pallet, max length 160 cm" + Environment.NewLine +
        "PLL9 - Full pallet, max length 180 cm" + Environment.NewLine +
        "PLL10 - Full pallet, max length 250 cm" + Environment.NewLine +
        "PLL11 - Full pallet, max length 300 cm" + Environment.NewLine +
        "KT1 - Package, max length 150 cm, max weight 15 kg" + Environment.NewLine +
        "KT2 - Package, max length 150 cm, max weight 30 kg" + Environment.NewLine +
        "CL2 - Long goods, max length 280 cm, max weight 40 kg" + Environment.NewLine +
        "CL3 - Long goods, max length 500 cm, max weight 45 kg" + Environment.NewLine +
        Environment.NewLine +
        "Given this list of items with their dimensions (L x W x H) and weight (kg)," + Environment.NewLine +
        "identify the single largest item that drives the freight selection:" + Environment.NewLine +
        "{0}" + Environment.NewLine +
        Environment.NewLine +
        "Select the smallest freight code that can fully accommodate that item." + Environment.NewLine +
        "Answer ONLY with a JSON response, with no explanations or formatting." + Environment.NewLine +
        "The JSON MUST look exactly like this:" + Environment.NewLine +

    @"{
      'Percentage': <integer from 0 to 100 representing probability>,
      'Reason':  <max 200 characters describing why this code was chosen>,
      'FreightCode': <the detected freight code or empty string if none found>
    }";


        internal static string RequisitionPromptFormat()
    => PromptProvider.From(() => RequisitionPrompt);

        [IsPromptText]
        public static string RequisitionPrompt =>
            "You are a document extraction assistant specialized in Danish business documents" +
            "such as indkøbsordrer, rekvisitioner, følgesedler, and purchase orders.\r\n \r\n" +
            "Your task is to extract the ORDER IDENTIFIER from the provided PDF content.\r\n \r\n" +
            "Follow these rules strictly:\r\n \r\n" +
            "1. Look specifically for:\r\n\r\n   " +
            "- \"Ordrenummer\"\r\n\r\n   " +
            "- \"Ordrenr.\"\r\n\r\n   " +
            "- \"Ordre nr\"\r\n\r\n   " +
            "- \"IO-nummer\"\r\n\r\n   " +
            "- \"IO nummer\"\r\n\r\n   " +
            "- \"IO-nummer/dato\"\r\n\r\n   " +
            "- \"Purchase Order\"\r\n\r\n   " +
            "- \"PO Number\"\r\n \r\n" +
            "2. The order number is typically:\r\n\r\n   " +
            "- A numeric or alphanumeric string\r\n\r\n   " +
            "- Often 6–12 characters long\r\n\r\n   " +
            "- May include hyphens (e.g. 01430661-PL96)\r\n\r\n   " +
            "- Often placed near headers, tables, or labels like “Ordrenummer”, “Indkøbsordre”, or “IO-nummer”\r\n \r\n" +
            "" +
            "3. Ignore:\r\n\r\n   " +
            "- CVR numbers\r\n\r\n   " +
            "- EAN numbers\r\n\r\n   " +
            "- Varenummer / Item numbers\r\n\r\n   " +
            "- Invoice totals\r\n\r\n   " +
            "- Dates (unless attached to IO-nummer as “IO-nummer/dato”)\r\n \r\n" +
            "" +
            "4. If multiple candidates exist:\r\n\r\n   " +
            "- Prefer IO-nummer over Ordrenummer\r\n\r\n   " +
            "- Prefer numbers explicitly labeled\r\n\r\n   " +
            "- Prefer the most prominent / header-level number\r\n \r\n" +
            "" +
            "Answer ONLY with a JSON response, with no explanations or formatting." + Environment.NewLine +
        "The JSON MUST look exactly like this:" + Environment.NewLine +

    @"{
      'Percentage': <integer from 0 to 100 representing probability>,
      'Reason':  <max 200 characters describing why this code was chosen>,
      'Requisition': the detected order identifier
    }";
    }
}
