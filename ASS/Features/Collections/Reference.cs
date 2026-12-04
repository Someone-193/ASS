namespace ASS.Features.Collections
{
    using System.Collections.Generic;

    using ASS.Features.Attributes;
    using ASS.Features.Interfaces;

    /// <summary>
    /// Crazy code nonsense that lets you reference objects from elsewhere in the hierarchy. (So you can get a copy of another collection's settings, with the exact same IDs).
    /// </summary>
    [Fluent]
    public partial class Reference : IASSObject
    {
        private Reference()
        {
        }

        public string Key => string.Empty;

        public IASSCollection? Parent { get; set; }

        public bool DisplayInHierarchy => false;

        [Fluent]
        public List<IASSObject> Targets { get; set; } = [];

        public static Reference Create() => new();
    }
}