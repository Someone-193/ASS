namespace ASS.Features.Collections
{
    using System.Collections.Generic;
    using ASS.Features.Interfaces;
    using LabApi.Features.Wrappers;

    public delegate IEnumerable<IASSObject> ASSGenerator<in T>(T source, Player player);

    public class TemplateGenerator : IASSCollection
    {
        private TemplateGenerator(string key, ASSGenerator<TemplateGenerator> generator)
        {
            Key = key;
            Generator = generator;
        }

        public string Key { get; }

        public IASSCollection? Parent { get; set; }

        public bool DisplayInHierarchy { get; set; } = true;

        public ASSGenerator<TemplateGenerator> Generator { get; set; }

        public static TemplateGenerator Create(string key, ASSGenerator<TemplateGenerator> generator) => new(key, generator);

        public IEnumerable<IASSObject> GetChildren(Player viewer) => Generator(this, viewer);
    }
}