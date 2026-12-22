using LiveSplit.Model;
using LiveSplit.UI;
using LiveSplit.UI.Components;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;

namespace LiveSplit.UI.Components
{
    public class ProgressComponentFactory : IComponentFactory
    {
        public string ComponentName => "Progress Tracker";
        public string Description => "Shows the completion percentage of the speedrun";
        public ComponentCategory Category => ComponentCategory.Other;
        public string UpdateName => ComponentName;
        public string UpdateURL => "";
        public Version Version => new Version(1, 0, 0);
        public string XMLURL => "";

        public IComponent Create(LiveSplitState state) => new ProgressComponent(state);
    }

    public class ProgressComponent : IComponent
    {
        public string ComponentName => "Progress Tracker";
        public float HorizontalWidth => 220;
        public float MinimumHeight => 25;
        public float VerticalHeight => 31;
        public float MinimumWidth => 20;
        public float PaddingTop => 5;
        public float PaddingBottom => 5;
        public float PaddingLeft => 7f;
        public float PaddingRight => 7f;

        private LiveSplitState _state;
        private ProgressSettings _settings = new ProgressSettings();
        private GraphicsCache _cache = new GraphicsCache();

        private readonly SimpleLabel _nameLabel;
        private readonly SimpleLabel _valueLabel;

        public ProgressComponent(LiveSplitState state)
        {
            _state = state;
            _nameLabel = new SimpleLabel { HorizontalAlignment = StringAlignment.Near, Text = "PERCENTAGE" };
            _valueLabel = new SimpleLabel { HorizontalAlignment = StringAlignment.Far, Text = "0%" };
        }

        private void CalculateProgress(LiveSplitState state, out double percentValue)
        {
            percentValue = 0;
            if (state?.Run == null || state.Run.Count == 0) return;

            double done = 0;
            int currentIndex = state.CurrentSplitIndex;
            bool ended = state.CurrentPhase == TimerPhase.Ended;
            bool running = state.CurrentPhase == TimerPhase.Running || state.CurrentPhase == TimerPhase.Paused;

            for (int i = 0; i < state.Run.Count; i++)
            {
                string name = state.Run[i].Name;
                double weight = _settings.SplitWeights.TryGetValue(name, out double w) ? w : 0;
                bool completed = ended || (running && i < currentIndex);
                if (completed) done += weight;
            }
            percentValue = done;
        }

        private void PrepareDraw(LiveSplitState state, LayoutMode mode)
        {
            var layout = state.LayoutSettings;
            _nameLabel.Font = layout.TextFont;
            _valueLabel.Font = layout.TextFont;

            _nameLabel.ShadowColor = layout.ShadowsColor;
            _nameLabel.OutlineColor = layout.TextOutlineColor;
            _valueLabel.ShadowColor = layout.ShadowsColor;
            _valueLabel.OutlineColor = layout.TextOutlineColor;
            _nameLabel.HasShadow = layout.DropShadows;
            _valueLabel.HasShadow = layout.DropShadows;

            Color textColor = _settings.OverrideTextColor ? _settings.TextColor : layout.TextColor;
            _nameLabel.ForeColor = textColor;
            _valueLabel.ForeColor = textColor;

            _nameLabel.IsMonospaced = false;
            _valueLabel.IsMonospaced = true;

            if (mode == LayoutMode.Vertical)
            {
                _nameLabel.VerticalAlignment = StringAlignment.Center;
                _valueLabel.VerticalAlignment = StringAlignment.Center;
            }
            else
            {
                _nameLabel.VerticalAlignment = StringAlignment.Near;
                _valueLabel.VerticalAlignment = StringAlignment.Far;
            }
        }

        public void Update(IInvalidator invalidator, LiveSplitState state, float width, float height, LayoutMode mode)
        {
            CalculateProgress(state, out double percent);
            string text = percent.ToString("0.#") + "%";

            _cache.Restart();
            _cache["Value"] = text;
            _cache["Override"] = _settings.OverrideTextColor;
            _cache["TextColor"] = _settings.TextColor.ToArgb();

            if (invalidator != null && _cache.HasChanged)
                invalidator.Invalidate(0, 0, width, height);
        }

        public void DrawVertical(Graphics g, LiveSplitState state, float width, Region clipRegion)
        {
            PrepareDraw(state, LayoutMode.Vertical);

            CalculateProgress(state, out double percent);
            _valueLabel.Text = percent.ToString("0.#") + "%";

            _nameLabel.Width = width - 10;
            _nameLabel.Height = VerticalHeight;
            _nameLabel.X = 5;
            _nameLabel.Y = 0;
            _nameLabel.SetActualWidth(g);

            _valueLabel.Width = _valueLabel.IsMonospaced ? width - 12 : width - 10;
            _valueLabel.Height = VerticalHeight;
            _valueLabel.Y = 0;
            _valueLabel.X = 5;

            _nameLabel.Draw(g);
            _valueLabel.Draw(g);
        }

        public void DrawHorizontal(Graphics g, LiveSplitState state, float height, Region clipRegion)
        {
            PrepareDraw(state, LayoutMode.Horizontal);

            CalculateProgress(state, out double percent);
            _valueLabel.Text = percent.ToString("0.#") + "%";

            _nameLabel.Width = HorizontalWidth - 10;
            _nameLabel.Height = height;
            _nameLabel.X = 5;
            _nameLabel.Y = 0;
            _nameLabel.SetActualWidth(g);

            _valueLabel.Width = _valueLabel.IsMonospaced ? HorizontalWidth - 12 : HorizontalWidth - 10;
            _valueLabel.Height = height;
            _valueLabel.Y = 0;
            _valueLabel.X = 5;

            _nameLabel.Draw(g);
            _valueLabel.Draw(g);
        }

        public Control GetSettingsControl(LayoutMode mode) => new ProgressComponentSettings(_state, _settings);
        public void SetSettings(XmlNode settings) => _settings.SetSettings(settings);
        public XmlNode GetSettings(XmlDocument document) => _settings.GetSettings(document);

        public IDictionary<string, Action> ContextMenuControls => null;
        public void Dispose() { GC.SuppressFinalize(this); }
    }
}