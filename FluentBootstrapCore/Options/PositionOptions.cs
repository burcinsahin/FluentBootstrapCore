using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using System.Collections.Generic;

namespace FluentBootstrapCore.Options
{
    public class PositionOptions : UtilityOptions
    {
        public Position? Position { get; set; }
        public Absolute? Absolute { get; set; }
        public Translate? Translate { get; set; }
        public Placement? Placement { get; set; }

        /// <summary>
        /// Renders the <see cref="Absolute"/> offsets (e.g. <c>top-0 end-0</c>) without a position class of their own,
        /// for elements that are positioned by their own CSS, such as <c>.toast-container</c>.
        /// </summary>
        public bool OffsetOnly { get; set; }

        public override IEnumerable<string> GetCssList()
        {
            if (Absolute.HasValue && !OffsetOnly)
                Position ??= Enums.Position.Absolute;

            var cssList = new List<string>();

            if (Position.HasValue)
                cssList.Add(Position.GetCssDescription());
            if (Absolute.HasValue)
                cssList.Add(Absolute.GetCssDescription());
            if (Translate.HasValue)
                cssList.Add(Translate.GetCssDescription());
            if (Placement.HasValue)
                cssList.Add(Placement.GetCssDescription());

            return cssList;
        }
    }
}
