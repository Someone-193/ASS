namespace ASS.Features.Collections
{
    using System;
    using System.Collections.Generic;
    using ASS.Features.Interfaces;
    using LabApi.Features.Wrappers;

    [Obsolete("Not full implemented yet")]
    public class BoundSetting<TObj> : IASSObject
        where TObj : IASSObject
    {
        private readonly Dictionary<Player, TObj> templates = new();

        public interface IUpdater
        {
            public void Update(Player player, object template, object value);
        }

        public string Key { get; } = string.Empty;

        public List<IUpdater> Updaters { get; set; } = [];

        public IASSCollection? Parent { get; set; }

        public bool DisplayInHierarchy { get; set; } = true;

        public void Update(Player player, object value)
        {
            if (!templates.TryGetValue(player, out TObj? template))
                return;

            foreach (IUpdater updater in Updaters)
                updater.Update(player, template, value);
        }

        public struct Updater<TValue> : IUpdater
        {
            public Updater(Action<TObj, TValue> action) => Action = action;

            public Action<TObj, TValue> Action { get; set; }

            public void Update(Player player, object template, object value)
            {
                if (template is TObj castedTemplate && value is TValue castedValue)
                    Action(castedTemplate, castedValue);
            }
        }
    }
}