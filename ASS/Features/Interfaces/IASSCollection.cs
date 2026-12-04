namespace ASS.Features.Interfaces
{
    using System.Collections.Generic;
    using LabApi.Features.Wrappers;

    public interface IASSCollection : IASSObject
    {
        public IEnumerable<IASSObject> GetChildren(Player viewer);
    }
}