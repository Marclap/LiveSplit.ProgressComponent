using System;
using System.Collections.Generic;
using System.Drawing;
using System.Xml;

namespace LiveSplit.UI.Components
{
    public class ProgressSettings
    {
        public Dictionary<string, double> SplitWeights { get; set; } = new Dictionary<string, double>();
        public Color TextColor { get; set; } = Color.White;
        public bool OverrideTextColor { get; set; } = false;

        public void SetSettings(XmlNode settings)
        {
            if (settings == null) return;

            var weightsNode = settings.SelectSingleNode("Weights");
            if (weightsNode != null)
            {
                SplitWeights.Clear();
                foreach (XmlNode node in weightsNode.ChildNodes)
                {
                    if (double.TryParse(node.Attributes["value"]?.Value, out double val))
                        SplitWeights[node.Attributes["name"]?.Value] = val;
                }
            }

            var textNode = settings.SelectSingleNode("TextColor");
            if (textNode != null) TextColor = ColorTranslator.FromHtml(textNode.InnerText);

            var ovNode = settings.SelectSingleNode("OverrideTextColor");
            if (ovNode != null)
            {
                bool ov;
                bool.TryParse(ovNode.InnerText, out ov);
                OverrideTextColor = ov;
            }
        }

        public XmlNode GetSettings(XmlDocument document)
        {
            var settings = document.CreateElement("Settings");

            var weights = document.CreateElement("Weights");
            foreach (var kvp in SplitWeights)
            {
                var w = document.CreateElement("Weight");
                w.SetAttribute("name", kvp.Key);
                w.SetAttribute("value", kvp.Value.ToString());
                weights.AppendChild(w);
            }
            settings.AppendChild(weights);

            var text = document.CreateElement("TextColor");
            text.InnerText = ColorTranslator.ToHtml(TextColor);
            settings.AppendChild(text);

            var ov = document.CreateElement("OverrideTextColor");
            ov.InnerText = OverrideTextColor.ToString();
            settings.AppendChild(ov);

            return settings;
        }
    }
}
